using Crm_Api_.DataAcessLayer.DAL;
using Crm_Api_.DataAcessLayer.IDAL;
using CylsysCrmApi.DAL;
using CylsysCrmApi.Handler;
using CylsysCrmApi.IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace CylsysCrmApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            // Web API configuration and services
            // Session state handler MUST be added early in the pipeline
           // config.MessageHandlers.Add(new SessionStateHandler());


            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            var container = new UnityContainer();
            container.RegisterType<IDALLogin, DALLogin>();
            container.RegisterType<IDALContact, DALContact>();
            container.RegisterType<IDALReports, DALReports>(new HierarchicalLifetimeManager());
            config.DependencyResolver = new UnityDependencyResolver(container);

        }
    }
}
