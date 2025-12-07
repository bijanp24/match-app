using MatchApp.Application.DTOs;
using MatchApp.Application.Interfaces;
using MatchApp.Core.Entities;
using MatchApp.Core.Interfaces;

namespace MatchApp.Application.Services;

public class MatchService : IMatchService
{
    private readonly IUnitOfWork _unitOfWork;

    public MatchService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<MatchDto>> GetAllMatchesAsync()
    {
        var matches = await _unitOfWork.Matches.GetAllAsync();
        return await Task.WhenAll(matches.Select(async m => await MapToDto(m)));
    }

    public async Task<MatchDto?> GetMatchByIdAsync(Guid id)
    {
        var match = await _unitOfWork.Matches.GetByIdAsync(id);
        return match == null ? null : await MapToDto(match);
    }

    public async Task<IEnumerable<MatchDto>> GetMatchesByUserIdAsync(Guid userId)
    {
        var allParticipants = await _unitOfWork.MatchParticipants.GetAllAsync();
        var userParticipants = allParticipants.Where(p => p.UserId == userId);
        var matchIds = userParticipants.Select(p => p.MatchId).Distinct();

        var matches = new List<MatchDto>();
        foreach (var matchId in matchIds)
        {
            var match = await _unitOfWork.Matches.GetByIdAsync(matchId);
            if (match != null)
            {
                matches.Add(await MapToDto(match));
            }
        }

        return matches;
    }

    public async Task<MatchDto> CreateMatchAsync(CreateMatchDto createMatchDto)
    {
        var match = new Match
        {
            Title = createMatchDto.Title,
            Description = createMatchDto.Description,
            Status = MatchStatus.Pending
        };

        await _unitOfWork.Matches.AddAsync(match);
        await _unitOfWork.SaveChangesAsync();

        foreach (var userId in createMatchDto.ParticipantUserIds)
        {
            var participant = new MatchParticipant
            {
                MatchId = match.Id,
                UserId = userId,
                Status = ParticipantStatus.Pending
            };
            await _unitOfWork.MatchParticipants.AddAsync(participant);
        }

        await _unitOfWork.SaveChangesAsync();

        return await MapToDto(match);
    }

    public async Task<MatchDto?> UpdateMatchAsync(Guid id, UpdateMatchDto updateMatchDto)
    {
        var match = await _unitOfWork.Matches.GetByIdAsync(id);
        if (match == null) return null;

        if (updateMatchDto.Title != null) match.Title = updateMatchDto.Title;
        if (updateMatchDto.Description != null) match.Description = updateMatchDto.Description;
        if (updateMatchDto.Status != null) match.Status = updateMatchDto.Status.Value;
        if (updateMatchDto.CompatibilityScore != null) match.CompatibilityScore = updateMatchDto.CompatibilityScore;

        await _unitOfWork.Matches.UpdateAsync(match);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDto(match);
    }

    public async Task<bool> DeleteMatchAsync(Guid id)
    {
        var match = await _unitOfWork.Matches.GetByIdAsync(id);
        if (match == null) return false;

        await _unitOfWork.Matches.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private async Task<MatchDto> MapToDto(Match match)
    {
        var allParticipants = await _unitOfWork.MatchParticipants.GetAllAsync();
        var matchParticipants = allParticipants.Where(p => p.MatchId == match.Id);

        var participantDtos = new List<MatchParticipantDto>();
        foreach (var participant in matchParticipants)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(participant.UserId);
            if (user != null)
            {
                participantDtos.Add(new MatchParticipantDto(
                    participant.Id,
                    participant.UserId,
                    $"{user.FirstName} {user.LastName}",
                    participant.Status,
                    participant.RespondedAt
                ));
            }
        }

        return new MatchDto(
            match.Id,
            match.Title,
            match.Description,
            match.Status,
            match.MatchedAt,
            match.CompatibilityScore,
            match.CreatedAt,
            participantDtos
        );
    }
}
