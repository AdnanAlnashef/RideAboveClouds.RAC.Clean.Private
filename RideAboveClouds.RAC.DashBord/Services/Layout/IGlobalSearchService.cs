using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Services.Layout
{
    public interface IGlobalSearchService
    {
        Task<IReadOnlyList<GlobalSearchItemViewModel>> SearchAsync(string query, string role);
    }
}
