using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Enums;
using Matchmaking.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Matchmaking.Application.Services;

/// <summary>
/// Orchestrates creation and persistence of match requests.
/// </summary>
public class MatchRequestService : IMatchRequestService
{
    private readonly IMatchRequestRepository _matchRequestRepository;
    private readonly ILogger<MatchRequestService> _logger;

    /// <summary>
    /// Creates a new instance of <see cref="MatchRequestService"/>.
    /// </summary>
    public MatchRequestService(IMatchRequestRepository matchRequestRepository, ILogger<MatchRequestService> logger)
    {
        _matchRequestRepository = matchRequestRepository ?? throw new ArgumentNullException(nameof(matchRequestRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Guid> CreateMatchRequestAsync(IEnumerable<Guid> playerIds, CancellationToken cancellationToken = default)
    {
        if (playerIds == null)
        {
            throw new ArgumentNullException(nameof(playerIds));
        }

        try
        {
            // Build domain entity and persist using repository's AddAsync (repository does not expose CreateAsync).
            var ids = playerIds.ToList();
            var matchRequest = new MatchRequest
            {
                Id = Guid.NewGuid(),
                HostUserId = ids.FirstOrDefault(), // Host not provided by API; using first player as placeholder.
                CourtId = Guid.Empty, // Placeholder - caller should supply this in a future API change.
                MatchDate = DateTime.UtcNow,
                Duration = TimeSpan.FromHours(1),
                PlayersNeeded = ids.Count,
                Status = MatchRequestStatus.Pending,
            };

            await _matchRequestRepository.AddAsync(matchRequest, cancellationToken).ConfigureAwait(false);
            return matchRequest.Id;
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("CreateMatchRequestAsync cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating match request for players");
            throw;
        }
    }

    /// <summary>
    /// Create match request from DTO.
    /// </summary>
    public async Task<Guid> CreateMatchRequestAsync(MatchRequestDto matchRequestDto, CancellationToken cancellationToken = default)
    {
        if (matchRequestDto == null)
        {
            throw new ArgumentNullException(nameof(matchRequestDto));
        }

        var matchRequest = new MatchRequest
        {
            Id = Guid.NewGuid(),
            HostUserId = matchRequestDto.HostUserId,
            CourtId = matchRequestDto.CourtId,
            MatchDate = matchRequestDto.MatchDate,
            Duration = matchRequestDto.Duration,
            PlayersNeeded = matchRequestDto.PlayersNeeded,
            Status = matchRequestDto.Status
        };

        await _matchRequestRepository.AddAsync(matchRequest, cancellationToken).ConfigureAwait(false);
        return matchRequest.Id;
    }

    /// <summary>
    /// Returns all match requests converted to DTOs.
    /// </summary>
    public async Task<IEnumerable<MatchRequestDto>> GetAllMatchRequestAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _matchRequestRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
            return entities?.Select(ToDto) ?? Enumerable.Empty<MatchRequestDto>();
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("GetAllMatchRequestAsync cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all match requests");
            throw;
        }
    }

    /// <summary>
    /// Returns pending match requests converted to DTOs.
    /// </summary>
    public async Task<IEnumerable<MatchRequestDto>> GetAllPendingMatchRequestAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var entities = await _matchRequestRepository.GetPendingAsync(cancellationToken).ConfigureAwait(false);
            return entities?.Select(ToDto) ?? Enumerable.Empty<MatchRequestDto>();
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("GetAllPendingMatchRequestAsync cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending match requests");
            throw;
        }
    }

    private static MatchRequestDto ToDto(MatchRequest e)
    {
        return new MatchRequestDto
        {
            Id = e.Id,
            HostUserId = e.HostUserId,
            CourtId = e.CourtId,
            MatchDate = e.MatchDate,
            Duration = e.Duration,
            PlayersNeeded = e.PlayersNeeded,
            Status = e.Status
        };
    }
}