using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Services.Layout
{
    public interface ILayoutUserService
    {
        Task<LayoutUserViewModel> GetCurrentUserAsync();
    }
}
