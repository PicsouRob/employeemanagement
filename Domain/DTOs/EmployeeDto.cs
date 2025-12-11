using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "El departamento es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El departamento es obligatorio")]
        public int DepartmentId { get; set; }
        [Required(ErrorMessage = "La posición es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La posición es obligatoria")]
        public int PositionId { get; set; }
        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El salario es obligatorio")]
        [Range(double.MinValue, double.MaxValue, ErrorMessage = "El salario es obligatorio")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public bool IsActive { get; set; }
        public int YearsInCompany => (DateTime.Now.Year - StartDate.Year);
        public int MonthsInCompany => (DateTime.Now.Month - StartDate.Month + 12 * YearsInCompany) % 12;
        public decimal AFP => Salary * 0.0287m;
        public decimal ARS => Salary * 0.0304m;
        public decimal ISR => CalculateISR();
        public decimal TotalDeductions => AFP + ARS + ISR;
        public decimal NetSalary => Salary - TotalDeductions;

        private decimal CalculateISR()
        {
            decimal annual = Salary * 12;
            
            return annual switch
            {
                <= 416220m => 0,
                <= 624329m => (annual - 416220m) * 0.15m / 12,
                <= 867123m => (annual - 624329m) * 0.20m / 12 + 31216m / 12,
                _ => (annual - 867123m) * 0.25m / 12 + 65060m / 12
            };
        }
    }
}
