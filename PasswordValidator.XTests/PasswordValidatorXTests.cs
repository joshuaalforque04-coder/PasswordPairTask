using Xunit;

namespace PasswordValidator.XTests;

public class PasswordValidatorXTests
{
    [Fact]

    public void ValidPassword_ReturnsTrue()
    {
        string password = "123";
        bool isValid = PasswordValidator.Validate(password);
        Assert.True(isValid);
    }

}