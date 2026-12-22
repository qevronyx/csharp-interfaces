using System.Text.RegularExpressions;

namespace Task5;

public class EmailValidator : IValidator
{
    private const string Pattern = @"^[A-Za-z0-9_%+-]+(\.[A-Za-z0-9_%+-]+)*@([A-Za-z0-9-]+\.)+[A-Za-z]{2,}\z";

    private readonly string _email;

    public EmailValidator(string email)
    {
        _email = email;
    }

    public bool Validate() => Regex.IsMatch(_email, Pattern);
}
