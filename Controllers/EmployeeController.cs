using System;
using System.Linq;
using System.Web.Mvc;
using EmployeeLeaveManagementSystem.Models;
using Microsoft.AspNet.SignalR;
using EmployeeLeaveManagementSystem.Hubs; 

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        
        private int? GetCurrentUserId()
        {
            if (Session["UserId"] == null)
                return null;
            return (int)Session["UserId"];
        }

        // Dashboard with leave summary
        public ActionResult Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            ViewBag.PendingLeaves = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Pending");
            ViewBag.ApprovedLeaves = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Approved");
            ViewBag.RejectedLeaves = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Rejected");

            return View();
        }

        // View all leave requests
        public ActionResult LeaveRequests()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var leaves = db.LeaveRequests.Where(l => l.UserId == userId).ToList();
            return View(leaves);
        }

        // Apply leave - GET
        public ActionResult ApplyLeave()
        {
            if (GetCurrentUserId() == null)
                return RedirectToAction("Login", "Account");
            return View();
        }

        // Apply leave - POST
        [HttpPost]
        public ActionResult ApplyLeave(DateTime FromDate, DateTime ToDate, string Reason)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (FromDate > ToDate)
            {
                ViewBag.Error = "Invalid date range.";
                return View();
            }

            bool overlap = db.LeaveRequests.Any(l =>
                l.UserId == userId &&
                ((FromDate >= l.FromDate && FromDate <= l.ToDate) ||
                 (ToDate >= l.FromDate && ToDate <= l.ToDate)));

            if (overlap)
            {
                ViewBag.Error = "Overlapping leave dates.";
                return View();
            }

            var leave = new LeaveRequest
            {
                UserId = userId.Value,
                FromDate = FromDate,
                ToDate = ToDate,
                Reason = Reason,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            db.LeaveRequests.Add(leave);
            db.SaveChanges();

            // Trigger SignalR to update counts live
            var context = GlobalHost.ConnectionManager.GetHubContext<LeaveHub>();
            var pending = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Pending");
            var approved = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Approved");
            var rejected = db.LeaveRequests.Count(l => l.UserId == userId && l.Status == "Rejected");

            context.Clients.User(userId.ToString()).updateLeaveCounts(pending, approved, rejected);

            return RedirectToAction("LeaveRequests");
        }
    }
}
