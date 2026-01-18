using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CylsysCrmApi.Models
{

    public class ReportsModel
    {
        public class ReportNameModel
        {
            public int ReportID { get; set; }

            public string ReportName { get; set; }

            public string Description { get; set; }

            public string Widgets { get; set; }
        }

        public class LeadReportModel
        {
            public int LeadID { get; set; }

            public string LeadName { get; set; }

            public string AddedDate { get; set; }

            public string LeadMobile { get; set; }

            public string LeadEmail { get; set; }

            public string LeadVerticle { get; set; }
            public int LeadVerticleId { get; set; }

            public string LeadSource { get; set; }
            public int LeadSourceId { get; set; }

            public string LeadActionName { get; set; }
            public int LeadActionId { get; set; }

            public string LeadStageName { get; set; }
            public int LeadStageId { get; set; }

            public string LeadMailActionName { get; set; }
            public int LeadMailActionId { get; set; }

            public string CreatedBy { get; set; }

            public string BdmName { get; set; }
            public int BdmId { get; set; }

            public string LinkedinProfile { get; set; }

            public string CompanyName { get; set; }

            public string CompanySector { get; set; }

            public string CompanyHeadOffice { get; set; }

            public string CompanyEmployeeSize { get; set; }

            public string CompanyRevenue { get; set; }

            public string CompanyWebsiteUrl { get; set; }

            public string CompanyWorksIn { get; set; }

            public string Designation { get; set; }

            public string Location { get; set; }

            public string Country { get; set; }

            public string State { get; set; }

            public string City { get; set; }

            public string ClientDob { get; set; }

            public string TalkRegarding { get; set; }

            public string Remark { get; set; }

            public string NameReferenceBy { get; set; }

            public string MobileReferenceBy { get; set; }

            public string EmailReferenceBy { get; set; }

            public string DesignationReferenceBy { get; set; }

            public string LocationReferenceBy { get; set; }

            public string Date { get; set; }

            public string Time { get; set; }

            public int? total_records { get; set; }
        }

        public class EmailAnalytics
        {
            public string FullText { get; set; }

            public string PropID { get; set; }

            public string UserAction { get; set; }

            public string EmailID { get; set; }

            public string LeadID { get; set; }

            public string OpenDate { get; set; }

            public string Createdon { get; set; }

            public long TrackID { get; set; }

            public int total_records { get; set; }
        }

        public class EmailLog
        {
            public int email_log_id { get; set; }

            public int compnay_id { get; set; }

            public int rule_id { get; set; }

            public int total_records { get; set; }

            public int lead_id { get; set; }

            public string lead_name { get; set; }

            public string lead_email { get; set; }

            public int template_id { get; set; }

            public string email_subject { get; set; }

            public int lead_mail_action_id { get; set; }

            public int new_mail_action_id { get; set; }

            public string mail_sending_time { get; set; }

            public string mail_box { get; set; }

            public string mail_box_bcc { get; set; }

            public string mail_box_cc { get; set; }

            public string created_date { get; set; }

            public string user_action { get; set; }
        }

        public class LoginLogsModel
        {
            public int ID { get; set; }

            public string UserName { get; set; }

            public string EmailID { get; set; }

            public string LoginTime { get; set; }

            public string LogoutTime { get; set; }

            public string SessionId { get; set; }

            public string IpAddress { get; set; }

            public int total_records { get; set; }
        }

        public class UserPageAccessLogsModel
        {
            public int ID { get; set; }

            public string UserName { get; set; }

            public string EmailID { get; set; }

            public string AccessTime { get; set; }

            public string PageName { get; set; }
            public int PageId { get; set; }

            public string LoginTime { get; set; }

            public string SessionId { get; set; }

            public string IpAddress { get; set; }

            public int total_records { get; set; }
        }

        public class DealReportModel
        {
            public int? DealID { get; set; }
            public string DealName { get; set; }
            public string DealAddedDate { get; set; }
            public string ClientName { get; set; }
            public int ClientID { get; set; }
            public int? ClientPOC { get; set; }
            public string ClientPOCName { get; set; }

            public string DealAction { get; set; }
            public int DealActionId { get; set; }

            public string CreatedBy { get; set; }
            public int BdmId { get; set; }
            public string StartDate { get; set; }
            public string ClosingDate { get; set; }

            public string Vertical { get; set; }
            public string Business { get; set; }
            public string AssignedProjectManager { get; set; }
            public string LeadAccountManager { get; set; }
            public string Amount { get; set; }

            public string Currency { get; set; }

            public string DealInformation { get; set; }

            public int? total_records { get; set; }

            public string BusinessCount { get; set; }
        }

        public class PartnersReportModel
        {
            public int? LeadID { get; set; }

            public string LeadName { get; set; }

            public string LeadAddedDate { get; set; }

            public string LeadMobile { get; set; }

            public string LeadEmail { get; set; }

            public string LeadVertical { get; set; }

            public string LeadSource { get; set; }

            public string LeadAction { get; set; }
            public int LeadActionId { get; set; }

            public string LeadStage { get; set; }
            public int LeadStageId { get; set; }

            public string MailAction { get; set; }
            public int MailActionId { get; set; }

            public string CreatedBy { get; set; }
            public int BdmId { get; set; }

            public string BdmName { get; set; }

            public string LinkedinProfile { get; set; }

            public string CompanyName { get; set; }

            public string CompanySector { get; set; }

            public string CompanyHeadOfficeLocation { get; set; }

            public string CompanyEmployeeSize { get; set; }

            public string CompanyRevenue { get; set; }

            public string CompanyWebsiteURL { get; set; }

            public string CompanyWorksIn { get; set; }

            public string Designation { get; set; }

            public string Location { get; set; }

            public string Country { get; set; }

            public string State { get; set; }

            public string City { get; set; }

            public string ClientDob { get; set; }

            public string CommentsRemark { get; set; }

            public int? total_records { get; set; }
        }

        public class DropDownMasterModel
        {
            public int ID { get; set; }

            public int CategoryID { get; set; }

            public string Name { get; set; }

            public string CategoryName { get; set; }

            public bool IsDefault { get; set; }

            public bool IsActive { get; set; }
        }

        public class UserDetailModel
        {
            public int UserID { get; set; }

            public string UserName { get; set; }

            public string EmailID { get; set; }

            public string MobileNo { get; set; }

            public int RoleID { get; set; }

            public string Password { get; set; }

            public int ReportingManager { get; set; }

            public bool IsActive { get; set; }

            public string RoleName { get; set; }

            public int PhotoURL_GoogleID { get; set; }

            public string PhotoURL { get; set; }
        }

        public class LeadDataModel
        {
            public int LeadID { get; set; }

            public string LeadData { get; set; }

            public int? LeadActionID { get; set; }

            public int? LeadMailActionID { get; set; }

            public int? LeadStageID { get; set; }

            public string LeadActionName { get; set; }

            public string LeadStageName { get; set; }

            public string LeadMailActionName { get; set; }

            public int CompanyID { get; set; }

            public int CompanyUserID { get; set; }

            public string AddedDate { get; set; }

            public string LeadName { get; set; }

            public string LeadEmail { get; set; }

            public string LeadMobile { get; set; }

            public int LeadVerticle { get; set; }

            public int LeadSource { get; set; }

            public string EmailSearch { get; set; }

            public string LeadNameSearch { get; set; }

            public string LeadActionSearch { get; set; }

            public string LeadVerticleName { get; set; }

            public string LeadSourceName { get; set; }

            public string UserName { get; set; }

            public int SkipRecord { get; set; }

            public int PageSize { get; set; }

            public string SortColumn { get; set; }

            public string SortOrder { get; set; }

            public string SearchText { get; set; }

            public string CompanySector { get; set; }
        }

        public class DealDataModel
        {
            public int DealID { get; set; }

            public string DealData { get; set; }

            public int ClientID { get; set; }

            public int ClientPOCID { get; set; }

            public int? DealActionID { get; set; }

            public string DealActionName { get; set; }

            public string ClientName { get; set; }

            public string ClientPOCName { get; set; }

            public string DealName { get; set; }

            public int CompanyID { get; set; }

            public int CompanyUserID { get; set; }

            public string AddedDate { get; set; }

            public string UserName { get; set; }

            public string Business { get; set; }
        }

        public class ContactReportList
        {
            public int ContactId { get; set; }

            public string FullName { get; set; }

            public string DateOfBirth { get; set; }

            public string EmailId { get; set; }

            public bool EmailStatus { get; set; }

            public string ContactNumber { get; set; }

            public bool ContactStatus { get; set; }

            public string CompanyName { get; set; }

            public string Designation { get; set; }
            public int DesignationId { get; set; }

            public string EmploymentType { get; set; }
            public int EmploymentTypeId { get; set; }

            public string Employees { get; set; }

            public string Website { get; set; }

            public string IndustryType { get; set; }
            public int IndustryTypeId { get; set; }

            public float AnnualRevenue { get; set; }

            public string Country { get; set; }

            public string State { get; set; }

            public string City { get; set; }

            public string PostalCode { get; set; }

            public string Address { get; set; }

            public string SocialAccount { get; set; }
            public int SocialAccountId { get; set; }

            public string SocialAccountURL { get; set; }

            public string SocialAccountStatus { get; set; }

            public string CreatedBy { get; set; }
            public int BdmId { get; set; }

            public int total_records { get; set; }
        }

        public class ContactListModel
        {
            public int ID { get; set; }

            public string Name { get; set; }
        }

        public class LeadStagewiseReportModel
        {
            public int total_records { get; set; }

            public string CreatedBy { get; set; }

            public int AwardedLeads { get; set; }

            public int LeadLoss { get; set; }

            public int Negotiations { get; set; }

            public int New { get; set; }

            public int Others { get; set; }

            public int Proposals { get; set; }

            public int Prospect { get; set; }
        }

        public class AgentDealStagewiseReportModel
        {
            public int total_records { get; set; }

            public string CreatedBy { get; set; }

            public int BudgetLow { get; set; }

            public int DealAwarded { get; set; }
            public int DealLost { get; set; }

            public int Progress { get; set; }

            public int ProjectComplete { get; set; }
        }

        public class AgentAllChannelsNOReportModel
        {
            public int total_records { get; set; }

            public string Name { get; set; }

            public int TotalContact { get; set; }

            public int TotalLead { get; set; }

            public int TotalDeal { get; set; }

            public int TotalPartner { get; set; }

            public int TotalClient { get; set; }
            public int TotalMeeting { get; set; }

            public int TotalClientPOC { get; set; }

            public int Total { get; set; }
        }

        //External App model
        public class TokenValidationResult
        {
            public string StatusMessage { get; set; }
            public int? TokenId { get; set; }
            public string AppName { get; set; }
            public string ModuleName { get; set; }
            public string TokenValue { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public DateTime? CreatedDate { get; set; }
            public DateTime? ModifiedDate { get; set; }
            public int? CreatedBy { get; set; }
            public int? Role { get; set; }
            public int? Company_Id { get; set; }
        }

        public class BDMDropDownModel
        {
            public int ID { get; set; }
            public string Name { get; set; }

        }

        public class GetMeetingModel
        {
            public int MeetingID { get; set; }
            public string Name { get; set; }
            public string MeetingTitle { get; set; }
            public string CreaterEmailID { get; set; }
            public string CreaterPhoneNumbers { get; set; }
            public DateTime StartTime { get; set; }
            public string MeetingLocation { get; set; }
            public string EndTime { get; set; }
            public string MeetingOfflineLocation { get; set; }
            //public string selectedtypename { get; set; }
            public int CompanyID { get; set; }
            public int CompanyUserID { get; set; }
            public DateTime AddedDate { get; set; }
            public DateTime? LastUpdatedDate { get; set; }
            public string MeetingStatus { get; set; }
            public int? CompanyRating { get; set; }
            public int? CustomerBehaviourRating { get; set; }
            public int? DealClosureRating { get; set; }
            public string SelectedType { get; set; }
            public int? SelectedTypeId { get; set; }
            public string selectedtypename { get; set; }
            public string MeetingPlatform { get; set; }
            public string MeetingURL { get; set; }
            public int? Duration { get; set; }
            public string MeetingType { get; set; }
            public string ResponseStatus { get; set; }
            public int total_records { get; set; }

        }

        public class LeadActivityModel
        {
            public int ID { get; set; }
            public int ActivityID { get; set; }
            public int LeadID { get; set; }
            public string Comment { get; set; }
            public int? LeadActionID { get; set; }
            public string ActivityName { get; set; }

            // Related Lead Data
            public string LeadName { get; set; }
            public DateTime? AddedDate { get; set; }
            public string LeadActionName { get; set; }
            public string LeadData { get; set; }

            // Related User Data
            public string UserName { get; set; }
            public int total_records { get; set; }
        }

        public class SaveExportDetailsModel
        {
            public int Id { get; set; }

            public string ExportedBy { get; set; }

            public DateTime? ExportedOn { get; set; }

            public string ReportName { get; set; }

            public int RecordCount { get; set; }

            public int CompanyId { get; set; }

            public int CompanyUserId { get; set; }
            public int total_records { get; set; }

        }

        public class CountryModel
        {
            public int CountryID { get; set; }
            public string CountryName { get; set; }
        }

        public class StateModel
        {
            public int StateID { get; set; }
            public string StateName { get; set; }
        }

        public class CityModel
        {
            public int CityID { get; set; }
            public string CityName { get; set; }
        }
    }
}
