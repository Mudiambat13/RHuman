using HR.Domain.Entities;
using HR.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace HR.WebUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestsController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetAllLeaveRequests()
        {
            var requests = await _leaveRequestService.GetAllLeaveRequestsAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveRequest>> GetLeaveRequest(int id)
        {
            var request = await _leaveRequestService.GetLeaveRequestByIdAsync(id);
            if (request == null)
                return NotFound("Leave request not found");
            
            return Ok(request);
        }

        [HttpPost]
        public async Task<ActionResult<LeaveRequest>> CreateLeaveRequest(LeaveRequest leaveRequest)
        {
            var createdRequest = await _leaveRequestService.CreateLeaveRequestAsync(leaveRequest);
            return CreatedAtAction(nameof(GetLeaveRequest), new { id = createdRequest.Id }, createdRequest);
        }

        [HttpPost("{id}/approve")]
        public async Task<ActionResult<LeaveRequest>> ApproveLeaveRequest(int id, [FromBody] int approvedByEmployeeId)
        {
            try
            {
                var request = await _leaveRequestService.ApproveLeaveRequestAsync(id, approvedByEmployeeId);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/reject")]
        public async Task<ActionResult<LeaveRequest>> RejectLeaveRequest(int id, [FromBody] string rejectionReason)
        {
            try
            {
                var request = await _leaveRequestService.RejectLeaveRequestAsync(id, rejectionReason);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetLeaveRequestsByEmployee(int employeeId)
        {
            var requests = await _leaveRequestService.GetLeaveRequestsByEmployeeAsync(employeeId);
            return Ok(requests);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetPendingLeaveRequests()
        {
            var requests = await _leaveRequestService.GetPendingLeaveRequestsAsync();
            return Ok(requests);
        }
    }
}
