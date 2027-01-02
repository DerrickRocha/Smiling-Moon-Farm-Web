using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmilingMoonFarmWeb.Models;
using SmilingMoonFarmWeb.ViewModels;

namespace SmilingMoonFarmWeb.Controllers;

public class ContactController: Controller
{
    public IActionResult Index()
    {
        var model = new ContactFormViewModel();
        return View(model);
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
