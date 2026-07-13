using Microsoft.Extensions.Configuration;
using SentimentAnalyzer.Data;
using SentimentAnalyzer.Models;


var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString = "Server=DESKTOP-3GNUE7J\\SQLEXPRESS;Database=ProductReviewsDB;Trusted_Connection=True;TrustServerCertificate=True;";

string apiKey = config["AI:ApiKey"] ?? throw new Exception("API Key appsettings.json-da tapılmadı!");
string apiUrl = config["AI:ApiUrl"] ?? "https://api.anthropic.com/v1/messages";
string model = config["AI:Model"] ?? "claude-sonnet-4-5";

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