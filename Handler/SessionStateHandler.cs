using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace CylsysCrmApi.Handler
{
    public class SessionStateHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpContext.Current.SetSessionStateBehavior(SessionStateBehavior.Required);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}