using CylsysCrmApi.DAL;
using CylsysCrmApi.IDAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CylsysCrmApi.Controllers
{
    [RoutePrefix("api/ExternalApp")]

    public class ExternalAppController : ApiController
    {
        private readonly IDALReports _external;


        public ExternalAppController(IDALReports dalReports)
        {
            _external = dalReports;
        }


        [HttpGet]
        [Route("validatetoken")]
        public IHttpActionResult ValidateToken(string token, string appname)
        {
            if (string.IsNullOrEmpty(token))
                return BadRequest("Token is required.");

            if (IsTokenValidInDatabase(token, appname))
            {
                return Ok(new
                {
                    message = "Token is valid",
                    code = 200
                });
            }
            else
            {
                return Content(HttpStatusCode.Forbidden, new
                {
                    message = "The token is invalid or expired Please contact your administrator",
                    code = 403
                });
            }
        }


        private bool IsTokenValidInDatabase(string token,string appname)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["DbCon"]))
                using (SqlCommand cmd = new SqlCommand("sp_get_valid_crm_token", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@CurrentDate", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@app_name", appname);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string status = reader["StatusMessage"]?.ToString();
                            return status == "Success";
                        }

                        return false; // No rows returned
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.write_log($"Token validation failed: {ex.Message}");
                return false;
            }
        }



        [Route("getLeads")]
        //[CustomAuthorize]
        public IHttpActionResult GetLeads(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string emailIdSearch, string leadIdSearch, string BdmSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter, string lead_verticle, string country, string state, string city,string appname=null)
        {
            try
            {

                /*    // Dictionary to hold parameter names and values for validation
                    var parameters = new Dictionary<string, object>
            {
                { "token", token },
                { "start", start },
                { "length", length },
                { "searchText", searchText },
                { "sortColumn", sortColumn },
                { "sortDirection", sortDirection },
                { "companyId", companyId },
                { "fromDate", fromDate },
                { "toDate", toDate },
                { "emailIdSearch", emailIdSearch },
                { "leadIdSearch", leadIdSearch },
                { "BdmSearch", BdmSearch },
                { "leadStageFilter", leadStageFilter },
                { "leadActionFilter", leadActionFilter },
                { "leadMailActionFilter", leadMailActionFilter },
                { "lead_verticle", lead_verticle }
            };

                    var missingOrInvalidParams = parameters
         .Where(p => p.Value == null ||
                     (p.Value is string str && string.IsNullOrEmpty(str)) ||
                     (p.Value is int? && !((int?)p.Value).HasValue) ||
                     (p.Value is DateTime? && !((DateTime?)p.Value).HasValue))
         .Select(p => p.Key)
         .ToList();

                    if (missingOrInvalidParams.Any())
                    {
                        return Content(HttpStatusCode.BadRequest, new
                        {
                            code = (int)HttpStatusCode.BadRequest,
                            message = $"Required parameters are missing or invalid: {string.Join(", ", missingOrInvalidParams)}"
                        });
                    }*/

                if (string.IsNullOrEmpty(token) || !IsTokenValidInDatabase(token,  appname))
                {
                    /*return Content(HttpStatusCode.Unauthorized, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Unauthorized
                    });*/

                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }


                var leads = _external.GetLeadsFromDb(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, emailIdSearch, leadIdSearch, BdmSearch, leadStageFilter, leadActionFilter, leadMailActionFilter, lead_verticle, country, state, city);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }




    }
}
