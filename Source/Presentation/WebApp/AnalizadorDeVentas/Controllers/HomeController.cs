using Microsoft.AspNetCore.Mvc;

namespace AnalizadorDeVentas.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}