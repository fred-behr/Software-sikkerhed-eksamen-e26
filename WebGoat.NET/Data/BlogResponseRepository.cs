
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebGoatCore.Models;

namespace WebGoatCore.Data
{
    public class BlogCommentRepository
    {
        private readonly NorthwindContext _context;
        private readonly ILogger<BlogCommentRepository> _logger;

        public BlogCommentRepository(
            NorthwindContext context,
            ILogger<BlogCommentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task CreateBlogCommentAsync(
            BlogComment comment,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(comment);

            try
            {
                _context.BlogComments.Add(comment);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving a blog comment.");
                throw;
            }
        }
    }
}
