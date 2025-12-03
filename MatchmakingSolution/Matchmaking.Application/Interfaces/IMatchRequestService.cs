using Matchmaking.Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Application.Interfaces;

/// <summary>
/// Handles creation of match requests and orchestration to persist them.
/// </summary>
public interface IMatchRequestService
{
    /// <summary>
    /// Creates a match request for the provided set of players and returns the new match request id.
    /// </summary>
    /// <param name="playerIds">Player identifiers to include in the match.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Identifier of the created match request.</returns>
    Task<Guid> CreateMatchRequestAsync(MatchRequestDto matchRequestDto, CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequestDto>> GetAllPendingMatchRequestAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequestDto>> GetAllMatchRequestAsync(CancellationToken cancellationToken = default);
}