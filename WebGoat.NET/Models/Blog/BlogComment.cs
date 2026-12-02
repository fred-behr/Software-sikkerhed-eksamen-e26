using System;

namespace WebGoatCore.Models
{
    public class BlogComment
    {
        private int _Id;
        private int _BlogEntryId;
        private DateTime _DateCreated;
        private string _Author = null!;
        private Comment _Comment = null!;

        // Read-only properties
        public int Id => _Id;
        public int BlogEntryId => _BlogEntryId;
        public DateTime DateCreated => _DateCreated;
        public string Author => _Author;
        public Comment Comment => _Comment;

        // Used by EF Core
        protected BlogComment() { }

        // Used by the application
        public BlogComment(int blogEntryId, string author, string comment)
        {
            if (blogEntryId <= 0)
                throw new ArgumentException("Invalid blog entry ID.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author is required.");

            ArgumentNullException.ThrowIfNull(comment);

            _BlogEntryId = blogEntryId;
            _Author = author;
            _Comment = new Comment(comment);
            _DateCreated = DateTime.UtcNow;
        }

        public string GetComment() => _Comment.GetComment();
        public string GetAuthor() => _Author;
        public DateTime GetDateCreated() => _DateCreated;
    }
}