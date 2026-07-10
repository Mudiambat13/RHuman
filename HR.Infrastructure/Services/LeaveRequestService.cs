using HR.Domain.Entities;

namespace HR.Infrastructure.Services
{
    public interface ILeaveRequestService
    {
        Task<List<LeaveRequest>> GetAllLeaveRequestsAsync();
        Task<LeaveRequest?> GetLeaveRequestByIdAsync(int id);
        Task<LeaveRequest> CreateLeaveRequestAsync(LeaveRequest leaveRequest);
        Task<LeaveRequest> ApproveLeaveRequestAsync(int id, int approvedByEmployeeId);
        Task<LeaveRequest> RejectLeaveRequestAsync(int id, string rejectionReason);
        Task<List<LeaveRequest>> GetLeaveRequestsByEmployeeAsync(int employeeId);
        Task<List<LeaveRequest>> GetPendingLeaveRequestsAsync();
    }

    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly Data.ApplicationDbContext _context;

        public LeaveRequestService(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<LeaveRequest>> GetAllLeaveRequestsAsync()
        {
            return await Task.FromResult(_context.LeaveRequests.ToList());
        }

        public async Task<LeaveRequest?> GetLeaveRequestByIdAsync(int id)
        {
            return await Task.FromResult(_context.LeaveRequests.FirstOrDefault(l => l.Id == id));
        }

        public async Task<LeaveRequest> CreateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            leaveRequest.Status = LeaveStatus.Pending;
            leaveRequest.CreatedAt = DateTime.UtcNow;
            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();
            return leaveRequest;
        }

        public async Task<LeaveRequest> ApproveLeaveRequestAsync(int id, int approvedByEmployeeId)
        {
            var request = await GetLeaveRequestByIdAsync(id);
            if (request == null)
                throw new Exception("Leave request not found");

            request.Status = LeaveStatus.Approved;
            request.ApprovedByEmployeeId = approvedByEmployeeId;
            request.ApprovedDate = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;
            _context.LeaveRequests.Update(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<LeaveRequest> RejectLeaveRequestAsync(int id, string rejectionReason)
        {
            var request = await GetLeaveRequestByIdAsync(id);
            if (request == null)
                throw new Exception("Leave request not found");

            request.Status = LeaveStatus.Rejected;
            request.RejectionReason = rejectionReason;
            request.UpdatedAt = DateTime.UtcNow;
            _context.LeaveRequests.Update(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsByEmployeeAsync(int employeeId)
        {
            return await Task.FromResult(_context.LeaveRequests
                .Where(l => l.EmployeeId == employeeId)
                .ToList());
        }

        public async Task<List<LeaveRequest>> GetPendingLeaveRequestsAsync()
        {
            return await Task.FromResult(_context.LeaveRequests
                .Where(l => l.Status == LeaveStatus.Pending)
                .ToList());
        }
    }
}
