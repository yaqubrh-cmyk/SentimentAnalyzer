using System.Text;
using System.Text.Json;

namespace SentimentAnalyzer.Data
{
    public class SentimentAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _apiUrl;

        public SentimentAiService(string apiKey, string apiUrl, string model)
        {
            _apiKey = apiKey;
            _apiUrl = apiUrl;
            _httpClient = new HttpClient();
        }

        public async Task<string> AnalyzeSentimentAsync(string reviewText)
        {
            var prompt = $"Aşağıdakı müştəri rəyini oxu və HISSİYAT (sentiment) baxımından qiymətləndir. " +
                         $"Cavabın YALNIZ bir söz olmalıdır: \"Positive\" və ya \"Negative\". " +
                         $"Başqa heç nə yazma, izah etmə, əlavə söz əlavə etmə.\n\n" +
                         $"Rəy: \"{reviewText}\"";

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
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var fullUrl = $"{_apiUrl}?key={_apiKey}";

            var response = await _httpClient.PostAsync(fullUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"API xətası ({response.StatusCode}): {errorBody}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            var resultText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            var cleaned = resultText?.Trim();

            if (cleaned != null && cleaned.Contains("Positive", StringComparison.OrdinalIgnoreCase))
                return "Positive";
            if (cleaned != null && cleaned.Contains("Negative", StringComparison.OrdinalIgnoreCase))
                return "Negative";

            return "Naməlum";
        }
    }
}