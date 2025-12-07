using MatchApp.Core.Entities;

namespace MatchApp.Application.DTOs;

public record MatchDto(
    Guid Id,
    string Title,
    string? Description,
    MatchStatus Status,
    DateTime? MatchedAt,
    double? CompatibilityScore,
    DateTime CreatedAt,
    List<MatchParticipantDto> Participants
);

public record MatchParticipantDto(
    Guid Id,
    Guid UserId,
    string UserName,
    ParticipantStatus Status,
    DateTime? RespondedAt
);

public record CreateMatchDto(
    string Title,
    string? Description,
    List<Guid> ParticipantUserIds
);

public record UpdateMatchDto(
    string? Title,
    string? Description,
    MatchStatus? Status,
    double? CompatibilityScore
);
