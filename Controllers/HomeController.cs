using Microsoft.AspNetCore.Mvc;
using EntryLoggerApp.Models;
using EntryLoggerApp.Services;

namespace EntryLoggerApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public HomeController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            var entry = new EntryLog
            {
                Date = DateTime.Now.ToString("yyyy-MM-dd"),
                Time = DateTime.Now.ToString("HH:mm:ss"),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            await _mongoDbService.AddEntryAsync(entry);

            return View();
        }

        public async Task<IActionResult> Privacy()
        {
            var latestEntry = await _mongoDbService.GetLatestEntryAsync();
            return View(latestEntry);
        }
    }
}