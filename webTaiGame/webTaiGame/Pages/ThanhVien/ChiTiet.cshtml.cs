using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Data;
using webTaiGame.Models;

namespace webTaiGame.Pages.ThanhVien
{
    public class ChiTietModel : PageModel
    {
        public Member SelectedMember { get; set; }
        public IActionResult OnGet(int? mssv)
        {
            SelectedMember = MemberData.GetMemberById(mssv);
            if (SelectedMember == null)
            { return RedirectToPage("/ThanhVien/Index"); }
            
            return Page();
        }
        public IActionResult OnPostDelete(int mssv)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");

            MemberData.DeleteMember(mssv);
            return RedirectToPage("/ThanhVien/Index");
        }
    }
}