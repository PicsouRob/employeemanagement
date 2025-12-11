using Domain.Entities;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;

namespace Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository) 
            => this.departmentRepository = departmentRepository;

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
            => await departmentRepository.GetAllAsync();

        public async Task<Department?> GetDepartmentByIdAsync(int id)
            => await departmentRepository.GetByIdAsync(id);

        public async Task<Department> GetDepartmentByNameAsync(string name)
            => await departmentRepository.GetByNameAsync(name);

        public async Task CreateDepartmentAsync(Department department)
        {
            try
            {
                var existedDepartment = await GetDepartmentByNameAsync(department.Name);

                if(existedDepartment != null) throw new Exception($"Ya existe una department con el nombre {department.Name}");

                await departmentRepository.CreateAsync(department);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task UpdateDepartmentAsync(Department department)
        {
            try
            {
                var existedDepartment = await GetDepartmentByIdAsync(department.Id)
                    ?? throw new Exception($"No existe department with name {department.Name}");

                await departmentRepository.UpdateAsync(department);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            try
            {
                var department = await GetDepartmentByIdAsync(id)
                ?? throw new Exception($"No existe department with id {id}");

                await departmentRepository.DeleteAsync(department);
            }
            catch (Exception exception)
            {
                throw new Exception($"{exception.Message}");
            }
        }
    }
}
