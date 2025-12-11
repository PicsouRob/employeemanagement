using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IPositionRepository
    {
        Task<IEnumerable<Position>> GetAllAsync();
        Task<Position?> GetByIdAsync(int id);
        Task<Position> GetByTitleAsync(string title);
        Task CreateAsync(Position position);
        Task UpdateAsync(Position position);
        Task DeleteAsync(Position position);
    }
}
