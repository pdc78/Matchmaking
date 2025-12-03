using Matchmaking.Domain.Entities;

namespace Matchmaking.Domain.Interfaces
{
    /// <summary>
    /// Repository abstraction for querying player/user data required by application services.
    /// Add concrete implementation in the infrastructure layer.
    /// </summary>
    public interface IPlayerRepository
    {
        /// <summary>
        /// Returns players that match the supplied skill level heuristic.
        /// </summary>
        /// <param name="skillLevel">Requested skill level.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task<IReadOnlyList<User>> GetPlayersBySkillAsync(int skillLevel, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a player/user by id.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}