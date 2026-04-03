using System.Text.Json;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Services
{
    public class BaseApiException
    {
        public async Task<(T Data, ApiProblemDetails Problem)> Execute<T>(Func<Task<T>> action)
        {
            try
            {
                var result = await action();
                return (result, null);
            }
            catch (Exception ex)
            {
                //if (!string.IsNullOrEmpty(ex.Response))
                //{
                //    var problem = JsonSerializer.Deserialize<ApiProblemDetails>(
                //        ex.Response,
                //        new JsonSerializerOptions
                //        {
                //            PropertyNameCaseInsensitive = true
                //        });

                //    return (default, problem);
                //}

                return (default, new ApiProblemDetails
                {
                    Title = ex.Message
                });
            }
        }
    }
}
