using MatchApp.Application.DTOs;

namespace MatchApp.Application.Interfaces;

public interface IMatchService
{
    Task<IEnumerable<MatchDto>> GetAllMatchesAsync();
    Task<MatchDto?> GetMatchByIdAsync(Guid id);
    Task<IEnumerable<MatchDto>> GetMatchesByUserIdAsync(Guid userId);
    Task<MatchDto> CreateMatchAsync(CreateMatchDto createMatchDto);
    Task<MatchDto?> UpdateMatchAsync(Guid id, UpdateMatchDto updateMatchDto);
    Task<bool> DeleteMatchAsync(Guid id);
}
