using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Data;
using webTaiGame.Models;

namespace webTaiGame.Pages.ThanhVien
{
    public class SuaThanhVienModel : PageModel
    {
        [BindProperty] public Member? EditMem { get; set; }
        public IActionResult OnGet(int mssv)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");
            
            EditMem = MemberData.GetMemberById(mssv);
            
            if (EditMem == null) return RedirectToPage("/ThanhVien/Index");
            return Page();
        }
        public IActionResult OnPost()
        {
            /* Không cho phép sửa MSSV để hạn chế việc phần mềm gặp lỗi */
            MemberData.UpdateMember(EditMem);
            return RedirectToPage("/ThanhVien/Index");
        }
    }
}
