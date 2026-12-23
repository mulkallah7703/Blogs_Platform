using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Pages
{
    public class AllUsersModel : PageModel
    {
        public readonly int NoOfItem;
        private readonly IDataHelper<Core.Author> dataHelper;

        public AllUsersModel(
            IDataHelper<Core.Author> dataHelper
            )
        {
            this.dataHelper = dataHelper;
            NoOfItem = 12;
            PageNumber = 1;
            ListOfAuthor = new List<Core.Author>();
            this.dataHelper = dataHelper;
        }

        public List<Core.Author> ListOfAuthor { get; set; }
        public int PageNumber { get; set; }
        public bool HasNextPage { get; set; }


        public void OnGet(string LoadState,string search, int id, int page = 1)
        {
            PageNumber = page < 1 ? 1 : page;

            if (LoadState == null || LoadState == "All")
            {
                GetALLAuthors();

            }
            else if (LoadState == "Search")
            {
                SearchData(search);
            }
            else if (LoadState == "Next")
            {
                GetNextData(id);
            }
            else if (LoadState == "Prev")
            {
                GetNextData(id - NoOfItem);
            }
        }

        private void GetALLAuthors()
        {
            var all = dataHelper.GetAllData().OrderBy(x => x.Id).ToList();
            HasNextPage = all.Count > NoOfItem;
            ListOfAuthor = all.Take(NoOfItem).ToList();
        }
        private void SearchData(string SearchItem)
        {
            ListOfAuthor = dataHelper.Search(SearchItem);
        }

        private void GetNextData(int id)
        {
            var next = dataHelper.GetAllData().Where(x => x.Id > id).OrderBy(x => x.Id).ToList();
            HasNextPage = next.Count > NoOfItem;
            ListOfAuthor = next.Take(NoOfItem).ToList();
        }
    }
}
