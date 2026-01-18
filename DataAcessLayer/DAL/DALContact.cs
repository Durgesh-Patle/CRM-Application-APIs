using CylsysCrmApi.IDAL;
using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static CylsysCrmApi.Models.ContactModel;

namespace CylsysCrmApi.DAL
{
    public class DALContact : IDALContact
    {
        readonly string constr = ConfigurationManager.AppSettings.Get("DbCon");


        public List<ContactList> GetContactList(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId)
        {
            List<ContactList> lstContact = new List<ContactList>();
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    var cmd = new SqlCommand();
             //       cmd.CommandTimeout = 120;
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length ?? -1);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@companyId", companyId);


                    lstContact = con.Query<ContactList>("EXEC sproc_GetContactList @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId", parameters).ToList();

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
            return lstContact;
        }
    }
}