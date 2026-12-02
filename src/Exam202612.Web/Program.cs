using Microsoft.AspNetCore.Http.Features;
using libExam202612.Infrastructure;
using Exam202612.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Регистрируем репозиторий как singleton (данные остаются в памяти до остановки приложения)
builder.Services.AddSingleton<IRepositoryContainer, RepositoryContainer>();

// Регистрируем сервис инициализации данных
builder.Services.AddHostedService<DataInitializerService>();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 20_971_520; // 20 MB
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();