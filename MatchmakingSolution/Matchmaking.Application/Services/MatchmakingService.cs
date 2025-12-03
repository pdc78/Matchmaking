using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Matchmaking.Application.Services
{
    /// <summary>
    /// Implements matchmaking logic by using domain repositories to find suitable players.
    /// </summary>
    public class MatchmakingService : IMatchmakingService
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ILogger<MatchmakingService> _logger;

        /// <summary>
        /// Creates a new instance of <see cref="MatchmakingService"/>.
        /// </summary>
        public MatchmakingService(
            IPlayerRepository playerRepository,
            IAvailabilityRepository availabilityRepository,
            ILogger<MatchmakingService> logger)
        {
            _playerRepository = playerRepository ?? throw new ArgumentNullException(nameof(playerRepository));
            _availabilityRepository = availabilityRepository ?? throw new ArgumentNullException(nameof(availabilityRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task<IReadOnlyCollection<Guid>> FindPlayersForMatchAsync(int skillLevel, int count, CancellationToken cancellationToken = default)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            try
            {
                // Query players filtered by skill from domain repository.
                var candidates = await _playerRepository.GetPlayersBySkillAsync(skillLevel, cancellationToken).ConfigureAwait(false);

                var available = new List<Guid>(capacity: Math.Min(count, 16));
                foreach (var player in candidates)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    // Use existing availability repo to determine if the player has any active availability.
                    var activeAvailabilities = await _availabilityRepository.GetActiveByUserAsync(player.Id, cancellationToken).ConfigureAwait(false);
                    if (activeAvailabilities != null && activeAvailabilities.Any())
                    {
                        available.Add(player.Id);
                        if (available.Count >= count)
                        {
                            break;
                        }
                    }
                }

                return available;
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug("FindPlayersForMatchAsync cancelled for skillLevel {SkillLevel}", skillLevel);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while finding players for match (skill={SkillLevel})", skillLevel);
                throw;
            }
        }
    }
}