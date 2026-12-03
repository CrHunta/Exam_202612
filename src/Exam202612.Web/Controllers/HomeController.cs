using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Exam202612.Web.Models;
using libExam202612.Infrastructure;
using Microsoft.AspNetCore.Hosting;

namespace Exam202612.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IWebHostEnvironment _env;

    public HomeController(ILogger<HomeController> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        // Напишите свою реализацию для этого метода.

        return View(userViewModels);
    }

    private string? GetImageUrlByRole(string role)
    {
        return role switch
        {
            "Администратор" => "images/user_mod.png",
            "Менеджер" => "images/users.png",
            _ => "images/user.png"
        };
    }

    public async Task<IActionResult> Upload()
    {
        return View(new UploadViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Upload(UploadViewModel model)
    {
        // Напишите свою реализацию для этого метода.

        return View(model);
    }

    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

