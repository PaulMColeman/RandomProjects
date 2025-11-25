using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace FacilityStatsApp.Helpers
{
    public class ApiKeyAuthAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var authHeader = actionContext.Request.Headers.Authorization;

            if (authHeader == null || authHeader.Scheme != "Bearer")
            {
                HandleUnauthorized(actionContext, "Missing or invalid Authorization header");
                return;
            }

            string providedApiKey = authHeader.Parameter;
            string configuredApiKey = ConfigurationManager.AppSettings["ApiKey"];

            if (string.IsNullOrEmpty(configuredApiKey))
            {
                HandleUnauthorized(actionContext, "API Key not configured on server");
                return;
            }

            if (providedApiKey != configuredApiKey)
            {
                HandleUnauthorized(actionContext, "Invalid API Key");
                return;
            }

            // Authentication successful
        }

        private void HandleUnauthorized(HttpActionContext actionContext, string message)
        {
            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                new { Success = false, Message = message }
            );
        }
    }
}
