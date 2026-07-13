using Dapper;
using Microsoft.Data.SqlClient;
using SentimentAnalyzer.Models;

namespace SentimentAnalyzer.Data
{
    public class ReviewRepository
    {
        private readonly string _connectionString;

        public ReviewRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Review>> GetPendingReviewsAsync()
        {
            const string query = @"
                SELECT ReviewID, CustomerName, ReviewText, SentimentResult, CreatedAt
                FROM dbo.ProductReviews
                WHERE SentimentResult = @Status";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var reviews = await connection.QueryAsync<Review>(query, new { Status = "Gözləmədədir" });
            return reviews;
        }

        public async Task UpdateSentimentAsync(int reviewId, string sentiment)
        {
            const string query = @"
                UPDATE dbo.ProductReviews
                SET SentimentResult = @Sentiment
                WHERE ReviewID = @ReviewID";

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await connection.ExecuteAsync(query, new { Sentiment = sentiment, ReviewID = reviewId });
        }
    }
}