namespace ClearanceManagementSystem.Models
{
    public class AiValuationResult
    {
        public string CleanedDescription { get; set; }
        public string SuggestedHsCode { get; set; }
        public string SuggestedCategory { get; set; }
        public string MatchedReferenceItem { get; set; }
        public decimal? ReferenceUnitValue { get; set; }
        public decimal EstimatedCustomsValue { get; set; }
        public decimal EstimatedTax { get; set; }
        public string ConfidenceLevel { get; set; }
        public bool NeedsManualReview { get; set; }
        public string AiAdvice { get; set; }
    }
}