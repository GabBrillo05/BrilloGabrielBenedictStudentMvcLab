using Microsoft.AspNetCore.Mvc;

namespace StudentMvcLab.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
