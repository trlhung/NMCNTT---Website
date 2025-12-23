using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Models;
using webTaiGame.Services;

namespace webTaiGame.Pages
{
    public class IndexModel : PageModel
    {
        // Chua danh sach hien thi game ra HTML
        public List<Game> DanhSachHienThi = new List<Game>();
        public void OnGet(string searchString, string genre)
        {
            GameService service = new GameService(); // Goi service

            DanhSachHienThi = service.FilterGame(searchString, genre);
        }
        public IActionResult OnPostDelete(int id) // Xoa game da bi delete
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/Login");
            }

            GameService service = new GameService();
            service.DeleteGame(id);

            return RedirectToPage();
        }
    }
}
