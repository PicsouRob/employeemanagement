using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces.Repositories;
using Infrastructure.Context;

namespace Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Department>> GetAllAsync() =>
            await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

        public async Task<Department?> GetByIdAsync(int id) =>
            await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

        public async Task<Department> GetByNameAsync(string name)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Name == name);

            return department!;
        }

        public async Task CreateAsync(Department department)
        {
            await _context.Departments.AddAsync(department);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Update(department);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Department department)
        {
            _context.Departments.Remove(department);

            await _context.SaveChangesAsync();
        }
    }
}
