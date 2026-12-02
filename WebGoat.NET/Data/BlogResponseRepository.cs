using System;
using Microsoft.EntityFrameworkCore;
using WebGoatCore.Models;

namespace WebGoatCore.Data
{
    public class BlogResponseRepository
    {
        private readonly NorthwindContext _context;

        public BlogResponseRepository(NorthwindContext context)
        {
            _context = context;
            Console.WriteLine(
        $"EF Core database: {_context.Database.GetDbConnection().DataSource}");
        }

        public void CreateBlogResponse(BlogComment comment)
        {
            //TODO: should put this in a try/catch
            _context.BlogComments.Add(comment);
            _context.SaveChanges();
        }
    }
}
