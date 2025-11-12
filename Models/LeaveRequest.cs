using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagementSystem.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        [ForeignKey("User")] public int UserId { get; set; }

        public User User { get; set; }

        [Required, DataType(DataType.Date)] public DateTime FromDate { get; set; }

        [Required, DataType(DataType.Date)] public DateTime ToDate { get; set; }

        [Required] public string Reason { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}
