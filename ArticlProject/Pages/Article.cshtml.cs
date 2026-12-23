using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace ArticlProject.Pages
{
    public class ArticleModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> dataHelperForPost;
        private readonly IDataHelper<Author> dataHelperForAuthor;
        private readonly IAuthorizationService authorizationService;
        public AuthorPost authorPost;
        public List<AuthorPost> RelatedPosts { get; set; }
        public string AuthorImageUrl { get; set; }
        public bool CanManage { get; set; }

        public ArticleModel(
            IDataHelper<Core.AuthorPost> dataHelperForPost,
            IDataHelper<Author> dataHelperForAuthor,
            IAuthorizationService authorizationService)
        {
            this.dataHelperForPost = dataHelperForPost;
            this.dataHelperForAuthor = dataHelperForAuthor;
            this.authorizationService = authorizationService;
            authorPost = new AuthorPost();
            RelatedPosts = new List<AuthorPost>();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var id = HttpContext.Request.RouteValues["id"];
            authorPost = dataHelperForPost.Find(Convert.ToInt32(id));
            if (authorPost == null)
            {
                return NotFound();
            }

            var author = dataHelperForAuthor.GetAllData().FirstOrDefault(x => x.Id == authorPost.AuthorId || x.UserId == authorPost.UserId);
            AuthorImageUrl = author != null ? author.ProfileImageUrl : null;

            var all = dataHelperForPost.GetAllData().Where(x => x.Id != authorPost.Id).ToList();
            RelatedPosts = all.Where(x => x.PostCategory == authorPost.PostCategory)
                .OrderByDescending(x => x.AddedDate)
                .Take(3)
                .ToList();
            if (RelatedPosts.Count < 3)
            {
                var extra = all.Where(x => RelatedPosts.All(r => r.Id != x.Id))
                    .OrderByDescending(x => x.AddedDate)
                    .Take(3 - RelatedPosts.Count);
                RelatedPosts.AddRange(extra);
            }

            if (User.Identity.IsAuthenticated)
            {
                var isAdmin = (await authorizationService.AuthorizeAsync(User, "Admin")).Succeeded;
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                CanManage = isAdmin || authorPost.UserId == userId;
            }

            return Page();
        }
    }
}
