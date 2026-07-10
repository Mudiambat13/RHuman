using HR.Domain.Entities;
using HR.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HR.WebUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contract>>> GetAllContracts()
        {
            var contracts = await _context.Contracts.ToListAsync();
            return Ok(contracts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contract>> GetContract(int id)
        {
            var contract = await _context.Contracts.FirstOrDefaultAsync(c => c.Id == id);
            if (contract == null)
                return NotFound("Contract not found");
            
            return Ok(contract);
        }

        [HttpPost]
        public async Task<ActionResult<Contract>> CreateContract(Contract contract)
        {
            contract.CreatedAt = DateTime.UtcNow;
            contract.UpdatedAt = DateTime.UtcNow;
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContract), new { id = contract.Id }, contract);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContract(int id, Contract contract)
        {
            var existingContract = await _context.Contracts.FirstOrDefaultAsync(c => c.Id == id);
            if (existingContract == null)
                return NotFound("Contract not found");

            existingContract.ContractType = contract.ContractType;
            existingContract.Terms = contract.Terms;
            existingContract.IsActive = contract.IsActive;
            existingContract.UpdatedAt = DateTime.UtcNow;
            _context.Contracts.Update(existingContract);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            var contract = await _context.Contracts.FirstOrDefaultAsync(c => c.Id == id);
            if (contract == null)
                return NotFound("Contract not found");

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<Contract>>> GetContractsByEmployee(int employeeId)
        {
            var contracts = await _context.Contracts
                .Where(c => c.EmployeeId == employeeId)
                .ToListAsync();
            return Ok(contracts);
        }
    }
}
