using CylsysCrmApi.Handler;
using CylsysCrmApi.IDAL;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static CylsysCrmApi.Models.ReportsModel;

namespace CylsysCrmApi.DAL
{
    public class DALReports : IDALReports
    {
        readonly string constr = ConfigurationManager.AppSettings.Get("DbCon");


        public List<ReportNameModel> GetReportsName()
        {
            List<ReportNameModel> lstLeadReport = new List<ReportNameModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();

                    lstLeadReport = con.Query<ReportNameModel>("GetReportsData", commandType: CommandType.StoredProcedure).ToList();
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
            return lstLeadReport;
        }


        /*public List<EmailLog> getAction()

        {
            List<EmailLog> res = new List<EmailLog>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    res = con.Query<EmailLog>("GetActionNames", commandType: CommandType.StoredProcedure).ToList();
                   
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
                return res;
            }
        }*/


        public List<EmailLog> getAction()
        {
            List<EmailLog> res = new List<EmailLog>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var queryResult = con.Query("GetActionNames", commandType: CommandType.StoredProcedure).ToList();

                    foreach (var row in queryResult)
                    {
                        EmailLog u = new EmailLog
                        {
                            user_action = row.UserAction != null ? row.UserAction.ToString() : ""
                        };
                        res.Add(u);
                    }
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
            return res;
        }

        public List<UserPageAccessLogsModel> getPage()

