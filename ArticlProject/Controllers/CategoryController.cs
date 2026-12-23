using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ArticlProject.Controllers
{
    [Authorize("Admin")]

    public class CategoryController : Controller
    {
        private readonly IDataHelper<Category> dataHelper;
        private int pageItem;
        public CategoryController(IDataHelper<Category> dataHelper)
        {
            this.dataHelper = dataHelper;
            pageItem = 10;
        }
        // GET: CategoryController
        public ActionResult Index(int?id)
        {
            if (id == 0 || id==null)
            {
                return View(dataHelper.GetAllData().Take(pageItem));
            }
            else
            {
                var data = dataHelper.GetAllData().Where(x => x.Id > id).Take(pageItem);
                return View(data);
            }
        }

        // GET: CategoryController
        public ActionResult Search(string SearchItem)
        {
            if (SearchItem == null)
            {
                return View("Index", dataHelper.GetAllData());
            }
            else
            {
                return View("Index", dataHelper.Search(SearchItem));
            }
        }


        // GET: CategoryController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category collection)
        {
            if (!ModelState.IsValid)
            {
                return View(collection);
            }
            try
            {
                var result = dataHelper.Add(collection);
                if (result == 1)
                {
                    TempData["SuccessMessage"] = "تم حفظ الصنف بنجاح.";
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    ModelState.AddModelError(string.Empty, "تعذر حفظ الصنف. حاول مرة أخرى.");
                    return View(collection);
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "تعذر حفظ الصنف. تحقق من البيانات ثم أعد المحاولة.");
                return View(collection);
            }
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var category = dataHelper.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Category collection)
        {
            if (dataHelper.Find(id) == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(collection);
            }
            try
            {
                var result = dataHelper.Edit(id, collection);
                if (result == 1)
                {
                    TempData["SuccessMessage"] = "تم تعديل الصنف بنجاح.";
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    ModelState.AddModelError(string.Empty, "تعذر حفظ التعديل. حاول مرة أخرى.");
                    return View(collection);
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "تعذر حفظ التعديل. تحقق من البيانات ثم أعد المحاولة.");
                return View(collection);
            }
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var category = dataHelper.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Category collection)
        {
            if (dataHelper.Find(id) == null)
            {
                return NotFound();
            }
            try
            {
                var result = dataHelper.Delete(id);
                if (result == 1)
                {
                    TempData["SuccessMessage"] = "تم حذف الصنف بنجاح.";
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    return View(collection);
                }
            }
            catch
            {
                return View(collection);
            }
        }
    }
}
