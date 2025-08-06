namespace CryptoRatingAPI.Models;

/// <summary>
/// Represents historical pricing data for a specific cryptocurrency on a given date.
/// </summary>
public class CoinHistoryRecord
{
    /// <summary>
    /// Gets or sets the unique identifier of the coin (e.g., "bitcoin").
    /// </summary>
    public string CoinId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the historical date for the record in DD-MM-YYYY format.
    /// </summary>
    public string Date { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price of the coin in USD on the specified date.
    /// </summary>
    public decimal PriceUsd { get; set; }

    /// <summary>
    /// Gets or sets the market capitalization of the coin in USD on the specified date.
    /// </summary>
    public decimal MarketCapUsd { get; set; }

    /// <summary>
    /// Gets or sets the total trading volume of the coin in USD on the specified date.
    /// </summary>
    public decimal TotalVolumeUsd { get; set; }
}
