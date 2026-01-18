using CylsysCrmApi.DAL;
using CylsysCrmApi.DataAcessLayer.IDAL;
using CylsysCrmApi.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Web.Http;

namespace CylsysCrmApi.Controllers
{
    [RoutePrefix("api/meeting")]
    public class MeetingController : ApiController
    {
        IDALMeeting _dalMeeting = new DALMeeting();


        // ✅ Token validation method
        private bool ValidateToken(string token)
        {
            var mySecret = Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["config:JwtKey"]);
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
                    ClockSkew = TimeSpan.Zero
                };

                ClaimsPrincipal principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                var emailClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(emailClaim))
                    return false;

                return IsTokenValidInDatabase(token, emailClaim);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return false;
            }
        }

        // ✅ Check token in DB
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
                        return false;

                    return Convert.ToInt32(result) > 0;
                }
            }
            catch (Exception ex)
            {
                Helper.write_log($"Token validation failed: {ex.Message}");
                return false;
            }
        }

        [HttpGet]
        [Route("getResponseByMeetingId")]
        public IHttpActionResult GetResponseByMeetingId(string token, int meetingId)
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

                var meetingResponse = _dalMeeting.GetResponseByMeetingId(meetingId);

                if (meetingResponse == null || !meetingResponse.Any())
                    return NotFound();

                return Ok(meetingResponse);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }



        [HttpPost]
        [Route("SaveResponse")]
        public IHttpActionResult SaveResponse(string token, [FromBody] ResponseData model)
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

                var response = _dalMeeting.SaveResponse(model);

                if (response == null || !response.Status)
                    return BadRequest(response?.Message ?? "Failed to save response.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return InternalServerError(ex);
            }
        }


    }
}
