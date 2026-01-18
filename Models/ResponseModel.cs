using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CylsysCrmApi.Models
{
    public class ResponseModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public int ID { get; set; }
        public int Code { get; set; }

    }

    public class LoginDetails
    {
        public int id { get; set; }
        public string employee_code { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public string token { get; set; }
        public string device_id { get; set; }
        public bool is_active { get; set; }

    }
    public class HeadersKeyDetails
    {

        public string jwtToken { get; set; }
        public string empCode { get; set; }
        public string deviceId { get; set; }

    }
}