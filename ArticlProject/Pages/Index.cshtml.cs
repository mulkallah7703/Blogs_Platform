using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArticlProject.Core;
using ArticlProject.Data;
namespace ArticlProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IDataHelper<Core.Category> dataHelperForCategory;
        private readonly IDataHelper<AuthorPost> dataHelperForPost;
        public readonly int NoOfItem;

        public IndexModel(
            ILogger<IndexModel> logger,
            IDataHelper<Core.Category> dataHelperForCategory,
            IDataHelper<Core.AuthorPost> dataHelperForPost
            )
        {
            _logger = logger;
            this.dataHelperForCategory = dataHelperForCategory;
            this.dataHelperForPost = dataHelperForPost;
            NoOfItem = 12;
            PageNumber = 1;

            ListOfCategory = new List<Core.Category>();
            ListOfPost = new List<AuthorPost>();
        }

        public List<Core.Category> ListOfCategory { get; set; }
        public List<Core.AuthorPost> ListOfPost { get; set; }
        public int PageNumber { get; set; }
        public bool HasNextPage { get; set; }
        public string ActiveCategory { get; set; }


        public void OnGet(string LoadState,string CategoryName,string search,int id, int page = 1)
        {
            PageNumber = page < 1 ? 1 : page;
            GetAllCategory();

            if (LoadState == null || LoadState == "All")
            {
                GetALLPost();

            }
            else if (LoadState == "ByCategory")
            {
                ActiveCategory = CategoryName;
                GetDataByCategroyName(CategoryName);
            }
            else if (LoadState == "Search")
            {
                SearchData(search);
            }
            else if (LoadState == "Next")
            {
                ActiveCategory = CategoryName;
                GetNextData(id, CategoryName);
            }
            else if (LoadState == "Prev")
            {
                ActiveCategory = CategoryName;
                GetNextData(id-NoOfItem, CategoryName);
            }
        }



        private void GetAllCategory()
        {
            ListOfCategory = dataHelperForCategory.GetAllData();
        }

        private void GetALLPost()
        {
            var all = dataHelperForPost.GetAllData().OrderBy(x => x.Id).ToList();
            HasNextPage = all.Count > NoOfItem;
            ListOfPost = all.Take(NoOfItem).ToList();
        }

        private void GetDataByCategroyName(string CategoryName)
        {
            var filtered = dataHelperForPost.GetAllData().Where(x=>x.PostCategory== CategoryName).OrderBy(x => x.Id).ToList();
            HasNextPage = filtered.Count > NoOfItem;
            ListOfPost = filtered.Take(NoOfItem).ToList();
        }

        private void SearchData(string SearchItem)
        {
            ListOfPost = dataHelperForPost.Search(SearchItem);
            HasNextPage = false;
        }

        private void GetNextData(int id, string categoryName)
        {
            var query = dataHelperForPost.GetAllData().Where(x => x.Id > id);
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                query = query.Where(x => x.PostCategory == categoryName);
            }
            var next = query.OrderBy(x => x.Id).ToList();
            HasNextPage = next.Count > NoOfItem;
            ListOfPost = next.Take(NoOfItem).ToList();
        }
    }
}
