using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ClearanceManagementSystem.Startup))]
namespace ClearanceManagementSystem
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
