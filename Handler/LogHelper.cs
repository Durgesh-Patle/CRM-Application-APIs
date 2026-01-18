 

using CylsysCrmApi.DAL;
using CylsysCrmApi.Models;
using Dapper;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
 
namespace CylsysCrmApi.Handler { 

public class LogHelper
{
  private static readonly string constr = ConfigurationManager.AppSettings.Get("DbCon");

  public static ResponseModel InsertInUserLoginLogs(string sessionId, string ipAddress)
  {
    ResponseModel responseModel = new ResponseModel();
    try
    {
      using (SqlConnection sqlConnection1 = new SqlConnection(LogHelper.constr))
      {
        DynamicParameters dynamicParameters1 = new DynamicParameters();
        dynamicParameters1.Add("@EmailID", (object) UserManager.User.EmailID, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@LoginDateTime", (object) UserManager.User.LoginTime, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@SessionID", (object) sessionId, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@IpAddress", (object) ipAddress, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@CompanyID", (object) UserManager.User.CompanyID, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        SqlConnection sqlConnection2 = sqlConnection1;
        DynamicParameters dynamicParameters2 = dynamicParameters1;
        CommandType? nullable1 = new CommandType?(CommandType.StoredProcedure);
        int? nullable2 = new int?();
        CommandType? nullable3 = nullable1;
        SqlMapper.Execute((IDbConnection) sqlConnection2, "sproc_InserttblUserLoginLogs", (object) dynamicParameters2, (IDbTransaction) null, nullable2, nullable3);
        responseModel.Status = true;
      }
    }
    catch (Exception ex)
    {
      Helper.write_log(ex.Message.ToString());
      responseModel.Status = false;
    }
    return responseModel;
  }

  public static ResponseModel InsertInUserPageAccessLog(
    string pageName,
    string sessionId,
    string ipAddress)
  {
    ResponseModel responseModel = new ResponseModel();
    try
    {
      using (SqlConnection sqlConnection1 = new SqlConnection(LogHelper.constr))
      {
        DynamicParameters dynamicParameters1 = new DynamicParameters();
        dynamicParameters1.Add("@EmailID", (object) UserManager.User.EmailID, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@AccessDateTime", (object) DateTime.UtcNow.AddMinutes(330.0), new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@PageName", (object) pageName, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@LoginDateTime", (object) UserManager.User.LoginTime, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@SessionID", (object) sessionId, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@IpAddress", (object) ipAddress, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@CompanyID", (object) UserManager.User.CompanyID, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        SqlConnection sqlConnection2 = sqlConnection1;
        DynamicParameters dynamicParameters2 = dynamicParameters1;
        CommandType? nullable1 = new CommandType?(CommandType.StoredProcedure);
        int? nullable2 = new int?();
        CommandType? nullable3 = nullable1;
        SqlMapper.Execute((IDbConnection) sqlConnection2, "sproc_InserttblUserPageAccessLogs", (object) dynamicParameters2, (IDbTransaction) null, nullable2, nullable3);
        responseModel.Status = true;
      }
    }
    catch (Exception ex)
    {
      Helper.write_log(ex.Message.ToString());
      responseModel.Status = false;
    }
    return responseModel;
  }

  public static ResponseModel UpdateUserLoginLogs()
  {
    ResponseModel responseModel = new ResponseModel();
    try
    {
      using (SqlConnection sqlConnection1 = new SqlConnection(LogHelper.constr))
      {
        DynamicParameters dynamicParameters1 = new DynamicParameters();
        dynamicParameters1.Add("@EmailID", (object) UserManager.User.EmailID, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@LoginDateTime", (object) UserManager.User.LoginTime, new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        dynamicParameters1.Add("@LogoutDateTime", (object) DateTime.UtcNow.AddMinutes(330.0), new DbType?(), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        SqlConnection sqlConnection2 = sqlConnection1;
        DynamicParameters dynamicParameters2 = dynamicParameters1;
        CommandType? nullable1 = new CommandType?(CommandType.StoredProcedure);
        int? nullable2 = new int?();
        CommandType? nullable3 = nullable1;
        SqlMapper.Execute((IDbConnection) sqlConnection2, "sproc_UpdatetblUserLoginLogs", (object) dynamicParameters2, (IDbTransaction) null, nullable2, nullable3);
        responseModel.Status = true;
      }
    }
    catch (Exception ex)
    {
      Helper.write_log(ex.Message.ToString());
      responseModel.Status = false;
    }
    return responseModel;
  }
}
}
