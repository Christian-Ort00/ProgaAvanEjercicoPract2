using Microsoft.AspNetCore.Mvc;
using VideoGameHub.Models;
using VideoGameHub.Services;

namespace VideoGameHub.Controllers
{
    [Route("Comentario")]
    public class ComentarioController : Controller
    {
        private readonly IComentarioService _service;

        public ComentarioController(IComentarioService service)
        {
            _service = service;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var comentarios = _service.GetAllComentarios();
            return View(comentarios);
        }

        [HttpGet("crear")]
        public IActionResult Crear()
        {
            
            var model = _service.ObtenerComentarioViewModel();
            return View(model);
        }


        [HttpPost("crear")]
        public IActionResult Crear(ComentarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var comentario = new Comentario
            {
                TextoComentario = model.TextoComentario,
                Valoracion = model.Valoracion,
                VideoJuegoId = model.VideoJuegoId
            };

            _service.AddComentario(comentario);
            return RedirectToAction("Index");
        }
    }
}