        {
            List<UserPageAccessLogsModel> res = new List<UserPageAccessLogsModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {

                try
                {
                    con.Open();

                    res = con.Query<UserPageAccessLogsModel>("GetDistinctPageNames", commandType: CommandType.StoredProcedure).ToList();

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
                return res;
            }
        }


        public List<DropDownMasterModel> GetDropDownList(string CategoryID)
        {
            List<DropDownMasterModel> DropDownList = new List<DropDownMasterModel>();
            using (SqlConnection con = new SqlConnection(constr))
                try
                {
                    //   var CompanyID = UserManager.User.CompanyID;
                    SqlCommand cmd = new SqlCommand("sproc_GetDropDownValueList", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CompanyID", 2);
                    cmd.Parameters.AddWithValue("@CategoryID", CategoryID);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DropDownMasterModel Action = new DropDownMasterModel();
                        Action.ID = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"].ToString());
                        Action.CategoryID = Convert.ToInt32(ds.Tables[0].Rows[i]["CategoryID"].ToString());
                        Action.CategoryName = ds.Tables[0].Rows[i]["CategoryName"].ToString();
                        Action.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                        Action.IsDefault = ds.Tables[0].Rows[i]["IsDefault"] != DBNull.Value ? Convert.ToBoolean(ds.Tables[0].Rows[i]["IsDefault"].ToString()) : false;
                        Action.IsActive = ds.Tables[0].Rows[i]["IsActive"] != DBNull.Value ? Convert.ToBoolean(ds.Tables[0].Rows[i]["IsActive"].ToString()) : true;
                        DropDownList.Add(Action);
                    }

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
            return DropDownList;
        }

        private TokenValidationResult GetTokenValidationResult(string token, string appname)
        {
            TokenValidationResult result = null;
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["DbCon"]))
                using (SqlCommand cmd = new SqlCommand("sp_get_valid_crm_token", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@CurrentDate", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@app_name", (object)appname ?? DBNull.Value);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result = new TokenValidationResult
                            {
                                StatusMessage = reader["StatusMessage"]?.ToString(),
                                TokenId = reader["tokenid"] as int?,
                                AppName = reader["app_name"]?.ToString(),
                                ModuleName = reader["module_name"]?.ToString(),
                                TokenValue = reader["token_value"]?.ToString(),
                                FromDate = reader["from_date"] as DateTime?,
                                ToDate = reader["to_date"] as DateTime?,
                                CreatedDate = reader["created_date"] as DateTime?,
                                ModifiedDate = reader["modified_date"] as DateTime?,
                                // CreatedBy = reader["created_by"] as int?,
                                CreatedBy = int.Parse(reader["created_by"]?.ToString()),

                                Role = reader["role"] as int?,
                                Company_Id = reader["companyid"] as int?
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.write_log($"Token validation failed for GetTokenValidationResult(): {ex.Message}");
            }

            return result;
        }

        public List<UserDetailModel> GetUserList(string token, string appname)
        {
            List<UserDetailModel> UserList = new List<UserDetailModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    int CompanyID;
                    int CompanyUserID;
                    bool fullAccess;

                    if (!string.IsNullOrEmpty(appname))
                    {
                        var tokenInfo = GetTokenValidationResult(token, appname);
                        if (tokenInfo == null || tokenInfo.StatusMessage != "Success")
                        {
                            Helper.write_log("Invalid token or token expired");
                            return UserList;
                        }

                        CompanyUserID = tokenInfo.CreatedBy ?? 0;
                        CompanyID = tokenInfo.Company_Id ?? 0;
                        fullAccess = true;
                    }
                    else
                    {
                        CompanyID = UserManager.User.CompanyID;
                        CompanyUserID = UserManager.User.UserID;
                        fullAccess = UserManager.User.RoleID > 0
                            ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 5).FirstOrDefault()?.FullAccess ?? false
                            : true;
                    }

                    SqlCommand cmd = new SqlCommand("sproc_GettblCompanyUserList", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                    cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                    cmd.Parameters.AddWithValue("@FullAccess", fullAccess);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        UserList.Add(new UserDetailModel
                        {
                            UserID = Convert.ToInt32(row["CompanyUserID"]),
                            UserName = row["UserName"].ToString(),
                            EmailID = row["EmailID"].ToString(),
                            MobileNo = row["MobileNo"] != DBNull.Value ? row["MobileNo"].ToString() : "",
                            IsActive = Convert.ToBoolean(row["IsActive"]),
                            RoleID = Convert.ToInt32(row["Role"]),
                            RoleName = row["RoleName"].ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return UserList;
        }


        //commented by anisha
        //public List<UserDetailModel> GetUserList()
        //{
        //    List<UserDetailModel> UserList = new List<UserDetailModel>();
        //    using (SqlConnection con = new SqlConnection(constr))
        //        try
        //        {
        //            var CompanyID = UserManager.User.CompanyID;
        //            var CompanyUserID = UserManager.User.UserID;
        //            var fullAccess = UserManager.User.RoleID > 0 ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 5).FirstOrDefault().FullAccess : true;
        //            SqlCommand cmd = new SqlCommand("sproc_GettblCompanyUserList", con);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
        //            cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
        //            cmd.Parameters.AddWithValue("@FullAccess", fullAccess);

        //            con.Open();
        //            SqlDataAdapter da = new SqlDataAdapter();
        //            da.SelectCommand = cmd;
        //            DataSet ds = new DataSet();
        //            da.Fill(ds);

        //            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //            {
        //                UserDetailModel User = new UserDetailModel();
        //                User.UserID = Convert.ToInt32(ds.Tables[0].Rows[i]["CompanyUserID"].ToString());
        //                User.UserName = ds.Tables[0].Rows[i]["UserName"].ToString();
        //                User.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
        //                User.MobileNo = ds.Tables[0].Rows[i]["MobileNo"] != DBNull.Value ? ds.Tables[0].Rows[i]["MobileNo"].ToString() : "";
        //                User.IsActive = Convert.ToBoolean(ds.Tables[0].Rows[i]["IsActive"].ToString());
        //                User.RoleID = Convert.ToInt32(ds.Tables[0].Rows[i]["Role"].ToString());
        //                User.RoleName = ds.Tables[0].Rows[i]["RoleName"].ToString();

        //                UserList.Add(User);
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Helper.write_log(ex.Message.ToString());
        //        }
        //        finally
        //        {
        //            con.Close();
        //            con.Dispose();
        //        }
        //    return UserList;
        //}


        public List<DealReportModel> getClient()
        {

            //var userid = UserManager.User.UserID;
            var companyID = UserManager.User.CompanyID;
            List<DealReportModel> res = new List<DealReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {

                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CompanyID", companyID);
                    res = con.Query<DealReportModel>("GetClientNames", parameters, commandType: CommandType.StoredProcedure).ToList();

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
                return res;

            }
        }



        public List<LeadDataModel> getCompanySector()
        {
            List<LeadDataModel> res = new List<LeadDataModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {

                try
                {

                    con.Open();
                    res = con.Query<LeadDataModel>("GetCompanySector", commandType: CommandType.StoredProcedure).ToList();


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

                return res;

            }



        }


        public List<DealDataModel> getDealType()
        {
            List<DealDataModel> res = new List<DealDataModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {

                try
                {
                    con.Open();
                    res = con.Query<DealDataModel>("GetDealType", commandType: CommandType.StoredProcedure).ToList();
                    /*using (SqlCommand cmd = new SqlCommand("GetDealType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DealDataModel u = new DealDataModel();
                                u.Business = string.IsNullOrWhiteSpace(reader["Business"].ToString()) ? "" : reader["Business"].ToString();
                                res.Add(u);
                            }
                        }
                    }*/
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

                return res;

            }



        }

        public List<ContactListModel> getStatusList()

        {
            List<ContactListModel> res = new List<ContactListModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetStatusList", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ContactListModel u = new ContactListModel();
                                u.ID = string.IsNullOrEmpty(reader["ID"].ToString()) ? 0 : Convert.ToInt32(reader["ID"]);
                                u.Name = string.IsNullOrWhiteSpace(reader["Name"].ToString()) ? "" : reader["Name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }

        public List<ContactListModel> getDesignationList()

        {
            List<ContactListModel> res = new List<ContactListModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetDesignation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ContactListModel u = new ContactListModel();
                                u.ID = string.IsNullOrEmpty(reader["ID"].ToString()) ? 0 : Convert.ToInt32(reader["ID"]);
                                u.Name = string.IsNullOrWhiteSpace(reader["Name"].ToString()) ? "" : reader["Name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }


        public List<ContactListModel> getEmploymentTypeList()

        {
            List<ContactListModel> res = new List<ContactListModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetEmploymentType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ContactListModel u = new ContactListModel();
                                u.ID = string.IsNullOrEmpty(reader["ID"].ToString()) ? 0 : Convert.ToInt32(reader["ID"]);
                                u.Name = string.IsNullOrWhiteSpace(reader["Name"].ToString()) ? "" : reader["Name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }


        public List<ContactListModel> getGetIndustryTypeList()

        {
            List<ContactListModel> res = new List<ContactListModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetIndustryType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ContactListModel u = new ContactListModel();
                                u.ID = string.IsNullOrEmpty(reader["ID"].ToString()) ? 0 : Convert.ToInt32(reader["ID"]);
                                u.Name = string.IsNullOrWhiteSpace(reader["Name"].ToString()) ? "" : reader["Name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }

        public List<LeadReportModel> GetLeadsFromDb(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
                                                    string emailIdSearch, string leadIdSearch, string BdmSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter,
                                                    string lead_verticle, string country, string state, string city)
        {
            List<LeadReportModel> lstLeadReport = new List<LeadReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@emailIdSearch", emailIdSearch);
                    parameters.Add("@leadIdSearch", leadIdSearch);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@leadStageFilter", leadStageFilter);
                    parameters.Add("@leadActionFilter", leadActionFilter);
                    parameters.Add("@leadMailActionFilter", leadMailActionFilter);
                    parameters.Add("@lead_verticle", lead_verticle);
                    parameters.Add("@country", country);
                    parameters.Add("@state", state);
                    parameters.Add("@city", city);

                    //lstLeadReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@emailIdSearch,@leadIdSearch,@BdmSearch,@leadStageFilter,@leadActionFilter,@leadMailActionFilter,@lead_verticle,@country,@state,@city", parameters).ToList();
                    //for multiselect
                    lstLeadReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@emailIdSearch,@leadIdSearch,@BdmSearch,@leadStageFilter,@leadActionFilter,@leadMailActionFilter,@lead_verticle,@country,@state,@city", parameters).ToList();
                }
                catch (Exception ex)
                {
                    // Log the exception

                    Helper.write_log(ex.Message.ToString());
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }
            return lstLeadReport;
        }


        public List<EmailLog> GetEmailLogList(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string leadNameSearch, string leadEmailSearch)
        {
            List<EmailLog> lstEmailLog = new List<EmailLog>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@lead_name_search", leadNameSearch);
                    parameters.Add("@lead_email_search", leadEmailSearch);

                    lstEmailLog = con.Query<EmailLog>("EXEC sproc_GetEmailLogReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId, @from_date, @to_date, @lead_name_search,@lead_email_search", parameters).ToList();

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
            return lstEmailLog;

        }

        public List<EmailAnalytics> GetEmailAnalytics(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userActionSearch, string emailIdSearch, string leadIdSearch)
        {
            List<EmailAnalytics> lstEmailAnalytics = new List<EmailAnalytics>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@email_id_search", emailIdSearch);
                    parameters.Add("@lead_id_search", leadIdSearch);
                    parameters.Add("@user_action_search", userActionSearch);


                    //lstEmailAnalytics = con.Query<EmailAnalytics>("EXEC sproc_GetEmailAnalyticsReport @start_index, @page_size, @search_text, @sort_column, @sort_direction, @companyId, @from_date, @to_date, @user_action_search, @email_id_search, @lead_id_search ", parameters).ToList();
                    //Multiselect Filter
                    // lstEmailAnalytics = con.Query<EmailAnalytics>("EXEC sproc_GetEmailAnalyticsReport_NEW @start_index, @page_size, @search_text, @sort_column, @sort_direction, @companyId, @from_date, @to_date, @user_action_search, @email_id_search, @lead_id_search ", parameters).ToList();
                    lstEmailAnalytics = con.Query<EmailAnalytics>("sproc_GetEmailAnalyticsReport_NEW", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120).ToList();

                    //  }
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
            return lstEmailAnalytics;

        }

        public List<LoginLogsModel> GetLoginLogs(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userNameSearch, string userEmailSearch)
        {
            List<LoginLogsModel> lstLoginLogs = new List<LoginLogsModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@user_name_search", userNameSearch);
                    parameters.Add("@user_email_search", userEmailSearch);


                    lstLoginLogs = con.Query<LoginLogsModel>("EXEC sproc_GetLoginLogsReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId, @from_date, @to_date, @user_name_search,@user_email_search", parameters).ToList();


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
            return lstLoginLogs;

        }

        public List<UserPageAccessLogsModel> GetPageAccessLogs(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string emailIdSearch, string page_Id)
        {
            List<UserPageAccessLogsModel> lstUserPageAccessLogsModel = new List<UserPageAccessLogsModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@email_id_search", emailIdSearch);
                    parameters.Add("@page_id_search", page_Id);

                    //lstUserPageAccessLogsModel = con.Query<UserPageAccessLogsModel>(
                    //    "EXEC sproc_GetPageAccessLogsReport @start_index, @page_size, @search_text, @sort_column, @sort_direction,@companyId, @from_date, @to_date, @email_id_search,@page_id_search",
                    //    parameters).ToList();


                    lstUserPageAccessLogsModel = con.Query<UserPageAccessLogsModel>(
                        "EXEC sproc_GetPageAccessLogsReport_NEW @start_index, @page_size, @search_text, @sort_column, @sort_direction,@companyId, @from_date, @to_date, @email_id_search,@page_id_search",
                        parameters).ToList();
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
            return lstUserPageAccessLogsModel;
        }

        public List<DealReportModel> GetDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection,
           int companyId, DateTime? fromDate, DateTime? toDate,
           string dealIdSearch, string dealNameSearch, string clientNameSearch, string BdmSearch, string dealActionFilter)

        {
            List<DealReportModel> lstDealReport = new List<DealReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@dealIdSearch", dealIdSearch);
                    parameters.Add("@dealNameSearch", dealNameSearch);
                    parameters.Add("@clientNameSearch", clientNameSearch);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@dealActionFilter", dealActionFilter);
                    //lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetDealReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@dealIdSearch,@dealNameSearch,@clientNameSearch,@BdmSearch,@dealActionFilter", parameters).ToList();
                    //For Multiselect filter
                    lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetDealReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@dealIdSearch,@dealNameSearch,@clientNameSearch,@BdmSearch,@dealActionFilter", parameters).ToList();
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
            return lstDealReport;

        }

        public List<PartnersReportModel> GetPartners(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
            int? leadIdSearch, string leadNameSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter, string BdmSearch, string country, string state, string city)
        {
            List<PartnersReportModel> lstPartners = new List<PartnersReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@leadIdSearch", leadIdSearch);
                    parameters.Add("@leadNameSearch", leadNameSearch);
                    parameters.Add("@partnerStageSearch", leadStageFilter);
                    parameters.Add("@leadActionSearch", leadActionFilter);
                    parameters.Add("@mailActionSearch", leadMailActionFilter);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@country", country);
                    parameters.Add("@state", state);
                    parameters.Add("@city", city);
                    //  lstPartners = con.Query<PartnersReportModel>("EXEC sproc_GetPartnerReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@leadIdSearch,@leadNameSearch,@partnerStageSearch,@leadActionSearch,@mailActionSearch,@BdmSearch,@country,@state,@city", parameters).ToList();
                    //for multiselect filters
                    lstPartners = con.Query<PartnersReportModel>("EXEC sproc_GetPartnerReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@leadIdSearch,@leadNameSearch,@partnerStageSearch,@leadActionSearch,@mailActionSearch,@BdmSearch,@country,@state,@city", parameters).ToList();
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
            return lstPartners;

        }


        public List<DealReportModel> GetKeyAccount(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            List<DealReportModel> lstDealReport = new List<DealReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);

                    lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetKeyAccountReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();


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
            return lstDealReport;

        }


        public List<DealReportModel> GetLostDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            List<DealReportModel> lstDealReport = new List<DealReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);

                    //lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetLostDealReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();
                    //Multiselect filter
                    lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetLostDealReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();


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
            return lstDealReport;

        }


        public List<LeadReportModel> GetTodayLeads(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            List<LeadReportModel> lstTodayLeadsReport = new List<LeadReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);

                    lstTodayLeadsReport = con.Query<LeadReportModel>("EXEC sproc_GetTodayLeadsReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();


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
            return lstTodayLeadsReport;

        }

        public List<LeadReportModel> GetLeadsBySource(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string leadSource)
        {
            List<LeadReportModel> lstDealReport = new List<LeadReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@leadSource", leadSource);

                    //lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadBySource @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@leadSource", parameters).ToList();
                    //For multiselect filter
                    lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadBySource_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@leadSource", parameters).ToList();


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
            return lstDealReport;

        }

        public List<LeadReportModel> GetLeadsByIndustry(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string companySector)
        {
            List<LeadReportModel> lstDealReport = new List<LeadReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@companySector", companySector);

                    //lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadByIndustry @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@companySector", parameters).ToList();
                    //multiselect filter
                    lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadByIndustry_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@companySector", parameters).ToList();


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
            return lstDealReport;

        }

        public List<LeadReportModel> GetLeadsByOwnerShip(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            List<LeadReportModel> lstDealReport = new List<LeadReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);

                    //lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadByOwnershipReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();
                    //Multiselect filter
                    lstDealReport = con.Query<LeadReportModel>("EXEC sproc_GetLeadByOwnershipReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch", parameters).ToList();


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
            return lstDealReport;

        }

        public List<DealReportModel> GetDealsByType(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string business)
        {
            List<DealReportModel> lstDealReport = new List<DealReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();

                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@business", business);

                    //lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetDealByType @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@business", parameters).ToList();
                    //Multiselect filter
                    lstDealReport = con.Query<DealReportModel>("EXEC sproc_GetDealByType_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@BdmSearch,@business", parameters).ToList();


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
            return lstDealReport;

        }

        public List<ContactReportList> GetContactReports(int? start, int? length, string searchText, string sortColumn, string sortDirection,
         int companyId, DateTime? fromDate, DateTime? toDate,
         string email, string number, string status, string designation, string employmentType, string industryType, string BdmSearch, string country, string state, string city)

        {
            List<ContactReportList> lstContactReport = new List<ContactReportList>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);
                    parameters.Add("@email", email);
                    parameters.Add("@number", number);
                    parameters.Add("@status", status);
                    parameters.Add("@designation", designation);
                    parameters.Add("@employmentType", employmentType);
                    parameters.Add("@industryType", industryType);
                    parameters.Add("@BdmSearch", BdmSearch);
                    parameters.Add("@country", country);
                    parameters.Add("@state", state);
                    parameters.Add("@city", city);
                    //lstContactReport = con.Query<ContactReportList>("EXEC sproc_GetContactReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@email,@number,@status,@designation,@employmentType,@industryType,@BdmSearch,@country,@state,@city", parameters).ToList();
                    //for multiselect filter
                    lstContactReport = con.Query<ContactReportList>("EXEC sproc_GetContactReport_NEW @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@email,@number,@status,@designation,@employmentType,@industryType,@BdmSearch,@country,@state,@city", parameters).ToList();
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
            return lstContactReport;

        }

        public List<LeadStagewiseReportModel> GetAgentLeadStagewiseReports(int companyId, DateTime? fromDate, DateTime? toDate)
        {
            List<LeadStagewiseReportModel> lstAgentLeadStagewiseReport = new List<LeadStagewiseReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);

                    lstAgentLeadStagewiseReport = con.Query<LeadStagewiseReportModel>("EXEC sproc_GetAgentLeadStagewiseNOreport @companyId,@fromDate,@toDate", parameters).ToList();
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
            return lstAgentLeadStagewiseReport;

        }

        public List<LeadStagewiseReportModel> GetAgentLeadStagewiseReportsApp(int companyId, DateTime? fromDate, DateTime? toDate, int? start = 0, int? length = 10, string searchText = null, string sortDirection = "ASC")
        {
            List<LeadStagewiseReportModel> lstAgentLeadStagewiseReport = new List<LeadStagewiseReportModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@start", start);
                    parameters.Add("@length", length);
                    parameters.Add("@searchText", searchText);
                    parameters.Add("@sortDirection", sortDirection);

                    lstAgentLeadStagewiseReport = con.Query<LeadStagewiseReportModel>(
                        "EXEC sproc_GetAgentLeadStagewiseNOreport_app @companyId, @from_date, @to_date, @start, @length, @searchText, @sortDirection",
                        parameters
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return lstAgentLeadStagewiseReport;
        }

        public List<AgentDealStagewiseReportModel> GetAgentDealStagewiseReports(int companyId, DateTime? fromDate, DateTime? toDate)
        {
            List<AgentDealStagewiseReportModel> lstAgentDealStagewiseReport = new List<AgentDealStagewiseReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {

                    con.Open();
                    var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromDate", fromDate);
                    parameters.Add("@toDate", toDate);

                    lstAgentDealStagewiseReport = con.Query<AgentDealStagewiseReportModel>("EXEC sproc_GetAgentDealStagewiseNOreport @companyId,@fromDate,@toDate", parameters).ToList();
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
            return lstAgentDealStagewiseReport;

        }
        public List<AgentDealStagewiseReportModel> GetAgentDealStagewiseReportsApp(int companyId,DateTime? fromDate,DateTime? toDate,int startIndex = 0,int pageSize = 10,string searchText = null,string sortColumn = "CreatedBy",string sortDirection = "ASC")
        {
            List<AgentDealStagewiseReportModel> lstAgentDealStagewiseReport = new List<AgentDealStagewiseReportModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@companyId", companyId);
                    parameters.Add("@fromdate", fromDate.HasValue ? fromDate.Value.ToString("yyyy-MM-dd") : null);
                    parameters.Add("@todate", toDate.HasValue ? toDate.Value.ToString("yyyy-MM-dd") : null);
                    parameters.Add("@startindex", startIndex);
                    parameters.Add("@pagesize", pageSize);
                    parameters.Add("@searchtext", searchText);
                    parameters.Add("@sortcolumn", sortColumn);
                    parameters.Add("@sortdirection", sortDirection);

                    lstAgentDealStagewiseReport = con.Query<AgentDealStagewiseReportModel>(
                        "sproc_GetAgentDealStagewiseNOreport_app",
                        parameters,
                        commandType: System.Data.CommandType.StoredProcedure
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return lstAgentDealStagewiseReport;
        }

        // public List<AgentAllChannelsNOReportModel> GetAgentChannelwiseReports(int companyId)

        //{
        //    List<AgentAllChannelsNOReportModel> lstAgentChannelwiseReport = new List<AgentAllChannelsNOReportModel>();
        //    using (SqlConnection con = new SqlConnection(constr))
        //    {
        //        try
        //        {

        //            con.Open();
        //            var cmd = new SqlCommand();
        //            DynamicParameters parameters = new DynamicParameters();

        //            parameters.Add("@companyId", companyId);


        //            lstAgentChannelwiseReport = con.Query<AgentAllChannelsNOReportModel>("EXEC sproc_GetAgentAllChannelsNOreport @companyId", parameters).ToList();
        //        }
        //        catch (Exception ex)
        //        {
        //            Helper.write_log(ex.Message.ToString());
        //        }
        //        finally
        //        {
        //            con.Close();
        //            con.Dispose();
        //        }
        //    }
        //    return lstAgentChannelwiseReport;

        //}

        public List<AgentAllChannelsNOReportModel> GetAgentChannelwiseReports(int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch)
        {
            List<AgentAllChannelsNOReportModel> lstAgentChannelwiseReport = new List<AgentAllChannelsNOReportModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@BdmSearch", BdmSearch);

                    lstAgentChannelwiseReport = con.Query<AgentAllChannelsNOReportModel>(
                        "sproc_GetAgentAllChannelsNOreport",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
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
            return lstAgentChannelwiseReport;
        }

        public List<AgentAllChannelsNOReportModel> GetAgentChannelwiseReportsApp(int companyId,DateTime? fromDate, DateTime? toDate,string BdmSearch,int startIndex = 0,int pageSize = 10,string searchText = null, string sortColumn = "Name",string sortDirection = "ASC")
        {
            List<AgentAllChannelsNOReportModel> lstAgentChannelwiseReport = new List<AgentAllChannelsNOReportModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@companyId", companyId);
                    parameters.Add("@from_date", fromDate);
                    parameters.Add("@to_date", toDate);
                    parameters.Add("@BdmSearch", BdmSearch ?? "");

                    parameters.Add("@start_index", startIndex);
                    parameters.Add("@page_size", pageSize);
                    parameters.Add("@search_text", searchText ?? "");
                    parameters.Add("@sort_column", sortColumn ?? "Name");
                    parameters.Add("@sort_direction", sortDirection ?? "ASC");

                    lstAgentChannelwiseReport = con.Query<AgentAllChannelsNOReportModel>(
                        "sproc_GetAgentAllChannelsNOreport_app",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return lstAgentChannelwiseReport;
        }

        public List<GetMeetingModel> GetMeetingReports(int companyId,DateTime? fromDate = null,DateTime? toDate = null,string meetingLocation = null,string meetingStatus = null,int startIndex = 0,int pageSize = 10,string searchText = null,string sortColumn = "MeetingID",string sortDirection = "DESC")
        {
            List<GetMeetingModel> meetingsReport = new List<GetMeetingModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@CompanyID", companyId);
                    parameters.Add("@FromDate", fromDate);
                    parameters.Add("@ToDate", toDate);
                    parameters.Add("@MeetingLocation", meetingLocation);
                    parameters.Add("@MeetingStatus", meetingStatus);
                    parameters.Add("@start_index", startIndex);
                    parameters.Add("@page_size", pageSize);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);

                    meetingsReport = con.Query<GetMeetingModel>(
                        "sp_GetMeetingsData_app",  
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return meetingsReport;
        }

        //public List<GetMeetingModel> GetMeetingReports(int companyId, string MeetingStatus, string MeetingLocation, DateTime? Date)
        //{
        //    List<GetMeetingModel> meetingsReport = new List<GetMeetingModel>();
        //    using (SqlConnection con = new SqlConnection(constr))
        //    {
        //        try
        //        {
        //            con.Open();
        //            DynamicParameters parameters = new DynamicParameters();

        //            //parameters.Add("@CompanyUserID", userId);
        //            parameters.Add("@CompanyID", companyId);
        //            parameters.Add("@MeetingLocation", MeetingLocation);
        //            parameters.Add("@MeetingStatus", MeetingStatus);
        //            parameters.Add("@Date", Date);

        //            meetingsReport = con.Query<GetMeetingModel>(
        //                "usp_GetMeetingsByCompanyAndUser",
        //                parameters,
        //                commandType: CommandType.StoredProcedure
        //            ).ToList();
        //        }
        //        catch (Exception ex)
        //        {
        //            Helper.write_log(ex.Message.ToString());
        //        }
        //        finally
        //        {
        //            con.Close();
        //            con.Dispose();
        //        }
        //    }
        //    return meetingsReport;
        //}

        public List<LeadActivityModel> GetActivityListReports(int companyId,int? leadId = null,int? leadActionId = null,int? activityId = null,DateTime? createdDate = null,int startIndex = 0,int pageSize = -1,string searchText = null,string sortColumn = null,string sortDirection = "ASC")
        {
            List<LeadActivityModel> activityReport = new List<LeadActivityModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@CompanyID", companyId);
                    parameters.Add("@LeadID", leadId);
                    parameters.Add("@LeadAction", leadActionId);
                    parameters.Add("@ActivityId", activityId);
                    parameters.Add("@CreatedDate", createdDate);
                    parameters.Add("@start_index", startIndex);
                    parameters.Add("@page_size", pageSize);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);

                    activityReport = con.Query<LeadActivityModel>(
                        "sp_GetTblLeadActivity_report_app",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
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

            return activityReport;
        }

        public List<SaveExportDetailsModel> GetExportLogsListReports(int companyId,DateTime? fromDate = null,DateTime? toDate = null,int startIndex = 0,int pageSize = -1,string searchText = null,string sortColumn = "ExportedOn", string sortDirection = "ASC")
        {
            List<SaveExportDetailsModel> exportLogsReport = new List<SaveExportDetailsModel>();

            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@CompanyId", companyId);
                    parameters.Add("@FromDate", fromDate);
                    parameters.Add("@ToDate", toDate);
                    parameters.Add("@start_index", startIndex);
                    parameters.Add("@page_size", pageSize);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);

                    exportLogsReport = con.Query<SaveExportDetailsModel>(
                        "sp_GetExportLogs_app",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.ToString());
                }
                finally
                {
                    con.Close();
                }
            }

            return exportLogsReport;
        }

        public List<BDMDropDownModel> GetBdmName(string token, string appname)
        {
            List<BDMDropDownModel> UserList = new List<BDMDropDownModel>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    int CompanyID;
                    int CompanyUserID;
                    bool fullAccess;

                    if (!string.IsNullOrEmpty(appname))
                    {
                        var tokenInfo = GetTokenValidationResult(token, appname);
                        if (tokenInfo == null || tokenInfo.StatusMessage != "Success")
                        {
                            Helper.write_log("Invalid token or token expired");
                            return UserList;
                        }

                        CompanyUserID = tokenInfo.CreatedBy ?? 0;
                        CompanyID = tokenInfo.Company_Id ?? 0;
                        fullAccess = true;
                    }
                    else
                    {
                        CompanyID = UserManager.User.CompanyID;
                        CompanyUserID = UserManager.User.UserID;
                        fullAccess = UserManager.User.RoleID > 0
                            ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 5).FirstOrDefault()?.FullAccess ?? false
                            : true;
                    }

                    SqlCommand cmd = new SqlCommand("sproc_GettblBDMList", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                    cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                    cmd.Parameters.AddWithValue("@FullAccess", fullAccess);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        UserList.Add(new BDMDropDownModel
                        {
                            ID = Convert.ToInt32(row["ID"]),
                            Name = row["Name"].ToString()
                        });
                    }
                }
                catch (Exception ex)
                {
                    Helper.write_log(ex.Message);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            }

            return UserList;
        }

        public List<CountryModel> getGetCountryList()
        {
            List<CountryModel> res = new List<CountryModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    //var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetContactCountryList", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                CountryModel u = new CountryModel();
                                u.CountryID = string.IsNullOrEmpty(reader["CountryID"].ToString()) ? 0 : Convert.ToInt32(reader["CountryID"]);
                                u.CountryName = string.IsNullOrWhiteSpace(reader["CountryName"].ToString()) ? "" : reader["CountryName"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }

        public List<StateModel> getGetStateList(int? countryId)
        {
            List<StateModel> res = new List<StateModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    //var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetContactStateList", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        cmd.Parameters.AddWithValue("@CountryID", countryId);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                StateModel u = new StateModel();
                                u.StateID = string.IsNullOrEmpty(reader["StateID"].ToString()) ? 0 : Convert.ToInt32(reader["StateID"]);
                                u.StateName = string.IsNullOrWhiteSpace(reader["StateName"].ToString()) ? "" : reader["StateName"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }
        public List<CityModel> getGetCityList(int? stateId)
        {
            List<CityModel> res = new List<CityModel>();
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                try
                {
                    //var CompanyID = UserManager.User.CompanyID;
                    using (SqlCommand cmd = new SqlCommand("sproc_GetContactCityList", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@companyId", CompanyID);
                        cmd.Parameters.AddWithValue("@StateID", stateId);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                CityModel u = new CityModel();
                                u.CityID = string.IsNullOrEmpty(reader["CityID"].ToString()) ? 0 : Convert.ToInt32(reader["CityID"]);
                                u.CityName = string.IsNullOrWhiteSpace(reader["CityName"].ToString()) ? "" : reader["CityName"].ToString();
                                res.Add(u);
                            }
                        }
                    }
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
                return res;
            }
        }

    }
}