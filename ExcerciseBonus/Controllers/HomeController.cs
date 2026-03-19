using ExcerciseBonus.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExcerciseBonus.Controllers;

public class HomeController : Controller
{
    // GET
    public IActionResult Index()
    {
        Generator generator = new Generator();
        return View(generator);
    }
}