using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using webTaiGame.Data;
using webTaiGame.Models;

namespace webTaiGame.Pages.ThanhVien
{
    public class IndexModel : PageModel
    {
        public List<Member> Members { get; set; } = new List<Member>();
        public void OnGet()
        {
            Members = MemberData.GetMembers();
        }
        public IActionResult OnPostDelete(int mssv)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToPage("/Login");
            }

            MemberData.DeleteMember(mssv);
            return RedirectToPage();
        }
    }
}
