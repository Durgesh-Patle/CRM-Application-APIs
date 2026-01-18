 
using CylsysCrmApi.Models;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
 
namespace CylsysCrmApi.Handler { 

public class ReadHeader : ActionFilterAttribute
{
  private LoginDetails loginDetails = new LoginDetails();
  private LoginDetails loginDetailsNew = new LoginDetails();
  private ResponseModel response = new ResponseModel();

  public virtual void OnActionExecuting(HttpActionContext actionContext)
  {
    HeadersKeyDetails headersKeyDetails = new HeadersKeyDetails();
    headersKeyDetails.jwtToken = HttpContext.Current.Request.Headers["jwtToken"];
    headersKeyDetails.empCode = HttpContext.Current.Request.Headers["empCode"];
    headersKeyDetails.deviceId = HttpContext.Current.Request.Headers["deviceId"];
        if (!string.IsNullOrEmpty(headersKeyDetails.jwtToken) || !string.IsNullOrEmpty(headersKeyDetails.empCode) || !string.IsNullOrEmpty(headersKeyDetails.deviceId))
        {
              if (this.loginDetails.id > 0)
              {
                if (!this.loginDetailsNew.is_active)
                {
                        // comment by anisha 
                        // actionContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(actionContext.Request, HttpStatusCode.Unauthorized, "Error occured while executing");
                        actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Error occurred while executing");

                                if (actionContext.Response != null)
                    actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
                    {
                      Content = (HttpContent) new StringContent("Unauthorized access.")
                    };
                }
              }
              else
              {
                    // comment by anisha 
                //actionContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(actionContext.Request, HttpStatusCode.Unauthorized, "Error occured while executing");
                  actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Error occurred while executing");

                    if (actionContext.Response != null)
                  actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
                  {
                    Content = (HttpContent) new StringContent("Unauthorized Access.")
                  };
              }
        }
        base.OnActionExecuting(actionContext);
  }

  public virtual void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
  {
    base.OnActionExecuted(actionExecutedContext);
  }
}
}
