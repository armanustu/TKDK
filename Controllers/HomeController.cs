using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TKDK.Business.Interfaces;
using TKDK.DataAccess.Context;
using TKDK.Models;

namespace TKDK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TKDKDbContext _context;
        private readonly IDuyuruService _duyuruService;
        public HomeController(ILogger<HomeController> logger, TKDKDbContext context, IDuyuruService duyuruService)
        {
            _logger = logger;
            _context = context;
            _duyuruService = duyuruService;
        }


        public IActionResult Index()
        {
            var duyurular = _duyuruService.GetAll();

            return View(duyurular);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}