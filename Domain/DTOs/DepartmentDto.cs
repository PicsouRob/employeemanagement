using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        [Required (ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; } = null!;
        public ICollection<EmployeeDto> Employees { get; set; } = new List<EmployeeDto>();
    }
}
