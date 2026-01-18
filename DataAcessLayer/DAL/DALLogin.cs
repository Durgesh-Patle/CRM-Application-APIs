using Crm_Api_.DataAcessLayer.IDAL;
using CylsysCrmApi.DAL;
using CylsysCrmApi.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace Crm_Api_.DataAcessLayer.DAL
{
    public class DALLogin : IDALLogin
    {

        private readonly string constr = ConfigurationManager.AppSettings.Get("DbCon");
        public ResponseModel SaveLoginDetails(string token, string EmailID, int deviceid)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                DateTime now = DateTime.Now;
                DateTime dateTime = now.AddMinutes(15.0);
                using (SqlConnection connection = new SqlConnection(this.constr))
                {
                    connection.Open();
                    SqlCommand sqlCommand = new System.Data.SqlClient.SqlCommand("sp_save_login_token_details", connection);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@p_token", (object)token);
                    sqlCommand.Parameters.AddWithValue("@p_email", (object)EmailID);
                    sqlCommand.Parameters.AddWithValue("@p_start_date", (object)now);
                    sqlCommand.Parameters.AddWithValue("@p_end_date", (object)dateTime);
                    sqlCommand.Parameters.AddWithValue("@p_device_id", (object)deviceid);
                    if (sqlCommand.ExecuteNonQuery() >= -1)
                    {
                        responseModel.Status = true;
                        responseModel.Message = "Login details saved successfully.";
                    }
                    else
                    {
                        responseModel.Status = false;
                        responseModel.Message = "Failed to save login details.";
                    }
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = false;
                responseModel.Message = "An error occurred while processing your request.";
            }
            return responseModel;
        }

        public LoginModel.LoginDetailModel ValidateUser(string EmailID, string Password, int deviceid)
        {
            if (string.IsNullOrEmpty(EmailID) || string.IsNullOrEmpty(Password))
                return (LoginModel.LoginDetailModel)null;
            LoginModel.LoginDetailModel loginDetailModel = new LoginModel.LoginDetailModel();
            SqlConnection connection = new SqlConnection(this.constr);
            try
            {
                string str = Helper.Encrypt(Password);
                SqlCommand sqlCommand = new SqlCommand("sproc_GetLoginDetail", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlCommand selectCommand = sqlCommand;
                selectCommand.Parameters.AddWithValue("@EmailID", (object)EmailID);
                selectCommand.Parameters.AddWithValue("@Password", (object)str);
                selectCommand.Parameters.AddWithValue("@DeviceId", (object)deviceid);
                connection.Open();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                if (dataSet.Tables[0].Rows.Count == 0)
                {
                    loginDetailModel = (LoginModel.LoginDetailModel)null;
                }
                else
                {
                    for (int index = 0; index < dataSet.Tables[0].Rows.Count; ++index)
                    {
                        loginDetailModel.Token = dataSet.Tables[0].Rows[index]["Token"].ToString();
                        loginDetailModel.UserID = Convert.ToInt32(dataSet.Tables[0].Rows[index]["CompanyUserID"].ToString());
                        loginDetailModel.CompanyID = Convert.ToInt32(dataSet.Tables[0].Rows[index]["CompanyID"].ToString());
                        loginDetailModel.CompanyName = dataSet.Tables[0].Rows[index]["CompanyName"].ToString();
                        loginDetailModel.MobileNo = dataSet.Tables[0].Rows[index]["MobileNo"].ToString();
                        loginDetailModel.EmailID = dataSet.Tables[0].Rows[index][nameof(EmailID)].ToString();
                        loginDetailModel.UserName = dataSet.Tables[0].Rows[index]["UserName"].ToString();
                        loginDetailModel.RoleID = Convert.ToInt32(dataSet.Tables[0].Rows[index]["Role"].ToString());
                        loginDetailModel.RoleRights = dataSet.Tables[0].Rows[index]["RoleRights"].ToString();
                        loginDetailModel.PhotoURL = dataSet.Tables[0].Rows[index]["PhotoURL"].ToString();
                        loginDetailModel.ProfileURL = dataSet.Tables[0].Rows[index]["ProfileURL"].ToString();
                    }
                    if (loginDetailModel.RoleID > 0)
                    {
                        if (!string.IsNullOrEmpty(loginDetailModel.RoleRights))
                            loginDetailModel.RoleRightDetails = JsonConvert.DeserializeObject<List<LoginModel.RoleRightDetailModel>>(loginDetailModel.RoleRights);
                        else
                            loginDetailModel = (LoginModel.LoginDetailModel)null;
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.write_log(ex.Message.ToString());
                loginDetailModel = (LoginModel.LoginDetailModel)null;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            return loginDetailModel;
        }



    }
}