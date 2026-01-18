using CylsysCrmApi.DAL;
using CylsysCrmApi.IDAL;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Web.Http;
using static CylsysCrmApi.DAL.TokenUtility;

namespace CylsysCrmApi.Controllers
{
    [RoutePrefix("api/contact")]
    public class ContactController : ApiController
    {
        IDALContact _dalContact = new DALContact();
        IDALReports _dalReport = new DALReports();
        //private readonly IDALContact _dalContact;

        //private readonly IDALReports _dalReports;


        //public ContactController(IDALContact dalContact, IDALReports dalReports)
        //{
        //    _dalContact = dalContact;
        //    _dalReports = dalReports;
        //}

        private bool ValidateToken(string token)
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
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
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
        }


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
        [Route("getContact")]
        public IHttpActionResult GetContactList(string token, int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId)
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

                var lstContact = _dalContact.GetContactList(start, length, searchText, sortColumn, sortDirection, companyId);
                return Ok(lstContact);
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
