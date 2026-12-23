using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ArticlProject.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IDataHelper<Author> dataHelper;
        private readonly IDataHelper<AuthorPost> postHelper;
        private readonly IAuthorizationService authorizationService;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IWebHostEnvironment webHost;
        private readonly Code.FilesHelper filesHelper;
        private int pageItem;
        public AuthorController(
            IDataHelper<Author> dataHelper,
            IDataHelper<AuthorPost> postHelper,
            IAuthorizationService authorizationService,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment webHost)
        {
            this.dataHelper = dataHelper;
            this.postHelper = postHelper;
            this.authorizationService = authorizationService;
            this.userManager = userManager;
            this.webHost = webHost;
            filesHelper = new Code.FilesHelper(this.webHost);
            pageItem = 10;
        }

        // GET: AuthorController
        [Authorize("Admin")]
        public ActionResult Index(int? id)
        {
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
        [Authorize("Admin")]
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

        [Authorize("Admin")]
        public async Task<ActionResult> Details(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null)
            {
                return NotFound();
            }

            var role = "ناشر";
            var user = await userManager.FindByIdAsync(author.UserId);
            if (user != null)
            {
                var claims = await userManager.GetClaimsAsync(user);
                if (claims.Any(c => c.Type == "Admin" && c.Value == "Admin"))
                {
                    role = "مدير النظام";
                }
                else if (claims.Any(c => c.Type == "User" && c.Value == "User"))
                {
                    role = "ناشر";
                }
            }

            var posts = postHelper.GetAllData()
                .Where(x => x.AuthorId == author.Id || x.UserId == author.UserId)
                .OrderByDescending(x => x.AddedDate)
                .ToList();

            ViewData["Role"] = role;
            ViewData["Email"] = author.UserName;
            ViewData["Posts"] = posts;
            ViewData["PostCount"] = posts.Count;
            return View(author);
        }

        // GET: AuthorController/Edit/5
        [Authorize]

        public ActionResult Edit(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null)
            {
                return NotFound();
            }
            if (!CanEdit(author))
            {
                return Forbid();
            }
            CoreView.AuthorView authorView = new CoreView.AuthorView
            {
                Id = author.Id,
                Bio = author.Bio,
                Facbook = author.Facbook,
                FullName = author.FullName,
                Instagram = author.Instagram,
                Twitter = author.Twitter,
                UserId = author.UserId,
                UserName = author.UserName,
            };
            return View(authorView);
        }

        // POST: AuthorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<ActionResult> Edit(int id, CoreView.AuthorView collection)
        {
            var existing = dataHelper.Find(id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!CanEdit(existing))
            {
                return Forbid();
            }
            if (!ModelState.IsValid)
            {
                return View(collection);
            }
            try
            {
                var imageName = existing.ProfileImageUrl;
                if (collection.ProfileImageUrl != null)
                {
                    imageName = filesHelper.UploadFile(collection.ProfileImageUrl, "Images");
                }

                var newEmail = string.IsNullOrWhiteSpace(collection.UserName) ? existing.UserName : collection.UserName.Trim();
                if (!string.Equals(newEmail, existing.UserName, StringComparison.OrdinalIgnoreCase))
                {
                    var identityUser = await userManager.FindByIdAsync(existing.UserId);
                    if (identityUser == null)
                    {
                        ModelState.AddModelError(string.Empty, "تعذر العثور على حساب الدخول المرتبط بهذا الملف.");
                        return View(collection);
                    }
                    var emailResult = await userManager.SetEmailAsync(identityUser, newEmail);
                    var nameResult = await userManager.SetUserNameAsync(identityUser, newEmail);
                    if (!emailResult.Succeeded || !nameResult.Succeeded)
                    {
                        ModelState.AddModelError("UserName", "تعذر تحديث البريد الإلكتروني. تأكد أنه غير مستخدم من حساب آخر.");
                        return View(collection);
                    }
                }

                var author = new Author
                {
                    Id = existing.Id,
                    Bio = collection.Bio,
                    Facbook = collection.Facbook,
                    FullName = collection.FullName,
                    Instagram = collection.Instagram,
                    Twitter = collection.Twitter,
                    UserId = existing.UserId,
                    UserName = newEmail,
                    ProfileImageUrl = imageName
                };
                dataHelper.Edit(id, author);
                TempData["SuccessMessage"] = "تم حفظ الملف الشخصي بنجاح.";

                var result = await authorizationService.AuthorizeAsync(User, "Admin");
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
                return RedirectToAction(nameof(Edit), new { id });
            }
            catch 
            {
                ModelState.AddModelError(string.Empty, "تعذر حفظ بيانات الناشر. تحقق من الحقول ثم أعد المحاولة.");
                return View(collection);
            }
        }

        // GET: AuthorController/Delete/5
        [Authorize("Admin")]
        public ActionResult Delete(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null)
            {
                return NotFound();
            }
            CoreView.AuthorView authorView = new CoreView.AuthorView
            {
                Id = author.Id,
                Bio = author.Bio,
                Facbook = author.Facbook,
                FullName = author.FullName,
                Instagram = author.Instagram,
                Twitter = author.Twitter,
                UserId = author.UserId,
                UserName = author.UserName,
            };
            return View(authorView);
        }

        // POST: AuthorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize("Admin")]
        public ActionResult Delete(int id, Author collection)
        {
            if (dataHelper.Find(id) == null)
            {
                return NotFound();
            }
            try
            {
                var existing = dataHelper.Find(id);
                dataHelper.Delete(id);
                if (existing != null && !string.IsNullOrWhiteSpace(existing.ProfileImageUrl))
                {
                    var filePath = System.IO.Path.Combine(webHost.WebRootPath, "Images", existing.ProfileImageUrl);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                TempData["SuccessMessage"] = "تم حذف المستخدم بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var author = dataHelper.Find(id);
                if (author == null)
                {
                    return NotFound();
                }
                return View(new CoreView.AuthorView
                {
                    Id = author.Id,
                    Bio = author.Bio,
                    Facbook = author.Facbook,
                    FullName = author.FullName,
                    Instagram = author.Instagram,
                    Twitter = author.Twitter,
                    UserId = author.UserId,
                    UserName = author.UserName
                });
            }
        }

        private bool CanEdit(Author author)
        {
            var isAdmin = authorizationService.AuthorizeAsync(User, "Admin").Result.Succeeded;
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return isAdmin || author.UserId == currentUserId;
        }
    }
}
