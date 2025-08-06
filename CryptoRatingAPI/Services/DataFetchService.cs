using CryptoRatingAPI.Models;
using System.Data.SQLite;
using System.Text.Json;

namespace CryptoRatingAPI.Services;

/// <summary>
/// Service responsible for fetching historical coin data from the CoinGecko API
/// and storing it locally in an SQLite database.
/// </summary>
public class DataFetchService
{
    private const string ApiBaseUrl = "https://api.coingecko.com/api/v3/coins";
    private const string DbFilePath = "coin_history.db";
    private const int RequestDelayMs = 15000;
    private static readonly HttpClient _httpClient = new();

    private static readonly string[] CoinIds =
    {
        "bitcoin", "ethereum", "dogecoin", "ripple", "solana", "cardano", "tron", "sui", "stellar", "chainlink",
        "hyperliquid", "wrapped-beacon-eth", "litecoin", "monero", "nopecoin", "bittensor", "kaspa", "arbitrum", "render-token", "filecoin"
    };

    private static readonly string[] Dates = { "01-06-2025", "01-07-2025" };

    /// <summary>
    /// Fetches historical coin data for predefined coins and dates,
    /// and saves them to the local database.
    /// </summary>
    /// <returns>A list of successfully saved records for logging or debugging purposes.</returns>
    public async Task<List<string>> FetchAndSaveAllAsync()
    {
        EnsureDatabase();
        var saved = new List<string>();

        foreach (var coinId in CoinIds)
        {
            foreach (var date in Dates)
            {
                var record = await FetchCoinHistoryAsync(coinId, date);
                if (record != null)
                {
                    SaveToDatabase(record);
                    saved.Add($"{coinId} on {date}");
                }

                // Delay to avoid 429 TooManyRequests
                await Task.Delay(RequestDelayMs);
            }
        }

        return saved;
    }

    /// <summary>
    /// Ensures the SQLite database and the required table are created.
    /// </summary>
    private void EnsureDatabase()
    {
        if (!File.Exists(DbFilePath))
            SQLiteConnection.CreateFile(DbFilePath);

        using var conn = new SQLiteConnection($"Data Source={DbFilePath};Version=3;");
        conn.Open();

        string createTableSql = @"
            CREATE TABLE IF NOT EXISTS coin_history (
                coin_id TEXT NOT NULL,
                date TEXT NOT NULL,
                price_usd REAL,
                market_cap_usd REAL,
                total_volume_usd REAL,
                PRIMARY KEY (coin_id, date)
            );";

        using var cmd = new SQLiteCommand(createTableSql, conn);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Saves a single coin history record to the local database.
    /// </summary>
    /// <param name="record">The record to save.</param>
    private void SaveToDatabase(CoinHistoryRecord record)
    {
        using var conn = new SQLiteConnection($"Data Source={DbFilePath};Version=3;");
        conn.Open();

        string insertSql = @"
            INSERT OR REPLACE INTO coin_history
            (coin_id, date, price_usd, market_cap_usd, total_volume_usd)
            VALUES (@coin_id, @date, @price_usd, @market_cap_usd, @total_volume_usd);";

        using var cmd = new SQLiteCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("@coin_id", record.CoinId);
        cmd.Parameters.AddWithValue("@date", record.Date);
        cmd.Parameters.AddWithValue("@price_usd", record.PriceUsd);
        cmd.Parameters.AddWithValue("@market_cap_usd", record.MarketCapUsd);
        cmd.Parameters.AddWithValue("@total_volume_usd", record.TotalVolumeUsd);

        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Fetches historical price data for a specific coin and date from CoinGecko.
    /// </summary>
    /// <param name="coinId">The coin ID (e.g., bitcoin).</param>
    /// <param name="date">The date in DD-MM-YYYY format.</param>
    /// <returns>A <see cref="CoinHistoryRecord"/> with price and volume information, or null if data is unavailable.</returns>
    private async Task<CoinHistoryRecord?> FetchCoinHistoryAsync(string coinId, string date)
    {
        var url = $"{ApiBaseUrl}/{coinId}/history?date={date}&localization=false";

        try
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            if (!doc.RootElement.TryGetProperty("market_data", out var marketData))
                return null;

            return new CoinHistoryRecord
            {
                CoinId = coinId,
                Date = date,
                PriceUsd = ExtractUsdValue(marketData, "current_price"),
                MarketCapUsd = ExtractUsdValue(marketData, "market_cap"),
                TotalVolumeUsd = ExtractUsdValue(marketData, "total_volume")
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Helper method to extract USD values from a JSON property.
    /// </summary>
    /// <param name="marketData">The parent JSON object containing market data.</param>
    /// <param name="key">The key to look up (e.g., current_price).</param>
    /// <returns>The USD decimal value or 0 if not found or invalid.</returns>
    private decimal ExtractUsdValue(JsonElement marketData, string key)
    {
        try
        {
            if (marketData.TryGetProperty(key, out var obj) &&
                obj.TryGetProperty("usd", out var usdVal) &&
                usdVal.TryGetDecimal(out var value))
            {
                return value;
            }
        }
        catch { }

        return 0;
    }
}