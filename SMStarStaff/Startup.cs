using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SMStarStaff.Startup))]
namespace SMStarStaff
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
