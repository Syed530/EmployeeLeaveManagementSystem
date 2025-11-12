using System.Linq;
using System.Web.Mvc;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        
        public ActionResult Dashboard()
        {
            ViewBag.TotalEmployees = db.Users.Count(u => u.Role == "Employee");
            ViewBag.PendingLeaves = db.LeaveRequests.Count(l => l.Status == "Pending");
            ViewBag.ApprovedLeaves = db.LeaveRequests.Count(l => l.Status == "Approved");
            ViewBag.RejectedLeaves = db.LeaveRequests.Count(l => l.Status == "Rejected");
            return View();
        }

      
        public ActionResult Employees()
        {
            var employees = db.Users.Where(u => u.Role == "Employee").ToList();
            return View(employees);
        }

   
        public ActionResult LeaveRequests()
        {
            var leaves = db.LeaveRequests.Include("User").ToList();
            return View(leaves);
        }

      
        public ActionResult Approve(int id)
        {
            var leave = db.LeaveRequests.Find(id);
            if (leave != null)
            {
                leave.Status = "Approved";
                db.SaveChanges();
                TempData["Success"] = "Leave approved successfully!";
            }
            return RedirectToAction("LeaveRequests");
        }

        public ActionResult Reject(int id)
        {
            var leave = db.LeaveRequests.Find(id);
            if (leave != null)
            {
                leave.Status = "Rejected";
                db.SaveChanges();
                TempData["Success"] = "Leave rejected successfully!";
            }
            return RedirectToAction("LeaveRequests");
        }

       
        public ActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string Password)
        {
            var user = db.Users.SingleOrDefault(u => u.Email == Email && u.Password == Password);

            if (user != null)
            {
                if (!user.IsActive)
                {
                    ModelState.AddModelError("", "Your account is deactivated. Please contact admin.");
                    return View();
                }

                // Set session
                Session["UserId"] = user.Id;
                Session["UserName"] = user.Name;
                Session["UserRole"] = user.Role;

                // Redirect based on role
                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");
                else
                    return RedirectToAction("Dashboard", "Employee");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View();
        }

        public ActionResult EditEmployee(int id)
        {
            var employee = db.Users.Find(id);
            if (employee == null) return HttpNotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditEmployee(User model)
        {
            if (ModelState.IsValid)
            {
                var employee = db.Users.Find(model.Id);
                if (employee == null) return HttpNotFound();

                employee.Name = model.Name;
                employee.Email = model.Email;
                employee.IsActive = model.IsActive;

                db.SaveChanges();
                TempData["Success"] = "Employee updated successfully!";
                return RedirectToAction("Employees");
            }
            return View(model);
        }


        public ActionResult DeactivateEmployee(int id)
        {
            var employee = db.Users.Find(id);
            if (employee != null && employee.Role == "Employee")
            {
                employee.IsActive = false;
                db.SaveChanges();
                TempData["Success"] = "Employee deactivated successfully!";
            }
            return RedirectToAction("Employees");
        }
        public ActionResult ToggleActiveEmployee(int id)
        {
            var employee = db.Users.Find(id);
            if (employee != null && employee.Role == "Employee")
            {
                employee.IsActive = !employee.IsActive; // toggles true <-> false
                db.SaveChanges();
                TempData["Success"] = employee.IsActive
                    ? "Employee activated successfully!"
                    : "Employee deactivated successfully!";
            }
            else
            {
                TempData["Error"] = "Employee not found or invalid!";
            }

            return RedirectToAction("Employees");
        }

    }
}
