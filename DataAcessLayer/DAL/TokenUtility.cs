using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace CylsysCrmApi.DAL
{
    public class TokenUtility
    {
        private const string AllowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private static readonly Dictionary<string, string> ApiTokens = new Dictionary<string, string>
    {
    
        { "GetLeads",        "546564575C4E6CB77809A94AFA9FGHFGHFGHFGYTUTR" },
        { "GetEmailLogList",   "097878675334657767AWERGFHGYHJHSWERETGH57666" },
        { "GetEmailAnalytics", "FDGFHFGJH7567457HGJGJ567865856HGJHBJ678568J" },
        { "GetLoginLogs",           "GFGHYTYGHU567567HGJGHVB7U686UYHJ67867854545" },
        { "GetPageAccessLogs",      "567FGHGJ6LKSDFFDFTG56SDRSFCVGBVNMJMLYIU6754" },
        { "GetDeals",               "GHJGHR675SFNBKJKFHRT4563WESDSFVHBVBKUJ675G6" },
        { "GetPartners",            "53FGHFJH6LOOKJDGF536356SSE45977SRGBJJYGTYU5" },
        { "GetKeyAccount",          "GJHDSFMU456832MVZS49853QAALMFDZS894534MMRS5" },
        { "GetLostDeals",           "RTSD57468B6BNY555NO8BMN56MBSOM6B586SM56S585" },
        { "GetTodayLeads",          "DXZ4549009JRFGT4546TGF509453JTFRT6546T0GF55" },
        { "GetLeadsBySource",          "45TRTI45FSE5I409MHBR656IH5RED60MDRG5FD6456S" },
        { "GetLeadsByIndustry",        "43JTDR56S4E6TY6J5KY5J46Y54Y65YSD565S5SY7565" },
        { "GetLeadsByOwnerShip",       "6UTF56S455TH68JM687TDE87J757HGHJ89675RTYY66" }
        // Add other API tokens here
    };

        public static string GenerateRandomToken(int length)
        {
            byte[] randomBytes = new byte[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
            }

            StringBuilder tokenBuilder = new StringBuilder(length);
            foreach (byte b in randomBytes)
            {
                tokenBuilder.Append(AllowedChars[b % AllowedChars.Length]);
            }

            return tokenBuilder.ToString();
        }

        public static bool ValidateToken(string apiName, string token)
        {
            return ApiTokens.ContainsKey(apiName) && ApiTokens[apiName] == token;
        }

        public class ErrorResponse
        {
            public int Code { get; set; }
            public string Message { get; set; }
        }
    }
}