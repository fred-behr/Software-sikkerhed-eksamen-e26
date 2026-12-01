using System;

namespace WebGoatCore.Security;

public class Password
{
    private readonly string _password;

    public Password(string password, CommonPasswordChecker commonPasswordChecker)
    {
        _validateSize(password);
        _validateAgainstCommonlyUsedPasswords(password, commonPasswordChecker);
        _password = password;
    }

    public string GetPassword()
    {
        return _password;
    }

    private void _validateSize(string password)
    {
        // Implemented according to ASVS 6.2 Password Security
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be empty.");

        if (password.Length < 12 || password.Length > 128)
            throw new ArgumentException("Password length is not permitted.");
    }

    private void _validateAgainstCommonlyUsedPasswords(string password, CommonPasswordChecker commonPasswordChecker)
    {
        if (commonPasswordChecker.IsCommonPassword(password))
        {
            throw new ArgumentException("Password is a commonly used password");
        }
    }
}