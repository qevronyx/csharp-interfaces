namespace Task5;

public class PasswordValidator : IValidator
{
    private const int MinLength = 8;

    private readonly string _password;

    public PasswordValidator(string password)
    {
        _password = password;
    }

    public bool Validate() =>
        _password.Length >= MinLength
        && _password.Any(char.IsUpper)
        && _password.Any(char.IsLower)
        && _password.Any(char.IsDigit);
}
