using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Models;
using webTaiGame.Data;

namespace webTaiGame.Pages.ThanhVien
{
    public class ThemThanhVienModel : PageModel
    {
        [BindProperty] public Member NewMem { get; set; } = new Member();
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");
            return Page();
        }
        public IActionResult OnPost()
        {
            MemberData.AddMember(NewMem);
            return RedirectToPage("/ThanhVien/Index");
        }
    }
}
