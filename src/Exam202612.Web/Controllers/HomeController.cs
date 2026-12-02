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

    public async Task<IActionResult> Upload()
    {
        return View(new UploadViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Upload(UploadViewModel model)
    {
        if (model.File == null || model.File.Length == 0)
        {
            model.Message = "Файл не выбран.";
            return View(model);
        }

        var ext = Path.GetExtension(model.File.FileName).ToLowerInvariant();
        if (ext != ".csv")
        {
            model.Message = "Разрешены только CSV-файлы.";
            return View(model);
        }

        var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsPath);

        var filePath = Path.Combine(uploadsPath, "Users_import.csv");

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await model.File.CopyToAsync(stream);
        }

        try
        {
            var container = HttpContext.RequestServices.GetRequiredService<IRepositoryContainer>();
            await container.ImportDataAsync(uploadsPath);
            model.Message = "Данные успешно обновлены.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при импорте данных.");
            model.Message = $"Ошибка импорта: {ex.Message}";
        }

        return View(model);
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

