using Microsoft.AspNetCore.Mvc;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class FlightsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}