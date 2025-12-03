using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;
using Matchmaking.Infrastructure.Persistence;

namespace Matchmaking.Infrastructure.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly InMemoryDatabase _db;
        private readonly object _lock = new();

        public InMemoryUserRepository(InMemoryDatabase db)
        {
            _db = db;
        }

        public Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            if (user is null) throw new ArgumentNullException(nameof(user));
            cancellationToken.ThrowIfCancellationRequested();

            lock (_lock)
            {
                if (user.Id == Guid.Empty)
                {
                    user.Id = Guid.NewGuid();
                }

                _db.Users.Add(user);
            }

            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Return a snapshot to avoid callers mutating the underlying list.
            IReadOnlyList<User> snapshot;
            lock (_lock)
            {
                snapshot = _db.Users.ToList();
            }

            return Task.FromResult(snapshot);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty) return Task.FromResult<User?>(null);
            cancellationToken.ThrowIfCancellationRequested();

            User? user;
            lock (_lock)
            {
                user = _db.Users.FirstOrDefault(u => u.Id == id);
            }

            return Task.FromResult(user);
        }

        public Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name)) return Task.FromResult<User?>(null);
            cancellationToken.ThrowIfCancellationRequested();

            User? user;
            lock (_lock)
            {
                user = _db.Users.FirstOrDefault(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase));
            }

            return Task.FromResult(user);
        }

        public Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (id == Guid.Empty) return Task.CompletedTask;
            cancellationToken.ThrowIfCancellationRequested();

            lock (_lock)
            {
                var existing = _db.Users.FirstOrDefault(u => u.Id == id);
                if (existing != null)
                {
                    _db.Users.Remove(existing);
                }
            }

            return Task.CompletedTask;
        }

        public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            if (user is null) throw new ArgumentNullException(nameof(user));
            if (user.Id == Guid.Empty) throw new ArgumentException("User must have an Id to update.", nameof(user));
            cancellationToken.ThrowIfCancellationRequested();

            lock (_lock)
            {
                var idx = _db.Users.FindIndex(u => u.Id == user.Id);
                if (idx >= 0)
                {
                    _db.Users[idx] = user;
                }
                else
                {
                    // If not found, add as upsert behaviour
                    _db.Users.Add(user);
                }
            }

            return Task.CompletedTask;
        }
    }
}