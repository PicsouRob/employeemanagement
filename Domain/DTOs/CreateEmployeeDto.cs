using Domain.Entities;

namespace Domain.DTOs
{
    public class CreateEmployeeDto
    {
        public List<Department> Departments { get; set; } = new List<Department>();
        public List<Position> Positions { get; set; } = new List<Position>();
        public EmployeeDto EmployeeDto { get; set; } = new EmployeeDto();
    }
}
