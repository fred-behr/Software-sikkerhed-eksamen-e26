using System;

namespace WebGoatCore.Models
{
    public class BlogComment
    {
        private int _Id;
        private int _BlogEntryId;
        private AuthorUserId _AuthorUserId = null!;
        private DateTime _CreationDate;
        private string _Author = null!;
        private Comment _Comment = null!;

        public int Id => _Id;
        public int BlogEntryId => _BlogEntryId;
        public AuthorUserId AuthorUserId => _AuthorUserId;
        public DateTime DateCreated => _CreationDate;
        public string Author => _Author;
        public Comment Comment => _Comment;

        // Used by EF Core
        protected BlogComment() { }

        // Used by the application
        public BlogComment(
            int blogEntryId,
            string? authorUserId,
            string? author,
            string? comment)
        {
            if (blogEntryId <= 0)
                throw new ArgumentException(
                    "Invalid blog entry ID.", nameof(blogEntryId));

            if (string.IsNullOrWhiteSpace(authorUserId))
                throw new ArgumentException(
                    "Author user ID is required.", nameof(authorUserId));

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException(
                    "Author is required.", nameof(author));

            ArgumentNullException.ThrowIfNull(comment);

            _BlogEntryId = blogEntryId;
            _AuthorUserId = new AuthorUserId(authorUserId);
            _Author = author;
            _Comment = new Comment(comment);
            _CreationDate = DateTime.UtcNow;
        }

        public string GetComment() => _Comment.GetComment();
        public string GetAuthor() => _Author;
        public string GetAuthorUserId() => _AuthorUserId.GetId();
        public DateTime GetDateCreated() => _CreationDate;
    }
}