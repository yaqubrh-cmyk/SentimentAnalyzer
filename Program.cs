using Microsoft.Extensions.Configuration;
using SentimentAnalyzer.Data;
using SentimentAnalyzer.Models;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new Exception("Connection string appsettings.json-da tapılmadı!");

string apiKey = config["AI:ApiKey"] ?? throw new Exception("API Key appsettings.json-da tapılmadı!");
string apiUrl = config["AI:ApiUrl"] ?? "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";
string model = config["AI:Model"] ?? "gemini-2.0-flash";

var repository = new ReviewRepository(connectionString);
var aiService = new SentimentAiService(apiKey, apiUrl, model);

Console.WriteLine("Gözləmədə olan rəylər oxunur...");

var pendingReviews = await repository.GetPendingReviewsAsync();

if (!pendingReviews.Any())
{
    Console.WriteLine("Gözləmədə olan rəy tapılmadı.");
    return;
}

foreach (var review in pendingReviews)
{
    Console.WriteLine($"\n[ID: {review.ReviewID}] {review.CustomerName}");
    Console.WriteLine($"Rəy: {review.ReviewText}");

    try
    {
        string sentiment = await aiService.AnalyzeSentimentAsync(review.ReviewText);
        await repository.UpdateSentimentAsync(review.ReviewID, sentiment);
        Console.WriteLine($"Nəticə: {sentiment}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Xəta baş verdi: {ex.Message}");
    }

    await Task.Delay(4000);
}

Console.WriteLine("\nBütün rəylər emal olundu.");