using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace Matchmaking.Application.Services;

/// <summary>
/// Availability service implementation using domain availability repository.
/// </summary>
public class AvailabilityService : IAvailabilityService
{
    private readonly IAvailabilityRepository _availabilityRepository;
    private readonly ILogger<AvailabilityService> _logger;

    /// <summary>
    /// Creates a new instance of <see cref="AvailabilityService"/>.
    /// </summary>
    public AvailabilityService(IAvailabilityRepository availabilityRepository, ILogger<AvailabilityService> logger)
    {
        _availabilityRepository = availabilityRepository ?? throw new ArgumentNullException(nameof(availabilityRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<bool> CheckAvailabilityAsync(Guid userId, DateTimeOffset when, CancellationToken cancellationToken = default)
    {
        try
        {
            var active = await _availabilityRepository.GetActiveByUserAsync(userId, cancellationToken).ConfigureAwait(false);
            var time = when.TimeOfDay;
            var day = when.DayOfWeek;

            // A player is considered available if any active availability covers the requested day/time.
            return active.Any(a =>
                a.DayOfWeek == day &&
                a.StartTime <= time &&
                a.EndTime > time &&
                a.IsActive);
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("CheckAvailabilityAsync cancelled for player {PlayerId}", userId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking availability for player {PlayerId}", userId);
            throw;
        }
    }

    public Task<bool> CheckAvailabilityAsync(AvailabilityDto dto, CancellationToken cancellationToken = default)
    {
        using var result = CheckAvailabilityAsync(dto.UserId,
            new DateTimeOffset(DateTime.Now.Date.Add(dto.StartTime), TimeSpan.Zero),
            cancellationToken);
        return result;
    }

    /// <inheritdoc />
    public async Task CreateAvailabilityAsync(Guid playerId, DateTimeOffset when, CancellationToken cancellationToken = default)
    {
        try
        {
            // NOTE: The domain repository exposes only Add/Update/Remove methods and availability model
            // requires CourtId, StartTime and EndTime. The IAvailabilityService signature only carries
            // a single DateTimeOffset. To avoid adding new repository methods or changing the
            // application interface in this change, create a minimal availability entry where:
            //  - CourtId is left as Guid.Empty (caller should provide an explicit CourtId in a future change)
            //  - EndTime is StartTime + 1 hour (default duration)
            //
            // Recommend: Update IAvailabilityService to accept courtId and explicit start/end times,
            // or add repository helper methods like CreateOrUpdateAsync that accept the simpler parameters.

            var availability = new Availability
            {
                Id = Guid.NewGuid(),
                UserId = playerId,
                CourtId = Guid.Empty,
                DayOfWeek = when.DayOfWeek,
                StartTime = when.TimeOfDay,
                EndTime = when.TimeOfDay.Add(TimeSpan.FromHours(1)),
                IsActive = true
            };

            await _availabilityRepository.AddAsync(availability, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("CreateAvailabilityAsync cancelled for player {PlayerId}", playerId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating availability for player {PlayerId}", playerId);
            throw;
        }
    }

    public async Task CreateAvailabilityAsync(AvailabilityDto availabilityDto, CancellationToken cancellationToken = default)
    {
        await CreateAvailabilityAsync(availabilityDto.UserId,
            new DateTimeOffset(DateTime.Now.Date.Add(availabilityDto.StartTime), TimeSpan.Zero),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<IEnumerable<AvailabilityDto>> GetUserAvailabilityAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var active = await _availabilityRepository.GetActiveByUserAsync(userId, cancellationToken).ConfigureAwait(false);

        return active.Select(a => new AvailabilityDto
        {
            Id = a.Id,
            UserId = a.UserId,
            CourtId = a.CourtId,
            DayOfWeek = a.DayOfWeek,
            StartTime = a.StartTime,
            EndTime = a.EndTime,
            IsActive = a.IsActive
        });
    }
}