using CylsysCrmApi.DAL;
using CylsysCrmApi.Handler;
using CylsysCrmApi.IDAL;
using CylsysCrmApi.Models;
using System.Web.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using static CylsysCrmApi.DAL.TokenUtility;
using static CylsysCrmApi.Models.ReportsModel;
//using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using Microsoft.IdentityModel.Logging;
using Microsoft.Ajax.Utilities;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Web.Helpers;
//using Microsoft.AspNetCore.Mvc;


namespace CylsysCrmApi.Controllers
{

    [RoutePrefix("api/reports")]
    public class ReportsController : ApiController
    {
        // IDALReports _dalReports = new DALReports();
        private readonly IDALReports _dalReports;


        public ReportsController(IDALReports dalReports)
        {
            _dalReports = dalReports;
        }

        /*   private bool ValidateToken(string token)
           {
               var mySecret = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["config:JwtKey"]);
               var mySecurityKey = new SymmetricSecurityKey(mySecret);
               var tokenHandler = new JwtSecurityTokenHandler();
               try
               {
                   tokenHandler.ValidateToken(token, new TokenValidationParameters
                   {
                       ValidateIssuerSigningKey = true,
                       IssuerSigningKey = mySecurityKey,
                       ValidateIssuer = false,
                       ValidateAudience = false,
                       ClockSkew = TimeSpan.Zero
                   }, out SecurityToken validatedToken);

             //      return true;

                   if (validatedToken != null)
                   {
                       // Extract email from validated token (if needed)
                       var jwtToken = (JwtSecurityToken)validatedToken;
                       var email = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                       // Validate token against database
                       if (!string.IsNullOrEmpty(email) && IsTokenValidInDatabase(token, email))
                       {
                           return true; // Token is valid
                       }
                   }

                   return false; // Token validation failed
               }
               catch
               {
                   return false;
               }
           }*/

        private bool IsTokenValidexternalapp(string token, string appname)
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



        //private bool ValidateToken(string token)
        //{
        //    var mySecret = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["config:JwtKey"]);
        //    var mySecurityKey = new SymmetricSecurityKey(mySecret);
        //    var tokenHandler = new JwtSecurityTokenHandler();

        //    try
        //    {
        //        // Set up token validation parameters
        //        var validationParameters = new TokenValidationParameters
        //        {
        //            ValidateIssuerSigningKey = true,
        //            IssuerSigningKey = mySecurityKey,
        //            ValidateIssuer = false,
        //            ValidateAudience = false,
        //            ClockSkew = TimeSpan.Zero
        //        };

        //        // Validate the token and retrieve claims
        //        ClaimsPrincipal principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

        //        // Extract email from claims
        //        var emailClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        //        if (string.IsNullOrEmpty(emailClaim))
        //        {
        //            // Email claim not found, token is invalid
        //            return false;
        //        }

        //        // Check token validity in database for the extracted email
        //        bool isValidInDb = IsTokenValidInDatabase(token, emailClaim);

        //        return isValidInDb;
        //    }
        //    catch (Exception ex)
        //    {
        //        var errorResponse = new ErrorResponse
        //        {
        //            Code = 500, // Internal Server Error
        //            Message = "An error occurred while processing your request."
        //        };
        //        // Log the exception
        //        Helper.write_log(ex.Message.ToString());
        //        return false;
        //    }
        //}

        private bool ValidateToken(string token)
        {
            IdentityModelEventSource.ShowPII = true; // Shows full exception details for debugging

            if (string.IsNullOrWhiteSpace(token) || !token.Contains("."))
            {
                Helper.write_log("Invalid or malformed token: " + token);
                return false;
            }

            var jwtKey = ConfigurationManager.AppSettings["config:JwtKey"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                Helper.write_log("JWT key not configured.");
                return false;
            }

            var mySecret = Encoding.UTF8.GetBytes(jwtKey);
            var mySecurityKey = new SymmetricSecurityKey(mySecret);
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = mySecurityKey,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.FromMinutes(5) // temporary for testing
                };

