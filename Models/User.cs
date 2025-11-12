using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }  // Primary key

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Admin or Employee

        public bool IsActive { get; set; } = true;

        // Navigation property to leave requests
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}
