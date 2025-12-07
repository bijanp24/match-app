using MatchApp.Core.Entities;

namespace MatchApp.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Match> Matches { get; }
    IRepository<MatchParticipant> MatchParticipants { get; }
    Task<int> SaveChangesAsync();
}
