using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces.Repositories;
using Infrastructure.Context;

namespace Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Employee>> GetAllAsync() =>
            await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .ToListAsync();

        public async Task<Employee?> GetByIdAsync(int id) =>
            await _context.Employees.Include(e => e.Department)
            .Include(e => e.Position)
            .FirstAsync(e => e.Id == id);

        public async Task<Employee> GetByNameAsync(string name)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Name == name);

            return employee!;
        }

        public async Task CreateAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Entry(employee).CurrentValues.SetValues(employee);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();
        }
    }
}
