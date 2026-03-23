using ClearanceManagementSystem.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ClearanceManagementSystem.Services
{
    public class AiPackingListService
    {
        private readonly AppDbContext _context;

        public AiPackingListService()
        {
            _context = new AppDbContext();
        }

        public async Task<AiValuationResult> AnalyzeItemAsync(string rawDescription, decimal quantity, string unit)
        {
            var cleaned = NormalizeText(rawDescription);

            if (string.IsNullOrWhiteSpace(cleaned))
            {
                return new AiValuationResult
                {
                    CleanedDescription = "",
                    SuggestedHsCode = "",
                    SuggestedCategory = "",
                    MatchedReferenceItem = "No description provided",
                    ReferenceUnitValue = null,
                    EstimatedCustomsValue = 0,
                    EstimatedTax = 0,
                    ConfidenceLevel = "Low",
                    NeedsManualReview = true,
                    AiAdvice = "Item description is empty."
                };
            }

            var localMatch = FindBestLocalMatch(cleaned);

            if (localMatch != null)
            {
                var customsValue = localMatch.Reference.UnitCustomValue * quantity;
                var estimatedTax = customsValue * localMatch.Reference.ImportDutyRate;

                var confidence = GetConfidenceLevel(localMatch.Score);

                return new AiValuationResult
                {
                    CleanedDescription = cleaned,
                    SuggestedHsCode = localMatch.Reference.HsCode,
                    SuggestedCategory = localMatch.Reference.Category,
                    MatchedReferenceItem = localMatch.Reference.ItemName,
                    ReferenceUnitValue = localMatch.Reference.UnitCustomValue,
                    EstimatedCustomsValue = customsValue,
                    EstimatedTax = estimatedTax,
                    ConfidenceLevel = confidence,
                    NeedsManualReview = confidence != "High",
                    AiAdvice = confidence == "High"
                        ? "Matched from valuation reference."
                        : "Nearest valuation reference found. Please review."
                };
            }

            return await AskGeminiForClassification(cleaned, quantity, unit);
        }

        private LocalMatchResult FindBestLocalMatch(string cleanedDescription)
        {
            var allReferences = _context.CustomValuationReferences
                .Where(x => x.IsActive)
                .ToList();

            if (!allReferences.Any())
                return null;

            var scored = allReferences
                .Select(x => new LocalMatchResult
                {
                    Reference = x,
                    Score = CalculateMatchScore(cleanedDescription, x)
                })
                .OrderByDescending(x => x.Score)
                .ToList();

            var best = scored.FirstOrDefault();

            if (best == null)
                return null;

            // Only accept if score is meaningful
            if (best.Score < 2)
                return null;

            return best;
        }

        private int CalculateMatchScore(string input, CustomValuationReference reference)
        {
            int score = 0;

            var inputText = NormalizeText(input);
            var itemName = NormalizeText(reference.ItemName);
            var keywords = NormalizeText(reference.Keywords);
            var unit = NormalizeText(reference.UnitOfMeasure);

            if (string.IsNullOrWhiteSpace(inputText))
                return 0;

            // Exact full match
            if (!string.IsNullOrWhiteSpace(itemName) && inputText == itemName)
                score += 100;

            // Contains full item name
            if (!string.IsNullOrWhiteSpace(itemName) &&
                (inputText.Contains(itemName) || itemName.Contains(inputText)))
                score += 40;

            var inputWords = SplitWords(inputText);
            var itemWords = SplitWords(itemName);
            var keywordWords = SplitWords(keywords);

            foreach (var word in inputWords)
            {
                if (itemWords.Contains(word))
                    score += 10;

                if (keywordWords.Contains(word))
                    score += 6;
            }

            // Bonus for important product words
            if (inputText.Contains("bucket") && (itemName.Contains("bucket") || keywords.Contains("bucket")))
                score += 15;

            if (inputText.Contains("plastic") && (itemName.Contains("plastic") || keywords.Contains("plastic")))
                score += 15;

            if (inputText.Contains("phone") && (itemName.Contains("phone") || keywords.Contains("phone")))
                score += 15;

            if (inputText.Contains("smartphone") && (itemName.Contains("smartphone") || keywords.Contains("smartphone")))
                score += 20;

            if (inputText.Contains("excavator") && (itemName.Contains("excavator") || keywords.Contains("excavator")))
                score += 20;

            if (inputText.Contains("soap") && (itemName.Contains("soap") || keywords.Contains("soap")))
                score += 15;

            if (inputText.Contains("chicken") && (itemName.Contains("chicken") || keywords.Contains("chicken")))
                score += 20;

            // Slight penalty if nothing meaningful matched
            if (score == 0)
                score = 0;

            return score;
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            text = text.ToLower().Trim();

            var charsToRemove = new[] { ",", ".", ";", ":", "\"", "'", "(", ")", "-", "_", "/" };
            foreach (var c in charsToRemove)
            {
                text = text.Replace(c, " ");
            }

            while (text.Contains("  "))
            {
                text = text.Replace("  ", " ");
            }

            return text.Trim();
        }

        private HashSet<string> SplitWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new HashSet<string>();

            return new HashSet<string>(
                text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            );
        }

        private string GetConfidenceLevel(int score)
        {
            if (score >= 60) return "High";
            if (score >= 20) return "Medium";
            return "Low";
        }

        private async Task<AiValuationResult> AskGeminiForClassification(string description, decimal quantity, string unit)
        {
            var apiKey = ConfigurationManager.AppSettings["GoogleAI_Key"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return new AiValuationResult
                {
                    CleanedDescription = description,
                    SuggestedHsCode = "",
                    SuggestedCategory = "",
                    MatchedReferenceItem = "No direct custom valuation match",
                    ReferenceUnitValue = null,
                    EstimatedCustomsValue = 0,
                    EstimatedTax = 0,
                    ConfidenceLevel = "Low",
                    NeedsManualReview = true,
                    AiAdvice = "No close valuation reference found and GoogleAI_Key is missing."
                };
            }

            var endpoint =
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            using (var client = new HttpClient())
            {
                var prompt = $@"
You are a customs valuation assistant.

Analyze this imported product and return JSON only.

Required JSON fields:
CleanedDescription
SuggestedHsCode
SuggestedCategory
ConfidenceLevel
NeedsManualReview
AiAdvice

Product Description: {description}
Quantity: {quantity}
Unit: {unit}

Rules:
- Return valid JSON only
- No markdown
- If unsure, set NeedsManualReview to true
- Keep AiAdvice short and professional
- If possible, suggest the nearest product category
";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.2,
                        responseMimeType = "application/json"
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);

                var response = await client.PostAsync(
                    endpoint,
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new AiValuationResult
                    {
                        CleanedDescription = description,
                        SuggestedHsCode = "",
                        SuggestedCategory = "",
                        MatchedReferenceItem = "No direct custom valuation match",
                        ReferenceUnitValue = null,
                        EstimatedCustomsValue = 0,
                        EstimatedTax = 0,
                        ConfidenceLevel = "Low",
                        NeedsManualReview = true,
                        AiAdvice = "Gemini API request failed."
                    };
                }

                try
                {
                    dynamic parsed = JsonConvert.DeserializeObject(content);
                    string aiText = parsed.candidates[0].content.parts[0].text.ToString();

                    var result = JsonConvert.DeserializeObject<AiValuationResult>(aiText);

                    if (result == null)
                        throw new Exception("Gemini returned empty JSON.");

                    result.MatchedReferenceItem = "AI suggestion only";
                    result.ReferenceUnitValue = null;
                    result.EstimatedCustomsValue = 0;
                    result.EstimatedTax = 0;

                    return result;
                }
                catch
                {
                    return new AiValuationResult
                    {
                        CleanedDescription = description,
                        SuggestedHsCode = "",
                        SuggestedCategory = "",
                        MatchedReferenceItem = "No direct custom valuation match",
                        ReferenceUnitValue = null,
                        EstimatedCustomsValue = 0,
                        EstimatedTax = 0,
                        ConfidenceLevel = "Low",
                        NeedsManualReview = true,
                        AiAdvice = "Failed to parse Gemini response."
                    };
                }
            }
        }

        private class LocalMatchResult
        {
            public CustomValuationReference Reference { get; set; }
            public int Score { get; set; }
        }
    }
}