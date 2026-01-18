using CylsysCrmApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CylsysCrmApi.DataAcessLayer.IDAL
{
    public interface IDALMeeting
    {
        List<MetingModel> GetResponseByMeetingId(int meetingId);
        ResponseModel SaveResponse(ResponseData model);
    }
}
