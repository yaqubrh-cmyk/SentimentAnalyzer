namespace SentimentAnalyzer.Models
{
    public class Review
    {
        public int ReviewID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ReviewText { get; set; } = string.Empty;
        public string SentimentResult { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}