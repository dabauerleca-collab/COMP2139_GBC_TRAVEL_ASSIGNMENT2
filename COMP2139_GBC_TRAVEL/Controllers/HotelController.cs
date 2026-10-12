using Microsoft.AspNetCore.Mvc;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class HotelController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}