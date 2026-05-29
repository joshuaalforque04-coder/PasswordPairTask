namespace PasswordValidator;


public class PasswordValidator
{
    public static bool Validate(string password) {
        if (string.IsNullOrEmpty(password)) return false;
        if (password.Length < 6) return false;
        if (!password.Any(char.IsLower)) return false;
        if (!password.Any(char.IsUpper)) return false;
        if (!password.Any(ch => !char.IsLetterOrDigit(ch))) return false;

        return true;
    }
}
