using Microsoft.AspNetCore.Mvc;
using VideoGameHub.Models;
using VideoGameHub.Services;


[Route("Videojuego")]

public class VideojuegoController : Controller
{
    private readonly IVideojuegoService _service;
    private readonly IDesarrolladorService _desarrolladorService;
    private readonly IComentarioService _comentarioService;


    public VideojuegoController(
        IVideojuegoService service, IDesarrolladorService desarrolladorService, IComentarioService comentarioService)
    {
        _service = service;
        _desarrolladorService = desarrolladorService;
        _comentarioService = comentarioService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var videojuegos = _service.GetAllVideojuegos();
        return View(videojuegos);
    }


    [HttpGet("crear")]
    public IActionResult Crear()
    {
        var model = _service.ObtenerVideojuegoViewModel();
        return View(model);
    }

    [HttpPost("crear")]
    public IActionResult Crear(VideojuegoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model = _service.ObtenerVideojuegoViewModel();
            return View(model);
        }
        var videojuego = new Videojuego
        {
            Titulo = model.Titulo,
            Precio = model.Precio,
            Genero = model.Genero,
            DesarrolladorId = model.DesarrolladorID,
            Imagen = _service.GuardarImagen(model.Imagen)

        };

        _service.AgregarVideojuego(videojuego);
        return RedirectToAction("Index");
    }

    [HttpGet("editar/{id}")]
    public IActionResult Editar(int id)
    {
        var videojuego= _service.ObtenerPorId(id);
        var modelo = _service.ObtenerVideojuegoViewModel();
       
        modelo.Titulo=videojuego.Titulo;
        modelo.Precio=videojuego.Precio;
        modelo.Genero=videojuego.Genero;
        modelo.DesarrolladorID = videojuego.DesarrolladorId;

        return View(modelo);
    }


    [HttpPost("editar/{id}")]
    public IActionResult Editar(int id, VideojuegoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model = _service.ObtenerVideojuegoViewModel();
            return View(model);
        }

        var videojuego = _service.ObtenerPorId(id);
        if (videojuego == null)
            return NotFound();

        videojuego.Id = id;
        videojuego.Titulo = model.Titulo;
        videojuego.Precio = model.Precio;
        videojuego.Genero = model.Genero;
        videojuego.DesarrolladorId = model.DesarrolladorID;

        if (model.Imagen != null)
        {
            videojuego.Imagen = _service.GuardarImagen(model.Imagen);
        }

        _service.ActualizarVideojuego(videojuego);
        return RedirectToAction("Index");
    }

    [HttpGet("eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
        _service.eliminarVideojuego(id);
        return RedirectToAction("Index");
    }
}









