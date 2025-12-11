using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        [Required]
        public int PositionId { get; set; }
        public Position? Position { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required, Range(0, 9999999)]
        public decimal Salary { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Calculados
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
