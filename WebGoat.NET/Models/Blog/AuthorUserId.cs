using System;

namespace WebGoatCore.Models
{
    public class AuthorUserId
    {
        private readonly string _Id;

        public string GetId() => _Id;
        public AuthorUserId(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException(
                    "Author user ID cannot be empty.",
                    nameof(id));

            if (!Guid.TryParseExact(id, "D", out _) &&
                !id.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException(
                    "Author user ID must be a valid GUID or 'unknown'.",
                    nameof(id));

            _Id = id;
        }

    }
}