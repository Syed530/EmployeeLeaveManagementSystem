using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Add seed data to ensure default users exist
            SeedDefaultUsers();
        }

        private void SeedDefaultUsers()
        {
            try
            {
                using (var db = new ApplicationDbContext())
                {
                    
                    if (!db.Users.Any())
                    {
                        db.Users.Add(new User
                        {
                            Name = "Admin",
                            Email = "admin@example.com",
                            Password = "admin123",
                            Role = "Admin",
                            IsActive = true
                        });

                        db.Users.Add(new User
                        {
                            Name = "Employee",
                            Email = "employee@example.com",
                            Password = "emp123",
                            Role = "Employee",
                            IsActive = true
                        });

                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                System.Diagnostics.Debug.WriteLine("Error seeding users: " + ex.Message);
            }
        }
    }
}
