using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces.Repositories;
using Infrastructure.Context;

namespace Infrastructure.Repositories
{
    public class PositionRepository : IPositionRepository
    {
        private readonly AppDbContext _context;

        public PositionRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Position>> GetAllAsync() =>
            await _context.Positions
                .Include(p => p.Employees)
                .ToListAsync();

        public async Task<Position?> GetByIdAsync(int id) =>
            await _context.Positions
                .Include(p => p.Employees)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<Position> GetByTitleAsync(string title)
        {
            var position = await _context.Positions
                .FirstOrDefaultAsync(p => p.Title == title);

            return position!;
        }

        public async Task CreateAsync(Position position)
        {
            await _context.Positions.AddAsync(position);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Position position)
        {
            _context.Entry(position).CurrentValues.SetValues(position);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Position position)
        {
            _context.Positions.Remove(position);

            await _context.SaveChangesAsync();
        }
    }
}
