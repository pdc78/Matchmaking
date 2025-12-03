using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Application.Services
{
    public class CourtService : ICourtService
    {
        private readonly ICourtRepository _repo;

        public CourtService(ICourtRepository repo)
        {
            _repo = repo;
        }

        public async Task<CourtDto> CreateAsync(CourtDto dto)
        {
            var court = new Court(
                id: Guid.NewGuid(),
                name: dto.Name!,
                location: dto.Location
            );

            await _repo.AddAsync(court);

            dto.Id = court.Id;
            return dto;
        }

        public async Task<CourtDto?> GetByIdAsync(Guid id)
        {
            var court = await _repo.GetByIdAsync(id);
            if (court == null) return null;

            return new CourtDto
            {
                Id = court.Id,
                Name = court.Name,
                Location = court.Location
            };
        }

        public async Task<IEnumerable<CourtDto>> GetAllAsync()
        {
            var courts = await _repo.GetAllAsync();

            return courts.Select(c => new CourtDto
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location
            });
        }
    }
}
