using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(PaginaDeCompra.Startup))]
namespace PaginaDeCompra
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
