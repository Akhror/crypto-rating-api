using CryptoRatingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CryptoRatingAPI.Controllers;

/// <summary>
/// API controller to provide coin ratings.
/// Supports optional filtering by the first letter of the coin ID.
/// </summary>
[ApiController]
[Route("[controller]")]
public class RatingController : ControllerBase
{
    private readonly RatingService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="RatingController"/> class.
    /// </summary>
    /// <param name="service">Injected rating service.</param>
    public RatingController(RatingService service) => _service = service;

    /// <summary>
    /// Gets ratings for all available coins.
    /// Optionally filter results by coin ID starting letter.
    /// </summary>
    /// <param name="startsWith">Optional character to filter coin IDs.</param>
    /// <returns>A list of coins with their calculated ratings.</returns>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? startsWith)
    {
        var result = await _service.GetRatingsAsync(startsWith);
        return Ok(result);
    }
}
