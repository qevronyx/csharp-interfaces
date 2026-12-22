using System.Text;
using Task5;

Console.OutputEncoding = Encoding.UTF8;

string[] passwords = ["Qwerty123", "qwerty123", "Qw1"];
foreach (string password in passwords)
{
    PrintResult($"Пароль \"{password}\"", new PasswordValidator(password));
}

string[] emails = ["user@example.com", "user.example.com", "user@example", "user..name@example.com"];
foreach (string email in emails)
{
    PrintResult($"Пошта \"{email}\"", new EmailValidator(email));
}

static void PrintResult(string title, IValidator validator)
{
    Console.WriteLine($"{title}: {(validator.Validate() ? "коректно" : "некоректно")}");
}
