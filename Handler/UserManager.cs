using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static CylsysCrmApi.Models.LoginModel;

namespace CylsysCrmApi.Handler
{
    public class UserManager
    {
        public static LoginDetailModel User
        {
            get
            {
                return JsonConvert.DeserializeObject<LoginDetailModel>(Convert.ToString(HttpContext.Current.Session["UserDetails"]));
            }
        }
    }
}