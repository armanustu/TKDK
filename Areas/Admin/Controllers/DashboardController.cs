
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "Read")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
