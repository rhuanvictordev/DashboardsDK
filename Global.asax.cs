using Autofac;
using Autofac.Integration.Mvc;
using DashboardsDK.Service;
using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace DashboardsDK
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            var builder = new ContainerBuilder();

            // Controllers
            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            // Database
            builder.RegisterType<Database>().AsSelf().InstancePerRequest();

            var container = builder.Build();

            DependencyResolver.SetResolver(
                new AutofacDependencyResolver(container)
            );

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
