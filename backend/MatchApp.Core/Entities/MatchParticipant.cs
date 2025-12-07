namespace MatchApp.Core.Entities;

public class MatchParticipant : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid MatchId { get; set; }
    public Match Match { get; set; } = null!;

    public ParticipantStatus Status { get; set; } = ParticipantStatus.Pending;
    public DateTime? RespondedAt { get; set; }
}

public enum ParticipantStatus
{
    Pending,
    Accepted,
    Rejected
}
