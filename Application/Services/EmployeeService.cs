using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository) => _employeeRepository = employeeRepository;

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync() =>
            await _employeeRepository.GetAllAsync();

        public async Task<Employee?> GeEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            return employee!;
        }

        public async Task<Employee> GetEmployeeByNameAsync(string name)
        {
            var employee = await _employeeRepository.GetByNameAsync(name);

            return employee;
        }

        public async Task CreateEmployeeAsync(Employee employee)
        {
            try
            {
                var existedEmployee = await GetEmployeeByNameAsync(employee.Name);

                if (existedEmployee != null)
                {
                    throw new Exception($"Empleado con el nombre {employee.Name} ya existe");
                }

                await _employeeRepository.CreateAsync(employee);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                var existedEmployee = await GeEmployeeByIdAsync(employee.Id)
                ?? throw new Exception($"No existe empleado con el nombre {employee.Name}");

                await _employeeRepository.UpdateAsync(employee);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await GeEmployeeByIdAsync(id)
                    ?? throw new Exception($"No existe empleado con el id {id}");

                await _employeeRepository.DeleteAsync(employee);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }
    }
}
