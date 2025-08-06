using Microsoft.AspNetCore.Mvc;
using CryptoRatingAPI.Services;

namespace CryptoRatingAPI.Controllers;

/// <summary>
/// API controller for fetching and storing historical coin data from CoinGecko.
/// </summary>
[ApiController]
[Route("[controller]")]
public class FetchController : ControllerBase
{
    private readonly DataFetchService _fetchService;

    /// <summary>
    /// Initializes a new instance of the <see cref="FetchController"/> class.
    /// </summary>
    /// <param name="fetchService">The service responsible for fetching and saving coin data.</param>
    public FetchController(DataFetchService fetchService)
    {
        _fetchService = fetchService;
    }

    /// <summary>
    /// Fetches historical data for predefined coins and stores them in a local SQLite database.
    /// </summary>
    /// <returns>A response containing the number of saved records and their details.</returns>
    [HttpPost]
    public async Task<IActionResult> Fetch()
    {
        var savedItems = await _fetchService.FetchAndSaveAllAsync();
        return Ok(new { saved = savedItems.Count, details = savedItems });
    }
}
