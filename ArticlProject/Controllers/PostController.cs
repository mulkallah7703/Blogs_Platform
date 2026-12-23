using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ArticlProject.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly IDataHelper<AuthorPost> dataHelper;
        private readonly IDataHelper<Author> dataHelperForAuthor;
        private readonly IDataHelper<Category> dataHelperForCategory;
        private readonly IWebHostEnvironment webHost;
        private readonly IAuthorizationService authorizationService;
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;
        private readonly Code.FilesHelper filesHelper;
        private int pageItem;
        private Task<AuthorizationResult> result;
        private string UserId;

        public PostController(
            IDataHelper<AuthorPost> dataHelper,
            IDataHelper<Author> dataHelperForAuthor,
            IDataHelper<Category> dataHelperForCategory,
            IWebHostEnvironment webHost,
            IAuthorizationService authorizationService,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager
            )
        {
            this.dataHelper = dataHelper;
            this.dataHelperForAuthor = dataHelperForAuthor;
            this.dataHelperForCategory = dataHelperForCategory;
            this.webHost = webHost;
            this.authorizationService = authorizationService;
            this.userManager = userManager;
            this.signInManager = signInManager;
            filesHelper = new Code.FilesHelper(this.webHost);
            pageItem = 10;

        }

        // GET: PostController
        public ActionResult Index(int? id)
        {
            SetUser();
            if (result.Result.Succeeded)
            {
                // Admin
                if (id == 0 || id == null)
                {
                    return View(dataHelper.GetAllData().Take(pageItem));
                }
                else
                {
                    var data = dataHelper.GetAllData().Where(x => x.Id > id).Take(pageItem);
                    return View(data);
                }
            }
            else
            {
                if (id == 0 || id == null)
                {
                    return View(dataHelper.GetDataByUser(UserId).Take(pageItem));
                }
                else
                {
                    var data = dataHelper.GetDataByUser(UserId).Where(x => x.Id > id).Take(pageItem);
                    return View(data);
                }
            }


        }

        public ActionResult Search(string SearchItem)
        {
            SetUser();
            if (result.Result.Succeeded)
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
            else
            {
                if (SearchItem == null)
                {
                    return View("Index", dataHelper.GetDataByUser(UserId));
                }
                else
                {
                    return View("Index", dataHelper.Search(SearchItem).Where(x=>x.UserId==UserId).ToList());
                }
            }
         
        }
        // GET: PostController/Details/5
        public ActionResult Details(int id)
        {
            SetUser();
            var post = dataHelper.Find(id);
            if (post == null)
            {
                return NotFound();
            }
            if (!CanManage(post))
            {
                return Forbid();
            }
            return View(post);
        }

        // GET: PostController/Create
        public ActionResult Create()
        {
            SetUser();
            return View();
        }

        // POST: PostController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CoreView.AuthorPostView collection)
        {
            SetUser();
            if (!ModelState.IsValid)
            {
                return View(collection);
            }

            try
            {
                var author = dataHelperForAuthor.GetAllData().FirstOrDefault(x => x.UserId == UserId);
                var category = dataHelperForCategory.GetAllData().FirstOrDefault(x => x.Name == collection.PostCategory);
                if (author == null)
                {
                    ModelState.AddModelError(string.Empty, "لا يوجد ملف ناشر مرتبط بهذا الحساب.");
                    return View(collection);
                }
                if (category == null)
                {
                    ModelState.AddModelError("PostCategory", "الصنف المحدد غير موجود.");
                    return View(collection);
                }
                if (collection.PostImageUrl == null)
                {
                    ModelState.AddModelError("PostImageUrl", "صورة المشاركة مطلوبة.");
                    return View(collection);
                }

                var Post = new AuthorPost
                {
                    AddedDate = DateTime.Now,
                    Author = collection.Author,
                    AuthorId = author.Id,
                    Category = collection.Category,
                    CategoryId = category.Id,
                    FullName = author.FullName,
                    PostCategory = collection.PostCategory,
                    PostDescription = collection.PostDescription,
                    PostTitle = collection.PostTitle,
                    UserId = UserId,
                    UserName = author.UserName,
                    PostImageUrl = filesHelper.UploadFile(collection.PostImageUrl, "Images")
                };
                dataHelper.Add(Post);
                TempData["SuccessMessage"] = "تم نشر المقال بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "تعذر حفظ المشاركة. تحقق من البيانات ثم أعد المحاولة.");
                return View(collection);
            }
        }

        // GET: PostController/Edit/5
        public ActionResult Edit(int id)
        {
            SetUser();
            var authorpost = dataHelper.Find(id);
            if (authorpost == null)
            {
                return NotFound();
            }
            if (!CanManage(authorpost))
            {
                return Forbid();
            }
            CoreView.AuthorPostView authorPostView = new CoreView.AuthorPostView
            {
                AddedDate = authorpost.AddedDate,
                Author = authorpost.Author,
                AuthorId = authorpost.AuthorId,
                Category = authorpost.Category,
                CategoryId = authorpost.CategoryId,
                FullName = authorpost.FullName,
                PostCategory = authorpost.PostCategory,
                PostDescription = authorpost.PostDescription,
                PostTitle = authorpost.PostTitle,
                UserId = authorpost.UserId,
                UserName = authorpost.UserName,
                Id = authorpost.Id
            };
            return View(authorPostView);
        }

        // POST: PostController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CoreView.AuthorPostView collection)
        {
            SetUser();
            var existing = dataHelper.Find(id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!CanManage(existing))
            {
                return Forbid();
            }

            // Image is optional on edit; keep the current file when none is uploaded.
            ModelState.Remove("PostImageUrl");
            if (!ModelState.IsValid)
            {
                return View(collection);
            }

            try
            {
                var category = dataHelperForCategory.GetAllData().FirstOrDefault(x => x.Name == collection.PostCategory);
                if (category == null)
                {
                    ModelState.AddModelError("PostCategory", "الصنف المحدد غير موجود.");
                    return View(collection);
                }

                var imageName = existing.PostImageUrl;
                if (collection.PostImageUrl != null)
                {
                    imageName = filesHelper.UploadFile(collection.PostImageUrl, "Images");
                }

                var Post = new AuthorPost
                {
                    AddedDate = existing.AddedDate,
                    Author = existing.Author,
                    AuthorId = existing.AuthorId,
                    Category = collection.Category,
                    CategoryId = category.Id,
                    FullName = existing.FullName,
                    PostCategory = collection.PostCategory,
                    PostDescription = collection.PostDescription,
                    PostTitle = collection.PostTitle,
                    UserId = existing.UserId,
                    UserName = existing.UserName,
                    PostImageUrl = imageName,
                    Id = existing.Id
                };
                dataHelper.Edit(id, Post);
                TempData["SuccessMessage"] = "تم حفظ تعديلات المقال بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "تعذر حفظ التعديل. تحقق من البيانات ثم أعد المحاولة.");
                return View(collection);
            }
        }

        // GET: PostController/Delete/5
        public ActionResult Delete(int id)
        {
            SetUser();
            var post = dataHelper.Find(id);
            if (post == null)
            {
                return NotFound();
            }
            if (!CanManage(post))
            {
                return Forbid();
            }
            return View(post);
        }

        // POST: PostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, AuthorPost collection)
        {
            SetUser();
            var existing = dataHelper.Find(id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!CanManage(existing))
            {
                return Forbid();
            }
            try
            {
                dataHelper.Delete(id);
                if (!string.IsNullOrWhiteSpace(existing.PostImageUrl))
                {
                    var filePath = System.IO.Path.Combine(webHost.WebRootPath, "Images", existing.PostImageUrl);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                TempData["SuccessMessage"] = "تم حذف المقال بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(existing);
            }
        }

        private void SetUser()
        {
            result = authorizationService.AuthorizeAsync(User, "Admin");
            UserId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
        }

        private bool CanManage(AuthorPost post)
        {
            return result.Result.Succeeded || post.UserId == UserId;
        }
    }
}
