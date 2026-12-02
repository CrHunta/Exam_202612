namespace libExam202612.Models;

public class User
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Patronymic { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    // Свойство для полного имени
    public string FullName => $"{LastName} {FirstName} {Patronymic}";
}
