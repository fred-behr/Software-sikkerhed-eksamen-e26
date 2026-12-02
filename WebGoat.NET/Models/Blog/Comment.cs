using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.Models
{
    public class Comment
    {
        private readonly string _comment;
        private const int MaxCommentLength = 256;


        public string GetComment() => _comment;

        public Comment(string? comment)
        {
            comment = comment.Trim();
            _validateSize(comment);
            _validateLexicalContentAndSyntax(comment);
            _comment = comment;
        }

        private void _validateSize(string comment)
        {
            if (string.IsNullOrEmpty(comment))
                throw new ArgumentException("Comment cannot be empty.", nameof(comment));
            
            if (comment.Length > MaxCommentLength)
                throw new ArgumentException($"Comment exceeds maximum length of {MaxCommentLength} characters.", nameof(comment));
        }

        private void _validateLexicalContentAndSyntax(string comment)
        {
            const string allowedCharacters = @"^[\p{L}\p{N}\s.,!?;:()'\-"" ]+$";
            if (!Regex.IsMatch(comment, allowedCharacters))
                throw new ArgumentException("Comment contains invalid characters.", nameof(comment));

            const string linkPattern = @"(?i)(https?://|www\.|(?:^|\s)[\w-]+(?:\.[\w-]+)+)";
            if (Regex.IsMatch(comment, linkPattern))
                throw new ArgumentException("Comment must not contain links.", nameof(comment));
        }

    }
}