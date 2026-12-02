using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Exam202612.Web.Models;
using libExam202612.Infrastructure;

namespace Exam202612.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var container = HttpContext.RequestServices.GetRequiredService<IRepositoryContainer>();
        var users = await container.Users.GetAllAsync();

        var userViewModels = users.Select(u => new UserViewModel
        {
            LastName = u.LastName,
            FirstName = u.FirstName,
            Patronymic = u.Patronymic,
            Login = u.Login,
            Role = u.Role,
            ImageUrl = GetImageUrlByRole(u.Role)
        }).ToList();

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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

