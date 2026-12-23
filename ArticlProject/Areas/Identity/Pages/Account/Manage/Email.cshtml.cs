using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Areas.Identity.Pages.Account.Manage
{
    [Authorize]
    public partial class EmailModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IDataHelper<Author> _authorData;

        public EmailModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, IDataHelper<Author> authorData)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authorData = authorData;
        }

        public string Email { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
            [Display(Name = "البريد الإلكتروني الجديد")]
            public string NewEmail { get; set; }
        }

        private async Task LoadAsync(IdentityUser user)
        {
            Email = await _userManager.GetEmailAsync(user);
            Input = new InputModel { NewEmail = Email };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("تعذر تحميل بيانات الحساب.");
            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostChangeEmailAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("تعذر تحميل بيانات الحساب.");
            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            var email = await _userManager.GetEmailAsync(user);
            if (Input.NewEmail != email)
            {
                var setEmail = await _userManager.SetEmailAsync(user, Input.NewEmail);
                var setName = await _userManager.SetUserNameAsync(user, Input.NewEmail);
                if (!setEmail.Succeeded || !setName.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, "تعذر تغيير البريد الإلكتروني. قد يكون مستخدماً من حساب آخر.");
                    await LoadAsync(user);
                    return Page();
                }

                var author = _authorData.GetAllData().FirstOrDefault(x => x.UserId == user.Id);
                if (author != null)
                {
                    author.UserName = Input.NewEmail;
                    _authorData.Edit(author.Id, author);
                }

                await _signInManager.RefreshSignInAsync(user);
                StatusMessage = "تم تغيير البريد الإلكتروني بنجاح.";
                return RedirectToPage();
            }

            StatusMessage = "البريد الإلكتروني لم يتغير.";
            return RedirectToPage();
        }
    }
}
