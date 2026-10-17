using Microsoft.AspNetCore.Mvc;

namespace COMP2139_GBC_TRAVEL.Controllers;

public class GuestController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}