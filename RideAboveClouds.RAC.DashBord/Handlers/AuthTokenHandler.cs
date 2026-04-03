using System.Net.Http.Headers;
using RideAboveClouds.RAC.DashBord.Helpers;

namespace RideAboveClouds.RAC.DashBord.Handlers
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly TokenHelper _tokenHelper;

        public AuthTokenHandler(TokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _tokenHelper.GetToken();

            if(!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
