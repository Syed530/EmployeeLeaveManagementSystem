using Microsoft.AspNet.SignalR;
using System.Linq;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Hubs
{
    public class LeaveHub : Hub
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Method to send live counts
        public void UpdateLeaveCounts()
        {
            var pending = db.LeaveRequests.Count(l => l.Status == "Pending");
            var approved = db.LeaveRequests.Count(l => l.Status == "Approved");
            var rejected = db.LeaveRequests.Count(l => l.Status == "Rejected");

            Clients.All.updateCounts(pending, approved, rejected);
        }
    }
}
