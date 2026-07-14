using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Supervisor", "Company")]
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
            ViewBag.Areas = await _client.AreaAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrack(TrackDto track)
        {
            ViewBag.Areas = await _client.AreaAllAsync();
            await _client.TrackPOSTAsync(track);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditTrack(int id)
        {
            ViewBag.Areas = await _client.AreaAllAsync();
            var track = await _client.TrackGETAsync(id);
            var updateDto = new UpdateTrackDto
            {
                Id = track.Id,
                StartingAreaLongitude = track.StartingAreaLongitude,
                StartingAreaLatitude = track.StartingAreaLatitude,
                EndingAreaLatitude = track.EndingAreaLatitude,
                EndingAreaLongitude = track.EndingAreaLongitude,
                TotalDistance = track.TotalDistance,
                ExpectedTime = track.ExpectedTime,
                StartingPointId = track.StartingPointId,
                EndingPointId = track.EndingPointId
            };
            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditTrack(UpdateTrackDto track)
        {
            ViewBag.Areas = await _client.AreaAllAsync();
            await _client.TrackPUTAsync(track);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ViewMap(int id)
        {
            var track = await _client.TrackGETAsync(id);
            return View(track);
        }
    }
}
