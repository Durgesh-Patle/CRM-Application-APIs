using Crm_Api_.DataAcessLayer.DAL;
using Crm_Api_.DataAcessLayer.IDAL;
using CylsysCrmApi.DAL;
using CylsysCrmApi.Handler;
using CylsysCrmApi.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Web;
using System.Web.Http;

namespace CylsysCrmApi.Controllers
{
    public class LoginController : ApiController
    {
        IDALLogin _dalLogin = new DALLogin();


        //public IHttpActionResult ValidateUser(string EmailID, string Password, int? deviceid)
        //{
        //    try
        //    {
        //        if (!deviceid.HasValue || deviceid == 0)
        //        {
        //            return Content(HttpStatusCode.Unauthorized, new TokenUtility.ErrorResponse
        //            {
        //                Code = 401,
        //                Message = "Device ID is required."
        //            });
        //        }

        //        // Step 1: Validate user credentials first
        //        var loginDetailModel = _dalLogin.ValidateUser(EmailID, Password, deviceid.Value);

        //        if (loginDetailModel == null)
        //        {
        //            return Content(HttpStatusCode.Forbidden, new TokenUtility.ErrorResponse
        //            {
        //                Code = 403,
        //                Message = "Invalid email or password."
        //            });
        //        }

        //        // Step 2: Generate token after user is validated
        //        string token = GenerateToken(EmailID);

        //        // Step 3: Save login details and check success
        //        var saveStatus = _dalLogin.SaveLoginDetails(token, EmailID, deviceid.Value);

        //        if (!saveStatus.Status)
        //        {
        //            return Content(HttpStatusCode.Unauthorized, new TokenUtility.ErrorResponse
        //            {
        //                Code = 401,
        //                Message = "Login failed. Could not save login details."
        //            });
        //        }

        //        // Step 4: Populate session info
        //        loginDetailModel.LoginTime = DateTime.UtcNow.AddMinutes(330); // IST
        //        HttpContext.Current.Session["UserInfo"] = loginDetailModel;
        //        HttpContext.Current.Session["UserDetails"] = JsonConvert.SerializeObject(loginDetailModel);

        //        string sessionId = HttpContext.Current?.Session?.SessionID ?? Guid.NewGuid().ToString(); // fallback if session null
        //        string ipAddress = HttpContext.Current?.Request?.ServerVariables["HTTP_X_FORWARDED_FOR"];
        //        if (string.IsNullOrEmpty(ipAddress))
        //        {
        //            ipAddress = HttpContext.Current?.Request?.ServerVariables["REMOTE_ADDR"];
        //        }

        //        LogHelper.InsertInUserLoginLogs(sessionId, ipAddress);

        //        return Content(HttpStatusCode.OK, loginDetailModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        Helper.write_log(ex.ToString());
        //        return Content(HttpStatusCode.InternalServerError, new TokenUtility.ErrorResponse
        //        {
        //            Code = 500,
        //            Message = "An error occurred while processing your request."
        //        });
        //    }
        //}


        [HttpGet]
        public IHttpActionResult ValidateUser(string EmailID, string Password, int? deviceid)
        {
            try
            {
                if (deviceid.HasValue)
                {
                    int? nullable = deviceid;
                    int num = 0;
                    if (!(nullable.GetValueOrDefault() == num & nullable.HasValue))
                    {
                        ResponseModel responseModel = new ResponseModel();
                        if (this._dalLogin.SaveLoginDetails(this.GenerateToken(EmailID), EmailID, deviceid.Value).Status)
                        {
                            LoginModel.LoginDetailModel loginDetailModel = this._dalLogin.ValidateUser(EmailID, Password, deviceid.Value);
                            if (loginDetailModel == null)
                                return (IHttpActionResult)this.Content<TokenUtility.ErrorResponse>(HttpStatusCode.Forbidden, new TokenUtility.ErrorResponse()
                                {
                                    Code = 403,
                                    Message = "Invalid email,password."
                                });
                            loginDetailModel.LoginTime = DateTime.UtcNow.AddMinutes(330.0);
                            JsonConvert.SerializeObject((object)loginDetailModel);
                            string sessionId = HttpContext.Current.Session.SessionID;
                            string serverVariable = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                            if (string.IsNullOrEmpty(serverVariable))
                                serverVariable = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                            loginDetailModel.LoginTime = DateTime.UtcNow.AddMinutes(330.0);
                            HttpContext.Current.Session["UserInfo"] = (object)loginDetailModel;
                            HttpContext.Current.Session["UserDetails"] = (object)JsonConvert.SerializeObject((object)loginDetailModel);
                            LogHelper.InsertInUserLoginLogs(sessionId, serverVariable);
                            return (IHttpActionResult)this.Content<LoginModel.LoginDetailModel>(HttpStatusCode.OK, loginDetailModel);
                        }
                        return (IHttpActionResult)this.Content<TokenUtility.ErrorResponse>(HttpStatusCode.Unauthorized, new TokenUtility.ErrorResponse()
                        {
                            Code = 401,
                            Message = "Invalid email or password."
                        });
                    }
                }
                return (IHttpActionResult)this.Content<TokenUtility.ErrorResponse>(HttpStatusCode.Unauthorized, new TokenUtility.ErrorResponse()
                {
                    Code = 401,
                    Message = "Device ID is required."
                });
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                return (IHttpActionResult)this.Content<TokenUtility.ErrorResponse>(HttpStatusCode.InternalServerError, new TokenUtility.ErrorResponse()
                {
                    Code = 500,
                    Message = "An error occurred while processing your request."
                });
            }
        }



        //    private string GenerateToken(string EmailID)
        //    {
        //        SigningCredentials signingCredentials1 = new SigningCredentials((SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ConfigurationManager.AppSettings["config:JwtKey"])), "HS256");
        //        List<Claim> claimList1 = new List<Claim>()
        //{
        //  new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", EmailID),
        //  new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", EmailID + Guid.NewGuid().ToString())
        //};
        //        string appSetting1 = ConfigurationManager.AppSettings["Jwt:Issuer"];
        //        string appSetting2 = ConfigurationManager.AppSettings["Jwt:Audience"];
        //        List<Claim> claimList2 = claimList1;
        //        DateTime? nullable1 = new DateTime?(DateTime.Now.AddMinutes(15.0));
        //        SigningCredentials signingCredentials2 = signingCredentials1;
        //        DateTime? nullable2 = new DateTime?();
        //        DateTime? nullable3 = nullable1;
        //        SigningCredentials signingCredentials3 = signingCredentials2;
        //        return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)new JwtSecurityToken(appSetting1, appSetting2, (IEnumerable<Claim>)claimList2, nullable2, nullable3, signingCredentials3));
        //    }



        private string GenerateToken(string emailId)
        {
            //string key = ConfigurationManager.AppSettings["config:JwtKey"];
            //string issuer = ConfigurationManager.AppSettings["Jwt:Issuer"];
            //string audience = ConfigurationManager.AppSettings["Jwt:Audience"];

            string key = ConfigurationManager.AppSettings["config:JwtKey"];
            string issuer = ConfigurationManager.AppSettings["config:JwtIssuer"];
            string audience = ConfigurationManager.AppSettings["config:JwtAudience"];

            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            // var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, emailId),
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
