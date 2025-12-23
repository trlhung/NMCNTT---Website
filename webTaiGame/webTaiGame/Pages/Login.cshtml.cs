using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http; // De su dung session

namespace webTaiGame.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty] public string Username { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        public string Msg { get; set; } = ""; // Thong bao loi
        public void OnGet()
        {
            // Vao trang nay thi xoa session cu di
            HttpContext.Session.Clear();
        }

        public IActionResult OnPost()
        {
            if (Username == "admin" && Password == "8888")
            {
                // Dang nhap dung => cap quyen admin
                HttpContext.Session.SetString("Role", "Admin");

                // Chuyen huong ve lai trang chu voi quyen admin
                return RedirectToPage("/DangGame");
            }

            else
            {
                Msg = "Sai tai khoang hoac mat khau";
                return Page();
            }
        }
    }
}
