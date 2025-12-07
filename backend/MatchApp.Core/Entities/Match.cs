namespace MatchApp.Core.Entities;

public class Match : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Pending;
    public DateTime? MatchedAt { get; set; }
    public double? CompatibilityScore { get; set; }

    public ICollection<MatchParticipant> Participants { get; set; } = new List<MatchParticipant>();
}

public enum MatchStatus
{
    Pending,
    Active,
    Accepted,
    Rejected,
    Expired
}
