using CylsysCrmApi.Models;

namespace Crm_Api_.DataAcessLayer.IDAL
{
    public interface IDALLogin
    {
        LoginModel.LoginDetailModel ValidateUser(string EmailID, string Password, int deviceid);

        ResponseModel SaveLoginDetails(string token, string EmailID, int deviceid);
    }
}
