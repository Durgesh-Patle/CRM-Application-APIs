using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CylsysCrmApi.Models
{
    public class LoginModel
    {
        public class LoginViewModel
        {
            public string EmailID { get; set; }
            public string Password { get; set; }
            public string ReturnUrl { get; set; }
        }
        public class LoginDetailModel
        {

            public string Token { get; set; }
            public int UserID { get; set; }
            public string UserName { get; set; }
            public string EmailID { get; set; }
            public string MobileNo { get; set; }
            public string PhotoURL { get; set; }
            public int CompanyID { get; set; }
            public string CompanyName { get; set; }
            public int RoleID { get; set; }
            public string RoleRights { get; set; }
            public DateTime LoginTime { get; set; }
            public string ProfileURL { get; set; }

            public List<RoleRightDetailModel> RoleRightDetails { get; set; }
        }

        public class RoleRightDetailModel
        {

            public int PageID { get; set; }
            public bool FullAccess { get; set; }
            public bool AssignedRecords { get; set; }


        }

    }
}