                ClaimsPrincipal principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                var emailClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(emailClaim))
                {
                    Helper.write_log("Email claim missing in token.");
                    return false;
                }

                return IsTokenValidInDatabase(token, emailClaim);
            }
            catch (Exception ex)
            {
                Helper.write_log("Token validation error: " + ex.ToString());
                return false;
            }
        }


        /* private bool ValidateToken(string token)
         {
             var mySecret = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["config:JwtKey"]);
             var mySecurityKey = new SymmetricSecurityKey(mySecret);
             var tokenHandler = new JwtSecurityTokenHandler();

             try
             {
                 // Set up token validation parameters
                 var validationParameters = new TokenValidationParameters
                 {
                     ValidateIssuerSigningKey = true,
                     IssuerSigningKey = mySecurityKey,
                     ValidateIssuer = false, // Set to true if you validate the issuer
                     ValidateAudience = false, // Set to true if you validate the audience
                     ClockSkew = TimeSpan.FromMinutes(5) // Allow a small clock skew
                 };

                 // Validate the token and retrieve claims
                 ClaimsPrincipal principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

                 // Extract email from claims
                 var emailClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

                 if (string.IsNullOrEmpty(emailClaim))
                 {
                     // Email claim not found, token is invalid
                     return false;
                 }

                 // Check token validity in database for the extracted email
                 bool isValidInDb = IsTokenValidInDatabase(token, emailClaim);

                 return isValidInDb;
             }
             catch (SecurityTokenExpiredException)
             {
                 // Handle token expiration explicitly if needed
                 var errorResponse = new ErrorResponse
                 {
                     Code = 401, // Unauthorized
                     Message = "Token has expired."
                 };
                 // Log the exception
                 Helper.write_log("Token has expired.");
                 return false;
             }
             catch (SecurityTokenInvalidSignatureException)
             {
                 // Handle invalid token signature explicitly if needed
                 var errorResponse = new ErrorResponse
                 {
                     Code = 401, // Unauthorized
                     Message = "Token signature is invalid."
                 };
                 // Log the exception
                 Helper.write_log("Token signature is invalid.");
                 return false;
             }
             catch (Exception ex)
             {
                 var errorResponse = new ErrorResponse
                 {
                     Code = 500, // Internal Server Error
                     Message = "An error occurred while processing your request."
                 };
                 // Log the exception
                 Helper.write_log(ex.Message.ToString());
                 return false;
             }
         }*/

        private bool IsTokenValidInDatabase(string token, string email)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["DbCon"]))
                {
                    SqlCommand cmd = new SqlCommand("sp_validate_token", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@p_token", token);
                    cmd.Parameters.AddWithValue("@p_email", email);

                    con.Open();
                    var result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        // Handle case where result is null or DBNull.Value
                        return false;
                    }

                    int isValidToken = Convert.ToInt32(result);

                    return isValidToken > 0; // Return true if token is valid (exists and not expired) for the specified email
                }
            }
            catch (Exception ex)
            {
                // Log the exception if token validation fails
                Helper.write_log($"Token validation failed: {ex.Message}");
                return false; // Token validation failed
            }
        }

        [HttpGet]
        [Route("getAction")]
        public IHttpActionResult getAction(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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


                var action = _dalReports.getAction();
                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getReportsName")]
        public IHttpActionResult GetReportsName(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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


                var leads = _dalReports.GetReportsName();
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getPage")]
        public IHttpActionResult getPage(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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


                var leads = _dalReports.getPage();
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetDropDownList")]
        public IHttpActionResult GetDropDownList(string token, string CategoryID, string appname = null)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || (!ValidateToken(token) && !IsTokenValidexternalapp(token, appname)))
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


                var leads = _dalReports.GetDropDownList(CategoryID);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("GetUserList")]
        public IHttpActionResult GetUserList(string token, string appname = null)
        {
            try
            {

                // if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                if (string.IsNullOrEmpty(token) || (!ValidateToken(token) && !IsTokenValidexternalapp(token, appname)))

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


                var action = _dalReports.GetUserList(token, appname);

                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getClient")]
        public IHttpActionResult getClient(string token, string appname = null)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || (!ValidateToken(token) && !IsTokenValidexternalapp(token, appname)))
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


                var action = _dalReports.getClient();
                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getCompanySector")]
        public IHttpActionResult getCompanySector(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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


                var action = _dalReports.getCompanySector();
                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getDealType")]
        public IHttpActionResult getDealType(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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


                var action = _dalReports.getDealType();
                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getStatusList")]
        public IHttpActionResult getStatusList(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }
                var status = _dalReports.getStatusList();
                return Ok(status);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getDesignationList")]
        public IHttpActionResult getDesignationList(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }
                var designation = _dalReports.getDesignationList();
                return Ok(designation);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getEmploymentTypeList")]
        public IHttpActionResult getEmploymentTypeList(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }
                var emptype = _dalReports.getEmploymentTypeList();
                return Ok(emptype);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getGetIndustryTypeList")]
        public IHttpActionResult getGetIndustryTypeList(string token)
        {
            try
            {

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }
                var industry = _dalReports.getGetIndustryTypeList();
                return Ok(industry);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetLeads")]
        //[CustomAuthorize]
        public IHttpActionResult GetLeads(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string emailIdSearch, string leadIdSearch, string BdmSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter, string lead_verticle, string country, string state, string city, string appname = null)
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

                /* if (string.IsNullOrEmpty(token) || !ValidateToken(token)|| !IsTokenValidexternalapp(token, appname))
                 {*/
                if (string.IsNullOrEmpty(token) || (!ValidateToken(token) && !IsTokenValidexternalapp(token, appname)))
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


                var leads = _dalReports.GetLeadsFromDb(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, emailIdSearch, leadIdSearch, BdmSearch, leadStageFilter, leadActionFilter, leadMailActionFilter, lead_verticle, country, state, city);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getEmailLogs")]
        public IHttpActionResult GetEmailLogList(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string leadNameSearch, string leadEmailSearch)
        /*public IHttpActionResult GetEmailLogList([FromUri] string token,[FromUri] int? start,[FromUri] int? length,[FromUri] string searchText,[FromUri] string sortColumn,[FromUri] string sortDirection,[FromUri] int companyId,[FromUri] DateTime? fromDate,[FromUri] DateTime? toDate,[FromUri] string leadNameSearch,[FromUri] string leadEmailSearch)*/
        {
            try
            {

                /* if (string.IsNullOrEmpty(token) || !start.HasValue || !length.HasValue)
                 {
                     return Content(HttpStatusCode.BadRequest, new
                     {
                         message = "One or more required parameters are missing.",
                         code = (int)HttpStatusCode.BadRequest
                     });
                 }*/




                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetEmailLogList(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, leadNameSearch, leadEmailSearch);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getEmailAnalytics")]
        public IHttpActionResult GetEmailAnalytics(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userActionSearch, string emailIdSearch, string leadIdSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /* if (string.IsNullOrEmpty(token))
                 {
                     var errorResponse = new ErrorResponse
                     {
                         Code = 400, // Bad Request
                         Message = "Authentication failed. Token is missing."
                     };
                     return Content(HttpStatusCode.BadRequest, errorResponse);
                 }

                 if (!TokenUtility.ValidateToken("GetEmailAnalytics", token))
                 {
                     var errorResponse = new ErrorResponse
                     {
                         Code = 401, // Unauthorized
                         Message = "Authentication failed. Invalid token."
                     };
                     return Content(HttpStatusCode.Unauthorized, errorResponse);
                 }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetEmailAnalytics(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, userActionSearch, emailIdSearch, leadIdSearch);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getLoginLogs")]
        public IHttpActionResult GetLoginLogs(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userNameSearch, string userEmailSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLoginLogs", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetLoginLogs(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, userNameSearch, userEmailSearch);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getPageAccessLogs")]
        public IHttpActionResult GetPageAccessLogs(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string emailIdSearch, string page_Id)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetPageAccessLogs", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetPageAccessLogs(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, emailIdSearch, page_Id);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getDeals")]
        public IHttpActionResult GetDeals(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection,
           int companyId, DateTime? fromDate, DateTime? toDate,
           string dealIdSearch, string dealNameSearch, string clientNameSearch, string BdmSearch, string dealActionFilter)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetDeals", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetDeals(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate,
                                                    dealIdSearch, dealNameSearch, clientNameSearch, BdmSearch, dealActionFilter);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getPartners")]
        public IHttpActionResult GetPartners(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
            int? leadIdSearch, string leadNameSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter, string BdmSearch, string country, string state, string city)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /* if (string.IsNullOrEmpty(token))
                 {
                     var errorResponse = new ErrorResponse
                     {
                         Code = 400, // Bad Request
                         Message = "Authentication failed. Token is missing."
                     };
                     return Content(HttpStatusCode.BadRequest, errorResponse);
                 }

                 if (!TokenUtility.ValidateToken("GetPartners", token))
                 {
                     var errorResponse = new ErrorResponse
                     {
                         Code = 401, // Unauthorized
                         Message = "Authentication failed. Invalid token."
                     };
                     return Content(HttpStatusCode.Unauthorized, errorResponse);
                 }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetPartners(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate,
                                                    leadIdSearch, leadNameSearch, leadStageFilter, leadActionFilter, leadMailActionFilter, BdmSearch, country, state, city);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getKeyAccount")]
        public IHttpActionResult GetKeyAccount(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetKeyAccount", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var leads = _dalReports.GetKeyAccount(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch);
                return Ok(leads);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getLostDeals")]
        public IHttpActionResult GetLostDeals(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLostDeals", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var lostDeals = _dalReports.GetLostDeals(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch);
                return Ok(lostDeals);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getTodayLeads")]
        public IHttpActionResult GetTodayLeads(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetTodayLeads", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var TodayLeads = _dalReports.GetTodayLeads(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch);
                return Ok(TodayLeads);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getLeadsBySource")]
        public IHttpActionResult GetLeadsBySource(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string leadSource)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLeadsBySource", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var LeadsBySource = _dalReports.GetLeadsBySource(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch, leadSource);
                return Ok(LeadsBySource);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getLeadsByIndustry")]
        public IHttpActionResult GetLeadsByIndustry(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string companySector)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLeadsByIndustry", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var LeadsByIndustry = _dalReports.GetLeadsByIndustry(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch, companySector);
                return Ok(LeadsByIndustry);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getLeadsByOwnerShip")]
        public IHttpActionResult GetLeadsByOwnerShip(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLeadsByOwnerShip", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    /* return Content(HttpStatusCode.Unauthorized, new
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

                var LeadsByOwnership = _dalReports.GetLeadsByOwnerShip(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch);
                return Ok(LeadsByOwnership);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getDealsByType")]
        public IHttpActionResult GetDealsByType(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string business)
        {
            try
            {

                //       var token = Request.Headers.Authorization?.Parameter;

                /*if (string.IsNullOrEmpty(token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 400, // Bad Request
                        Message = "Authentication failed. Token is missing."
                    };
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }

                if (!TokenUtility.ValidateToken("GetLeadsByOwnerShip", token))
                {
                    var errorResponse = new ErrorResponse
                    {
                        Code = 401, // Unauthorized
                        Message = "Authentication failed. Invalid token."
                    };
                    return Content(HttpStatusCode.Unauthorized, errorResponse);
                }*/

                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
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

                var LeadsByOwnership = _dalReports.GetDealsByType(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate, BdmSearch, business);
                return Ok(LeadsByOwnership);
            }
            catch (Exception ex)
            {
                // Log the exception

                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getContactReports")]
        public IHttpActionResult GetContactReports(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection,
         int companyId, DateTime? fromDate, DateTime? toDate,
         string email, string number, string status, string designation, string employmentType, string industryType, string BdmSearch, string country, string state, string city)
        {

            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {

                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }

                var contacts = _dalReports.GetContactReports(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate,
                                                    email, number, status, designation, employmentType, industryType, BdmSearch, country, state, city);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getAgentLeadStagewiseReports")]
        public IHttpActionResult GetAgentLeadStagewiseReports(string token, int companyId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {

                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }

                var AgentLeadStagewise = _dalReports.GetAgentLeadStagewiseReports(companyId, fromDate, toDate);
                return Ok(AgentLeadStagewise);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getAgentLeadStagewiseReportsApp")]
        public IHttpActionResult GetAgentLeadStagewiseReportsApp(string token,int companyId,DateTime? fromDate,DateTime? toDate,int? start = 0,int? length = 10,string searchText = null,string sortDirection = "ASC")
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });
                }

                var AgentLeadStagewise = _dalReports.GetAgentLeadStagewiseReportsApp(
                    companyId,
                    fromDate,
                    toDate,
                    start,
                    length,
                    searchText,
                    sortDirection
                );

                return Ok(AgentLeadStagewise);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getAgentDealStagewiseReports")]
        public IHttpActionResult GetAgentDealStagewiseReports(string token, int companyId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    // comment by anisha
                    //return StatusCode(403, new
                    //{
                    //    message = "Authentication failed. Invalid or missing token.",
                    //    code = 403
                    //});

                    return ResponseMessage(
                       Request.CreateResponse(HttpStatusCode.Forbidden, new
                       {
                           message = "Authentication failed. Invalid or missing token.",
                           code = 403
                       }));
                }

                var AgentDealStagewise = _dalReports.GetAgentDealStagewiseReports(companyId, fromDate, toDate);
                return Ok(AgentDealStagewise);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message);
                //return StatusCode(500, new
                //{
                //    message = "An internal server error occurred.",
                //    error = ex.Message
                //});


                return ResponseMessage(
                Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    message = "An internal server error occurred.",
                    error = ex.Message
                }));
            }
        }

        [HttpGet]
        [Route("getAgentDealStagewiseReportsApp")]
        public IHttpActionResult GetAgentDealStagewiseReportsApp(string token,int companyId,DateTime? fromDate,DateTime? toDate,int startIndex = 0,int pageSize = 10, string searchText = null, string sortColumn = "CreatedBy",string sortDirection = "ASC")
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return ResponseMessage(
                        Request.CreateResponse(HttpStatusCode.Forbidden, new
                        {
                            message = "Authentication failed. Invalid or missing token.",
                            code = 403
                        }));
                }

                var AgentDealStagewise = _dalReports.GetAgentDealStagewiseReportsApp(
                    companyId,
                    fromDate,
                    toDate,
                    startIndex,
                    pageSize,
                    searchText,
                    sortColumn,
                    sortDirection
                );

                return Ok(AgentDealStagewise);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message);

                return ResponseMessage(
                    Request.CreateResponse(HttpStatusCode.InternalServerError, new
                    {
                        message = "An internal server error occurred.",
                        error = ex.Message
                    }));
            }
        }


        [HttpGet]
        [Route("getAgentChannelwiseReports")]
        public IHttpActionResult GetAgentChannelwiseReports(string token, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {

                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });

                }

                var AgentChannelwise = _dalReports.GetAgentChannelwiseReports(companyId, fromDate, toDate, BdmSearch);
                return Ok(AgentChannelwise);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("getAgentChannelwiseReportsApp")]
        public IHttpActionResult GetAgentChannelwiseReportsApp(string token,int companyId,DateTime? fromDate,DateTime? toDate,string BdmSearch,int startIndex = 0,int pageSize = 10,string searchText = null,string sortColumn = "Name", string sortDirection = "ASC")
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });
                }

                var AgentChannelwise = _dalReports.GetAgentChannelwiseReportsApp(
                    companyId,
                    fromDate,
                    toDate,
                    BdmSearch,
                    startIndex,
                    pageSize,
                    searchText,
                    sortColumn,
                    sortDirection
                );

                return Ok(AgentChannelwise);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetBdmName")]
        public IHttpActionResult GetBdmName(string token, string appname = null)
        {
            try
            {

                // if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                if (string.IsNullOrEmpty(token) || (!ValidateToken(token) && !IsTokenValidexternalapp(token, appname)))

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


                var action = _dalReports.GetBdmName(token, appname);

                return Ok(action);
            }
            catch (Exception ex)
            {
                // Log the exception
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        // Added By Durgesh 06-10-2025
        [HttpGet]
        [Route("GetMeetingReportsApp")]
        public IHttpActionResult GetMeetingReports(string token,int companyId,DateTime? fromDate = null,DateTime? toDate = null,int startIndex = 0,int pageSize = 10,string sortColumn = "MeetingID",string sortDirection = "DESC",string meetingLocation = null,string meetingStatus = null,string searchText = null)
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });
                }

                var meetings = _dalReports.GetMeetingReports(
                    companyId,
                    fromDate,
                    toDate,
                    meetingLocation,
                    meetingStatus,
                    startIndex,
                    pageSize,
                    searchText,
                    sortColumn,
                    sortDirection);

                return Ok(meetings);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.ToString());  
                return InternalServerError(ex);
            }
        }

        // Comment By Durgesh 
        //[HttpGet]
        //[Route("GetMeetingReports")]
        //public IHttpActionResult GetMeetingReports(string token, int companyId, string MeetingStatus, string MeetingLocation, DateTime? date)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(token) || !ValidateToken(token))
        //        {

        //            return Content(HttpStatusCode.Forbidden, new
        //            {
        //                message = "Authentication failed. Invalid or missing token.",
        //                code = (int)HttpStatusCode.Forbidden
        //            });
        //        }
        //        var contacts = _dalReports.GetMeetingReports(companyId, MeetingStatus, MeetingLocation, date);
        //        return Ok(contacts);
        //    }
        //    catch (Exception ex)
        //    {
        //        Helper.write_log(ex.Message.ToString());
        //        return InternalServerError(ex);
        //    }
        //}
        [HttpGet]
        [Route("getActivityListReports")]
        public IHttpActionResult GetActivityReports(string token,int companyId,int? leadId = null,int? leadActionId = null,int? activityId = null,DateTime? createdDate = null,int startIndex = 0,int pageSize = -1,string searchText = null,string sortColumn = null,string sortDirection = "ASC")
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });
                }

                var contacts = _dalReports.GetActivityListReports(
                    companyId,
                    leadId,
                    leadActionId,
                    activityId,
                    createdDate,
                    startIndex,
                    pageSize,
                    searchText,
                    sortColumn,
                    sortDirection
                );

                return Ok(contacts);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


        [HttpGet]
        [Route("getExportLogsReports")]
        public IHttpActionResult GetExportLogsReports(string token,int companyId,DateTime? fromDate = null, DateTime? toDate = null,int startIndex = 0, int pageSize = -1,string searchText = null,string sortColumn = "ExportedOn", string sortDirection = "ASC")
        {
            try
            {
                if (string.IsNullOrEmpty(token) || !ValidateToken(token))
                {
                    return Content(HttpStatusCode.Forbidden, new
                    {
                        message = "Authentication failed. Invalid or missing token.",
                        code = (int)HttpStatusCode.Forbidden
                    });
                }

                var result = _dalReports.GetExportLogsListReports(
                    companyId,
                    fromDate,
                    toDate,
                    startIndex,
                    pageSize,
                    searchText,
                    sortColumn, 
                    sortDirection
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetCountryList")]
        public IHttpActionResult GetCountryList()
        {
            try
            {
                var country = _dalReports.getGetCountryList();
                return Ok(country);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetStateList")]
        public IHttpActionResult GetStateList(int? countryId)
        {
            try
            {
                var country = _dalReports.getGetStateList(countryId);
                return Ok(country);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("GetCityList")]
        public IHttpActionResult GetCityList(int? stateId)
        {
            try
            {
                var country = _dalReports.getGetCityList(stateId);
                return Ok(country);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }
    }
}
