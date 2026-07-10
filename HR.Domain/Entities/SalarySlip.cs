namespace HR.Domain.Entities
{
    public class SalarySlip
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual Employee? Employee { get; set; }
        
        public string GenerateReport()
        {
            var report = $@"
=== SALARY SLIP ===
Employee: {Employee?.FirstName} {Employee?.LastName}
Month/Year: {Month:D2}/{Year}

Base Salary:     ${BaseSalary:F2}
Bonus:           ${Bonus:F2}
Deductions:      ${Deductions:F2}
---
Net Salary:      ${NetSalary:F2}

Generated on: {CreatedAt:yyyy-MM-dd HH:mm:ss}
";
            return report;
        }
    }
}
