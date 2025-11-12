using System.Data.Entity;

namespace EmployeeLeaveManagementSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection") { }

        public DbSet<User> Users { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }

#if DEBUG
        public void ForceModelDiscovery()
        {
            // Force EF to touch the DbSets so migrations can detect them
            var _ = new[]
            {
                typeof(User),
                typeof(LeaveRequest)
            };
        }
#endif
    }
}
