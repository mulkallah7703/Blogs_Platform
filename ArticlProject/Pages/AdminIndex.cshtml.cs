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
    [Authorize(Policy = "Admin")]
    public class AdminIndexModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> dataHelper;
        private readonly IDataHelper<Category> categoryHelper;
        private readonly IDataHelper<Author> authorHelper;
        private readonly IAuthorizationService authorizationService;

        public AdminIndexModel(
            IDataHelper<AuthorPost> dataHelper,
            IDataHelper<Category> categoryHelper,
            IDataHelper<Author> authorHelper,
            IAuthorizationService authorizationService)
        {
            this.dataHelper = dataHelper;
            this.categoryHelper = categoryHelper;
            this.authorHelper = authorHelper;
            this.authorizationService = authorizationService;
        }

        public int AllPost { get; set; }
        public int PostLastMouth { get; set; }
        public int PostThisYear { get; set; }
        public int CategoryCount { get; set; }
        public int AuthorCount { get; set; }
        public bool IsAdmin { get; set; }
        public int? OwnAuthorId { get; set; }

        public async Task OnGetAsync()
        {
            var datem = DateTime.Now.AddMonths(-1);
            var datey = DateTime.Now.AddYears(-1);
            var userid = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            IsAdmin = (await authorizationService.AuthorizeAsync(User, "Admin")).Succeeded;

            var posts = IsAdmin ? dataHelper.GetAllData() : dataHelper.GetDataByUser(userid);
            AllPost = posts.Count;
            PostLastMouth = posts.Where(x => x.AddedDate >= datem).Count();
            PostThisYear = posts.Where(x => x.AddedDate >= datey).Count();
            CategoryCount = categoryHelper.GetAllData().Count;
            AuthorCount = authorHelper.GetAllData().Count;
            OwnAuthorId = authorHelper.GetAllData().Where(x => x.UserId == userid).Select(x => (int?)x.Id).FirstOrDefault();
        }
    }
}
