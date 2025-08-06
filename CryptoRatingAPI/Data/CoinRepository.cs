using System.Data.SQLite;

namespace CryptoRatingAPI.Data;

/// <summary>
/// Repository class for accessing coin history data stored in a local SQLite database.
/// </summary>
public class CoinRepository
{
    private readonly string _dbPath = "coin_history.db";

    /// <summary>
    /// Retrieves a list of unique coin IDs available in the database.
    /// </summary>
    /// <returns>A list of coin ID strings.</returns>
    public async Task<List<string>> GetAllCoinIdsAsync()
    {
        var ids = new HashSet<string>();
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        await conn.OpenAsync();

        var cmd = new SQLiteCommand("SELECT DISTINCT coin_id FROM coin_history", conn);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            ids.Add(reader.GetString(0));

        return ids.ToList();
    }

    /// <summary>
    /// Retrieves the historical price data for a given coin on two specific dates.
    /// </summary>
    /// <param name="coinId">The unique identifier of the coin.</param>
    /// <returns>A tuple containing the prices for the two dates, or null if not available.</returns>
    public async Task<(decimal?, decimal?)> GetPriceDataAsync(string coinId)
    {
        decimal? priceStart = null, priceEnd = null;
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        await conn.OpenAsync();

        var cmd = new SQLiteCommand("SELECT date, price_usd FROM coin_history WHERE coin_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", coinId);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            string date = reader.GetString(0);
            decimal price = reader.GetDecimal(1);

            if (date == "01-06-2025") priceStart = price;
            if (date == "01-07-2025") priceEnd = price;
        }

        return (priceStart, priceEnd);
    }
}
