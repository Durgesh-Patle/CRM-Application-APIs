using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static CylsysCrmApi.Models.ReportsModel;

namespace CylsysCrmApi.IDAL
{
    public interface IDALReports
    {
        List<ReportNameModel> GetReportsName();
        List<EmailLog> getAction();
        List<UserPageAccessLogsModel> getPage();
        List<DropDownMasterModel> GetDropDownList(string CategoryID);
        List<UserDetailModel> GetUserList(string token, string appname);
        List<DealReportModel> getClient();
        List<LeadDataModel> getCompanySector();
        List<DealDataModel> getDealType();
        List<ContactListModel> getStatusList();
        List<ContactListModel> getDesignationList();
        List<ContactListModel> getEmploymentTypeList();
        List<ContactListModel> getGetIndustryTypeList();
        List<LeadReportModel> GetLeadsFromDb(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
                                                    string emailIdSearch, string leadIdSearch, string BdmSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter,
                                                    string lead_verticle, string country, string state, string city);
        List<EmailLog> GetEmailLogList(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string leadNameSearch, string leadEmailSearch);

        List<EmailAnalytics> GetEmailAnalytics(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userActionSearch, string emailIdSearch, string leadIdSearch);
        List<LoginLogsModel> GetLoginLogs(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string userNameSearch, string userEmailSearch);
        List<UserPageAccessLogsModel> GetPageAccessLogs(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string emailIdSearch, string page_Id);
        List<DealReportModel> GetDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection,
           int companyId, DateTime? fromDate, DateTime? toDate,
           string dealIdSearch, string dealNameSearch, string clientNameSearch, string BdmSearch, string dealActionFilter);
        List<PartnersReportModel> GetPartners(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
            int? leadIdSearch, string leadNameSearch, string leadStageFilter, string leadActionFilter, string leadMailActionFilter, string BdmSearch, string country, string state, string city);
        List<DealReportModel> GetKeyAccount(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch);

        List<DealReportModel> GetLostDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch);
        List<LeadReportModel> GetTodayLeads(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch);
        List<LeadReportModel> GetLeadsBySource(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string leadSource);
        List<LeadReportModel> GetLeadsByIndustry(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string companySector);

        List<LeadReportModel> GetLeadsByOwnerShip(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch);
        List<DealReportModel> GetDealsByType(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, string business);
        List<ContactReportList> GetContactReports(int? start, int? length, string searchText, string sortColumn, string sortDirection,
         int companyId, DateTime? fromDate, DateTime? toDate,
         string email, string number, string status, string designation, string employmentType, string industryType, string BdmSearch, string country, string state, string city);
        List<LeadStagewiseReportModel> GetAgentLeadStagewiseReportsApp(
            int companyId,
            DateTime? fromDate,
            DateTime? toDate,
            int? start,
            int? length,
            string searchText,
            string sortDirection
        );

        List<LeadStagewiseReportModel> GetAgentLeadStagewiseReports(int companyId, DateTime? fromDate, DateTime? toDate);
        List<AgentDealStagewiseReportModel> GetAgentDealStagewiseReports(int companyId, DateTime? fromDate, DateTime? toDate);
        List<AgentDealStagewiseReportModel> GetAgentDealStagewiseReportsApp(int companyId, DateTime? fromDate, DateTime? toDate, int startIndex = 0, int pageSize = 10, string searchText = null, string sortColumn = "CreatedBy", string sortDirection = "ASC");
        List<AgentAllChannelsNOReportModel> GetAgentChannelwiseReports(int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch);

        List<AgentAllChannelsNOReportModel> GetAgentChannelwiseReportsApp(int companyId, DateTime? fromDate, DateTime? toDate, string BdmSearch, int startIndex = 0, int pageSize = 10, string searchText = null, string sortColumn = "Name", string sortDirection = "ASC");


        List<BDMDropDownModel> GetBdmName(string token, string appname);

        //List<GetMeetingModel> GetMeetingReports(int companyId, string MeetingStatus, string MeetingLocation, DateTime? Date);

        List<GetMeetingModel> GetMeetingReports(int companyId,DateTime? fromDate = null,DateTime? toDate = null,string meetingLocation = null,string meetingStatus = null,int startIndex = 0,int pageSize = 10,string searchText = null,string sortColumn = "MeetingID",string sortDirection = "DESC");

        List<LeadActivityModel> GetActivityListReports(int companyId, int? leadId = null, int? leadActionId = null, int? activityId = null, DateTime? createdDate = null, int startIndex = 0, int pageSize = -1, string searchText = null, string sortColumn = null, string sortDirection = "ASC");

        List<SaveExportDetailsModel> GetExportLogsListReports(int companyId, DateTime? fromDate = null, DateTime? toDate = null, int startIndex = 0, int pageSize = -1, string searchText = null, string sortColumn = "ExportedOn", string sortDirection = "ASC");

        List<CountryModel> getGetCountryList();
        List<StateModel> getGetStateList(int? countryId);
        List<CityModel> getGetCityList(int? stateId);

    }
}