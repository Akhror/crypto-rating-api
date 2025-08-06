using CryptoRatingAPI.Data;

namespace CryptoRatingAPI.Services;

/// <summary>
/// Service responsible for calculating coin ratings based on historical data and defined business rules.
/// </summary>
public class RatingService
{
    private readonly CoinRepository _repo;

    /// <summary>
    /// Initializes a new instance of the <see cref="RatingService"/> class.
    /// </summary>
    /// <param name="repo">The repository used for accessing historical coin data.</param>
    public RatingService(CoinRepository repo) => _repo = repo;

    /// <summary>
    /// Retrieves and calculates ratings for all coin IDs, optionally filtered by a starting letter.
    /// </summary>
    /// <param name="startsWith">Optional character to filter coin IDs that start with it.</param>
    /// <returns>A list of coin ID and rating pairs.</returns>
    public async Task<List<object>> GetRatingsAsync(string? startsWith = null)
    {
        var ids = await _repo.GetAllCoinIdsAsync();
        var result = new List<object>();

        foreach (var id in ids)
        {
            if (!string.IsNullOrWhiteSpace(startsWith) && !id.StartsWith(startsWith, StringComparison.OrdinalIgnoreCase))
                continue;

            var rating = await CalculateRatingAsync(id);
            result.Add(new { id, rating });
        }

        return result;
    }

    /// <summary>
    /// Calculates the rating for a specific coin ID using its price change and ID-based rules.
    /// </summary>
    /// <param name="coinId">The coin ID to evaluate.</param>
    /// <returns>An integer rating value between 0 and 100.</returns>
    private async Task<int> CalculateRatingAsync(string coinId)
    {
        var (start, end) = await _repo.GetPriceDataAsync(coinId);
        int rating = 50;

        if (start.HasValue && end.HasValue && start > 0)
        {
            decimal change = ((end.Value - start.Value) / start.Value) * 100;
            rating += (int)Math.Round(change);
        }

        if (coinId.Length < 6)
            rating -= 10;

        if (coinId.StartsWith("t", StringComparison.OrdinalIgnoreCase))
            rating += 15;

        return Math.Clamp(rating, 0, 100);
    }
}