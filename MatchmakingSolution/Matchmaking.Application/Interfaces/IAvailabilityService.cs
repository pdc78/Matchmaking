using Matchmaking.Domain.Dtos;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Application.Interfaces
{
    /// <summary>
    /// Manages player availability records.
    /// </summary>
    public interface IAvailabilityService
    {
        /// <summary>
        /// Checks whether a given player is available at the specified time.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="when">Time to check availability for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True when the player is available; otherwise false.</returns>
        Task<bool> CheckAvailabilityAsync(Guid playerId, DateTimeOffset when, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks whether a given player is available at the specified time.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="when">Time to check availability for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True when the player is available; otherwise false.</returns>
        Task<bool> CheckAvailabilityAsync(AvailabilityDto dto, CancellationToken cancellationToken = default);


        /// <summary>
        /// Creates or updates availability for a player at the specified time.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="when">Time for availability.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task CreateAvailabilityAsync(Guid playerId, DateTimeOffset when, CancellationToken cancellationToken = default);



        /// <summary>
        /// Creates or updates availability for a player at the specified time.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="when">Time for availability.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task CreateAvailabilityAsync(AvailabilityDto availabilityDto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously retrieves the availability information for the specified user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose availability is to be retrieved.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a collection of availability
        /// data for the specified user. The collection is empty if no availability information is found.</returns>
        
        Task<IEnumerable<AvailabilityDto>> GetUserAvailabilityAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}