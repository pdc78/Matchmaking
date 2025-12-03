namespace Matchmaking.Application.Interfaces;

/// <summary>
/// Provides core matchmaking operations.
/// </summary>
public interface IMatchmakingService
{
    /// <summary>
    /// Finds a collection of player IDs suitable for a match given skill and desired player count.
    /// </summary>
    /// <param name="skillLevel">Target skill level for match composition.</param>
    /// <param name="count">Number of players to find.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Read-only collection of player identifiers selected for the match.</returns>
    Task<IReadOnlyCollection<Guid>> FindPlayersForMatchAsync(int skillLevel, int count, CancellationToken cancellationToken = default);
}