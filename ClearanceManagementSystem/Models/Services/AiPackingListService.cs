using ClearanceManagementSystem.Models;
using Newtonsoft.Json;
using System;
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
            var cleaned = (rawDescription ?? "").Trim();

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

            // 1. Search custom valuation reference first
            var lowered = cleaned.ToLower();

            var match = _context.CustomValuationReferences
                .Where(x => x.IsActive)
                .ToList()
                .FirstOrDefault(x =>
                    (!string.IsNullOrWhiteSpace(x.ItemName) &&
                     (x.ItemName.ToLower().Contains(lowered) || lowered.Contains(x.ItemName.ToLower())))
                    ||
                    (!string.IsNullOrWhiteSpace(x.Keywords) &&
                     x.Keywords.ToLower().Contains(lowered))
                );

            if (match != null)
            {
                var customsValue = match.UnitCustomValue * quantity;
                var estimatedTax = CalculateTax(customsValue, match);

                return new AiValuationResult
                {
                    CleanedDescription = cleaned,
                    SuggestedHsCode = match.HsCode,
                    SuggestedCategory = match.Category,
                    MatchedReferenceItem = match.ItemName,
                    ReferenceUnitValue = match.UnitCustomValue,
                    EstimatedCustomsValue = customsValue,
                    EstimatedTax = estimatedTax,
                    ConfidenceLevel = "High",
                    NeedsManualReview = false,
                    AiAdvice = "Matched from custom valuation reference."
                };
            }

            // 2. If not found locally, ask Gemini
            return await AskGeminiForClassification(cleaned, quantity, unit);
        }

        private decimal CalculateTax(decimal customsValue, CustomValuationReference match)
        {
            var importDuty = customsValue * match.ImportDutyRate;
          
            return importDuty ;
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
                    AiAdvice = "GoogleAI_Key is missing in Web.config."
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
                        AiAdvice = "Gemini API request failed: " + content
                    };
                }

                try
                {
                    dynamic parsed = JsonConvert.DeserializeObject(content);
                    string aiText = parsed.candidates[0].content.parts[0].text.ToString();

                    var result = JsonConvert.DeserializeObject<AiValuationResult>(aiText);

                    if (result == null)
                    {
                        throw new Exception("Gemini returned empty JSON.");
                    }

                    result.MatchedReferenceItem = "No direct custom valuation match";
                    result.ReferenceUnitValue = null;
                    result.EstimatedCustomsValue = 0;
                    result.EstimatedTax = 0;

                    return result;
                }
                catch (Exception ex)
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
                        AiAdvice = "Failed to parse Gemini response: " + ex.Message
                    };
                }
            }
        }
    }
}