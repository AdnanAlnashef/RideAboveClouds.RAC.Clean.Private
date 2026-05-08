using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class TrackController : Controller
    {
        private readonly IClient _client;

        public TrackController(IClient client)
        {
            _client = client;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tracks = await _client.TrackAllAsync();
            return View(tracks);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTrack(int id)
        {
            await _client.TrackDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateTrack()
        {
            return View();
        }
    }
}
