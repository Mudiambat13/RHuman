using HR.Domain.Entities;

namespace HR.Infrastructure.Services
{
    public interface ISalarySlipService
    {
        Task<List<SalarySlip>> GetAllSalarySlipsAsync();
        Task<SalarySlip?> GetSalarySlipByIdAsync(int id);
        Task<SalarySlip> CreateSalarySlipAsync(SalarySlip salarySlip);
        Task<List<SalarySlip>> GetSalarySlipsByEmployeeAsync(int employeeId);
        Task<SalarySlip?> GetSalarySlipByMonthYearAsync(int employeeId, int month, int year);
        Task<string> GenerateSalaryReportAsync(int salarySlipId);
    }

    public class SalarySlipService : ISalarySlipService
    {
        private readonly Data.ApplicationDbContext _context;

        public SalarySlipService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SalarySlip>> GetAllSalarySlipsAsync()
        {
            return await Task.FromResult(_context.SalarySlips.ToList());
        }

        public async Task<SalarySlip?> GetSalarySlipByIdAsync(int id)
        {
            return await Task.FromResult(_context.SalarySlips.FirstOrDefault(s => s.Id == id));
        }

        public async Task<SalarySlip> CreateSalarySlipAsync(SalarySlip salarySlip)
        {
            salarySlip.NetSalary = salarySlip.BaseSalary + salarySlip.Bonus - salarySlip.Deductions;
            salarySlip.CreatedAt = DateTime.UtcNow;
            _context.SalarySlips.Add(salarySlip);
            await _context.SaveChangesAsync();
            return salarySlip;
        }

        public async Task<List<SalarySlip>> GetSalarySlipsByEmployeeAsync(int employeeId)
        {
            return await Task.FromResult(_context.SalarySlips
                .Where(s => s.EmployeeId == employeeId)
                .ToList());
        }

        public async Task<SalarySlip?> GetSalarySlipByMonthYearAsync(int employeeId, int month, int year)
        {
            return await Task.FromResult(_context.SalarySlips
                .FirstOrDefault(s => s.EmployeeId == employeeId && s.Month == month && s.Year == year));
        }

        public async Task<string> GenerateSalaryReportAsync(int salarySlipId)
        {
            var slip = await GetSalarySlipByIdAsync(salarySlipId);
            if (slip == null)
                throw new Exception("Salary slip not found");

            return slip.GenerateReport();
        }
    }
}
