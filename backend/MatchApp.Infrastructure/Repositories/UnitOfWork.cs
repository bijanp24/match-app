using MatchApp.Core.Entities;
using MatchApp.Core.Interfaces;
using MatchApp.Infrastructure.Data;

namespace MatchApp.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IRepository<User>? _users;
    private IRepository<Match>? _matches;
    private IRepository<MatchParticipant>? _matchParticipants;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);

    public IRepository<Match> Matches => _matches ??= new Repository<Match>(_context);

    public IRepository<MatchParticipant> MatchParticipants =>
        _matchParticipants ??= new Repository<MatchParticipant>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
