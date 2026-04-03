using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class BaseController : Controller
    {
        protected IActionResult HandleError(ApiProblemDetails problem)
        {
            var message = problem?.Title
                       ?? problem?.Detail
                       ?? "Unexpected tread";

            ModelState.AddModelError(string.Empty, message);

            if (problem?.Errors != null)
            {
                foreach (var error in problem.Errors)
                {
                    foreach (var msg in error.Value)
                    {
                        ModelState.AddModelError(error.Key, msg);
                    }
                }
            }

            return View();
        }
    }
}
