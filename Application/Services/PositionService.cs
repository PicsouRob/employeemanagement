using Domain.Entities;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class PositionService : IPositionService
    {
        private readonly IPositionRepository positionRepository;
        private readonly ILogger<PositionService> _logger;

        public PositionService(IPositionRepository positionRepository, ILogger<PositionService> logger)
        {
            this.positionRepository = positionRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<Position>> GetAllPositionsAsync()
            => await positionRepository.GetAllAsync();

        public async Task<Position?> GetPositionByIdAsync(int id)
            => await positionRepository.GetByIdAsync(id);

        public async Task<Position> GetPositionByTitleAsync(string title)
            => await positionRepository.GetByTitleAsync(title);

        public async Task CreatePositionAsync(Position position)
        {
            try
            {
                var existedPosition = await GetPositionByTitleAsync(position.Title);

                // Si existe una posición con el mismo título, devolver error
                if (existedPosition != null) throw new Exception($"Ya existe una posición con el título {position.Title}");

                    await positionRepository.CreateAsync(position);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task UpdatePositionAsync(Position position)
        {
            try
            {
                var existedPosition = await GetPositionByIdAsync(position.Id)
                    ?? throw new Exception($"No existe esta posición con el id {position.Id}");

                await positionRepository.UpdateAsync(position);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task DeletePositionAsync(int id)
        {
            try
            {
                var position = await GetPositionByIdAsync(id)
                    ?? throw new Exception($"No existe posición con el id {id}");

                await positionRepository.DeleteAsync(position);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }
    }
}
