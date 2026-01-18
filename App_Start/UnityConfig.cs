using Crm_Api_.DataAcessLayer.DAL;
using Crm_Api_.DataAcessLayer.IDAL;
using CylsysCrmApi.DAL;
using CylsysCrmApi.IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace CylsysCrmApi.App_Start
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            // register all your components with the container here
            // it is NOT necessary to register your controllers

            // e.g. container.RegisterType<ITestService, TestService>();
            container.RegisterType<IDALLogin, DALLogin>();
            container.RegisterType<IDALContact, DALContact>();
            container.RegisterType<IDALReports, DALReports>(new HierarchicalLifetimeManager());


            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}