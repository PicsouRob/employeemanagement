
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs
{
    public class PositionDto
    {
        public int Id { get; set; }
        [Required (ErrorMessage = "El título es obligatorio")]
        public string Title { get; set; } = null!;
        public ICollection<EmployeeDto> Employees { get; set; } = new List<EmployeeDto>();
    }
}   
