using Microsoft.AspNetCore.Mvc;

namespace COMP2139_GBC_TRAVEL.Areas.Admin.Controllers;

[Area("Admin")]
[Route("[area]/[controller]/[action]")]
public class HomeController: Controller
{
    public IActionResult Index()
    {
        return View();
    }
    
}