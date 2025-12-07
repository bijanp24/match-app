using MatchApp.Application.DTOs;
using MatchApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MatchApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly IMatchService _matchService;
    private readonly ILogger<MatchesController> _logger;

    public MatchesController(IMatchService matchService, ILogger<MatchesController> logger)
    {
        _matchService = matchService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetAllMatches()
    {
        try
        {
            var matches = await _matchService.GetAllMatchesAsync();
            return Ok(matches);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all matches");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MatchDto>> GetMatch(Guid id)
    {
        try
        {
            var match = await _matchService.GetMatchByIdAsync(id);
            if (match == null)
                return NotFound($"Match with ID {id} not found");

            return Ok(match);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting match {MatchId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetMatchesByUser(Guid userId)
    {
        try
        {
            var matches = await _matchService.GetMatchesByUserIdAsync(userId);
            return Ok(matches);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting matches for user {UserId}", userId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<MatchDto>> CreateMatch([FromBody] CreateMatchDto createMatchDto)
    {
        try
        {
            var match = await _matchService.CreateMatchAsync(createMatchDto);
            return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, match);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating match");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MatchDto>> UpdateMatch(Guid id, [FromBody] UpdateMatchDto updateMatchDto)
    {
        try
        {
            var match = await _matchService.UpdateMatchAsync(id, updateMatchDto);
            if (match == null)
                return NotFound($"Match with ID {id} not found");

            return Ok(match);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating match {MatchId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMatch(Guid id)
    {
        try
        {
            var result = await _matchService.DeleteMatchAsync(id);
            if (!result)
                return NotFound($"Match with ID {id} not found");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting match {MatchId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
