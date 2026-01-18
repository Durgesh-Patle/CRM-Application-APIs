using CylsysCrmApi.DataAcessLayer.IDAL;
using CylsysCrmApi.Handler;
using CylsysCrmApi.Models;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace CylsysCrmApi.DAL
{
    public class DALMeeting : IDALMeeting
    {
        readonly string constr = ConfigurationManager.AppSettings.Get("DbCon");

        public List<MetingModel> GetResponseByMeetingId(int meetingId)
        {
            List<MetingModel> responseList = new List<MetingModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@MeetingID", meetingId);

                    responseList = con.Query<MetingModel>(
                        "EXEC usp_GetMeetingResponseByMeetingID @MeetingID",
                        parameters
                    ).AsList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message.ToString());
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }
            return responseList;
        }

        ResponseModel IDALMeeting.SaveResponse(ResponseData model)
        { 
            var userid = UserManager.User.UserID;
            var companyID = UserManager.User.CompanyID;
            var email = UserManager.User.EmailID;
            ResponseModel responseModel = new ResponseModel();

            try
            {
                string formattedWhatWasWanted = null;
                if (!string.IsNullOrEmpty(model.WhatWasWanted))
                {


                    //  model.WhatWasWanted me frontend se JSON string
                    //[
                    //   { "ID": 1, "Name": "Web Development" },
                    //   { "ID": 2, "Name": "App Development" }
                    //]

                    var selectedWantedList = JsonConvert.DeserializeObject<List<WhatWasWantedItem>>(model.WhatWasWanted);
                    // model.WhatWasWanted me frontend se JSON string use convart 
                    // Step 2: Convert to "1:Web Development,2:App Development"
                    formattedWhatWasWanted = string.Join(",", selectedWantedList.Select(x => $"{x.ID}:{x.Name}"));
                }


               
                using (SqlConnection connection = new SqlConnection(constr))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_SaveOrUpdateMeetingResponse", connection)) // Fix: use `connection` instead of `conn`
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                        //     cmd.Parameters.AddWithValue("@MeetingFeedback", model.MeetingFeedback ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Requirement", model.Requirement ?? (object)DBNull.Value);
                        //    cmd.Parameters.AddWithValue("@WhatWasWanted", model.WhatWasWanted ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WhatWasWanted", (object)formattedWhatWasWanted ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@Remark", model.Remark ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Meetingstatus", model.Meetingstatus ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CustomerBehaviorRating", model.CustomerBehaviour);

                        cmd.Parameters.AddWithValue("@CompanyID", companyID);
                        cmd.Parameters.AddWithValue("@CreatedBy", userid);
                        cmd.Parameters.AddWithValue("@EmailID", email ?? (object)DBNull.Value);


                        int rowsAffected = cmd.ExecuteNonQuery();

                        responseModel.Status = rowsAffected > 0;
                        responseModel.Message = rowsAffected > 0 ? "Response saved successfully." : "No record inserted.";
                    }
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = false;
                responseModel.Message = "An error occurred while saving the response.";
                // Optionally log ex.Message
            }

            return responseModel;
            
        }
    }
}
