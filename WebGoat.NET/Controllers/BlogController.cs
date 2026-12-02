using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Identity;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    [AutoValidateAntiforgeryToken]
    public class BlogController : Controller
    {
        private readonly BlogEntryRepository _blogEntryRepository;
        private readonly BlogResponseRepository _blogResponseRepository;
        private readonly UserManager<IdentityUser> _userManager;


        public BlogController(
            BlogEntryRepository blogEntryRepository, 
            BlogResponseRepository blogResponseRepository, 
            UserManager<IdentityUser> userManager,
            NorthwindContext context)
        {
            _blogEntryRepository = blogEntryRepository;
            _blogResponseRepository = blogResponseRepository;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View(_blogEntryRepository.GetTopBlogEntries());
        } 

        [HttpGet("{entryId}")]
        public IActionResult Comment(int entryId)
        {
            if (User.Identity?.IsAuthenticated != true) return Challenge();
            return View(_blogEntryRepository.GetBlogEntry(entryId));
        }

        [HttpPost("{entryId}")]
        [Authorize]
        [EnableRateLimiting("CommentLimit")]
        public IActionResult Comment(int entryId, string comment)
        {
            if (User.Identity?.IsAuthenticated != true) return Challenge();
            var userName = User.Identity.Name;
            var userId = _userManager.GetUserId(User);

            try
            {
                var blogComment = new BlogComment(
                    blogEntryId: entryId,
                    author: userName,
                    comment: comment,
                    authorUserId: userId
                );
                _blogResponseRepository.CreateBlogResponse(blogComment);
            }
            catch (ArgumentException ex) when (ex.ParamName == "comment")
            {
                TempData["CommentError"] = ex.Message;
                return RedirectToAction("Comment", new { entryId });
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string title, string contents)
        {
            var blogEntry = _blogEntryRepository.CreateBlogEntry(title, contents, User!.Identity!.Name!);
            return View(blogEntry);
        }

    }
}