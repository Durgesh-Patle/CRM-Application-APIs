using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CylsysCrmApi.Models
{
    public class MetingModel
    {
        public int ResponseID { get; set; }
        public int MeetingID { get; set; }
        public int CustomerBehaviorRating { get; set; }
        public int RequirementID { get; set; }
        public string RequirementName { get; set; }
        public string WhatWasWanted { get; set; }
        public string Remark { get; set; }
        public string MeetingStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public int CompanyID { get; set; }
        public string EmailID { get; set; }
    }


    //public class ResponseData
    //{
    //    public int MeetingID { get; set; }
    //    public string Requirement { get; set; }
    //    public string WhatWasWanted { get; set; }
    //    public string Remark { get; set; }
    //    public string Meetingstatus { get; set; }
    //    public int CustomerBehaviour { get; set; }
    //}

    public class ResponseData
    {

        public int MeetingID { get; set; }
        // public string MeetingFeedback { get; set; }

        public string Requirement { get; set; }

        public string RequirementName { get; set; }
        //Requirement

        public string WhatWasWanted { get; set; }

        public string Remark { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public string MeetingTitle { get; set; }
        public string Meetingstatus { get; set; }

        public int CustomerBehaviour { get; set; }

        public List<int> WhatWasWantedIDs { get; set; }
    }


    public class WhatWasWantedItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

}