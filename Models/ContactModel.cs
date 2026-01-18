using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CylsysCrmApi.Models
{
    public class ContactModel
    {
        public class ContactList
        {
            public int ContactId { get; set; }
            public string FullName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string EmailId { get; set; }
            public bool EmailStatus { get; set; }
            public string ContactNumber { get; set; }
            public bool ContactStatus { get; set; }
            public string CompanyName { get; set; }
            public string Designation { get; set; }
            public string EmploymentType { get; set; }
            public string Employees { get; set; }
            public string Website { get; set; }
            public string IndustryType { get; set; }
            public float AnnualRevenue { get; set; }
            public string Country { get; set; }
            public string State { get; set; }
            public string City { get; set; }
            public string PostalCode { get; set; }
            public string Address { get; set; }
            public string SocialAccount { get; set; }
            public string SocialAccountURL { get; set; }
            public string SocialAccountStatus { get; set; }

            public string CreatedBy { get; set; }

            public int total_records { get; set; }
        }
    }
}