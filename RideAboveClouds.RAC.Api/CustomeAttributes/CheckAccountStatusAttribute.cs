using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RideAboveClouds.RAC.Application.Contracts.Identity;

public class CheckAccountStatusAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var userServiceIdentity = context.HttpContext.RequestServices
            .GetRequiredService<IUserServiceIdentity>();

        var userId = userServiceIdentity.UserId;

        if (userId is not null)
        {
            var isBanned = await userServiceIdentity.GetBannedStatus(userId);

            if (isBanned)
            {
                context.Result = new ObjectResult(new
                {
                    Message = "User is banned",
                    Code = "USER_BANNED"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            var isActive = await userServiceIdentity.GetIsActiveStatus(userId);

            if (!isActive)
            {
                context.Result = new ObjectResult(new
                {
                    Message = "User account is not active",
                    Code = "USER_NOT_ACTIVE"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }
        }
    }
}