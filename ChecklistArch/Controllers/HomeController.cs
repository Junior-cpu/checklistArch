using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ChecklistArch.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ILineService _lineService;

        public HomeController(ILogger<HomeController> logger,ILineService lineService)
        {
            _logger = logger;
            _lineService = lineService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        //public IActionResult Lines()
        //{
        //    var lines = _lineService.GetLines();

        //    return View(lines);
        //}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
