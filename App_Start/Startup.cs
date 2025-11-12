using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(EmployeeLeaveManagementSystem.App_Start.Startup))]

namespace EmployeeLeaveManagementSystem.App_Start
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
           
            app.MapSignalR();
        }
    }
}
