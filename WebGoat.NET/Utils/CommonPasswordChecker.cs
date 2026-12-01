using System;
using System.Collections.Generic;
using System.IO;

namespace WebGoatCore.Security;

public sealed class CommonPasswordChecker
{
    private readonly HashSet<string> _commonPasswords;

    public CommonPasswordChecker()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Security",
            "common-passwords.txt");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The common-passwords.txt file was not found.", filePath);
        }

        string[] passwords = File.ReadAllLines(filePath);

        if (passwords.Length == 0)
        {
            throw new InvalidDataException("The common-passwords.txt file is empty.");
        }

        _commonPasswords = new HashSet<string>(passwords, StringComparer.Ordinal);
    }

    public bool IsCommonPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        return _commonPasswords.Contains(password);
    }
}