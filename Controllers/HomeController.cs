using System;
using System.Linq;
using System.Web.Mvc;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

  
        public ActionResult Index()
        {
            
            if (Session["UserId"] != null)
            {
                int id = (int)Session["UserId"];
                ViewBag.PendingLeaves = db.LeaveRequests.Count(l => l.UserId == id && l.Status == "Pending");
                ViewBag.ApprovedLeaves = db.LeaveRequests.Count(l => l.UserId == id && l.Status == "Approved");
                ViewBag.RejectedLeaves = db.LeaveRequests.Count(l => l.UserId == id && l.Status == "Rejected");
            }
            else
            {
                ViewBag.PendingLeaves = 0;
                ViewBag.ApprovedLeaves = 0;
                ViewBag.RejectedLeaves = 0;
            }

            return View();
        }


        public ActionResult About()
        {
            ViewBag.Message = "Employee Leave Management System (ELMS) helps you track and manage leave requests efficiently.";
            return View();
        }

    
        public ActionResult Contact()
        {
            ViewBag.Message = "For support, contact us at support@elms.com or call +91-1234567890.";
            return View();
        }
    }
}
