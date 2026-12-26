using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;

namespace TKDK.Controllers
{
    public class IlKoordinatorlukleriController : Controller
    {
        private readonly IIlKoordinatorluguService _service;

        public IlKoordinatorlukleriController(
            IIlKoordinatorluguService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var kordinatorlukler = _service.GetAll();

            return View(kordinatorlukler);
        }
    }
}
