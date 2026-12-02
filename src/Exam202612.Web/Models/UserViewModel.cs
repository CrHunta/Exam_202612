namespace Exam202612.Web.Models;

public class UserViewModel
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string Patronymic { get; set; } = "";
    public string Login { get; set; } = "";
    public string Role { get; set; } = "";

    public string FullName => $"{LastName} {FirstName} {Patronymic}";

    public string? ImageUrl { get; set; }
}
