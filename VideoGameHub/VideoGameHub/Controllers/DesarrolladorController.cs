using Microsoft.AspNetCore.Mvc;
using VideoGameHub.Models;
using VideoGameHub.Services;

namespace VideoGameHub.Controllers
{
    [Route("Desarrollador")]
    public class DesarrolladorController : Controller
    {
        private readonly IDesarrolladorService _service;

        public DesarrolladorController(IDesarrolladorService service)
        {
            _service = service;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var desarrolladores = _service.GetAllDesarrolladores();
            return View(desarrolladores);
        }


        [HttpGet("crear")]
        public IActionResult Crear()
        {
            return View();
        }


        [HttpPost("crear")]
        public IActionResult Crear(Desarrollador model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!_service.AddDesarrollador(model))
            {
                ModelState.AddModelError("", "No se pudo agregar el desarrollador.");
                return View(model);
            }
            return RedirectToAction("Index");


        }

    }
}
