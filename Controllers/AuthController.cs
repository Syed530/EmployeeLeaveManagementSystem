using System.Linq;
using System.Web;
using System.Web.Mvc;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Login() => View();

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password && u.IsActive);

            if (user != null)
            {
                Session["UserId"] = user.Id;
                Session["UserRole"] = user.Role;
                Session["UserName"] = user.Name;

                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");
                else
                    return RedirectToAction("Dashboard", "Employee");
            }

            ViewBag.Error = "Invalid credentials.";
            return View();
        }
        public string TestConnection()
        {
            using (var db = new EmployeeLeaveManagementSystem.Models.ApplicationDbContext())
            {
                return "EF is connecting to → " + db.Database.Connection.ConnectionString;
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
        public string GenerateSql()
        {
            using (var ctx = new EmployeeLeaveManagementSystem.Models.ApplicationDbContext())
            {
                var sql = ((System.Data.Entity.Infrastructure.IObjectContextAdapter)ctx)
                          .ObjectContext.CreateDatabaseScript();
                System.IO.File.WriteAllText(@"C:\Temp\EF6_CreateTables.sql", sql);
                return "Script generated at C:\\Temp\\EF6_CreateTables.sql";
            }
        }

    }
}
