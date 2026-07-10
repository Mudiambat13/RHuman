using HR.Domain.Entities;
using HR.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.WebUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalarySlipsController : ControllerBase
    {
        private readonly ISalarySlipService _salarySlipService;

        public SalarySlipsController(ISalarySlipService salarySlipService)
        {
            _salarySlipService = salarySlipService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalarySlip>>> GetAllSalarySlips()
        {
            var slips = await _salarySlipService.GetAllSalarySlipsAsync();
            return Ok(slips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalarySlip>> GetSalarySlip(int id)
        {
            var slip = await _salarySlipService.GetSalarySlipByIdAsync(id);
            if (slip == null)
                return NotFound("Salary slip not found");
            
            return Ok(slip);
        }

        [HttpPost]
        public async Task<ActionResult<SalarySlip>> CreateSalarySlip(SalarySlip salarySlip)
        {
            var createdSlip = await _salarySlipService.CreateSalarySlipAsync(salarySlip);
            return CreatedAtAction(nameof(GetSalarySlip), new { id = createdSlip.Id }, createdSlip);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<SalarySlip>>> GetSalarySlipsByEmployee(int employeeId)
        {
            var slips = await _salarySlipService.GetSalarySlipsByEmployeeAsync(employeeId);
            return Ok(slips);
        }

        [HttpGet("employee/{employeeId}/month/{month}/year/{year}")]
        public async Task<ActionResult<SalarySlip>> GetSalarySlipByMonthYear(int employeeId, int month, int year)
        {
            var slip = await _salarySlipService.GetSalarySlipByMonthYearAsync(employeeId, month, year);
            if (slip == null)
                return NotFound("Salary slip not found for specified month and year");
            
            return Ok(slip);
        }

        [HttpGet("{id}/report")]
        public async Task<ActionResult<string>> GenerateReport(int id)
        {
            try
            {
                var report = await _salarySlipService.GenerateSalaryReportAsync(id);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
