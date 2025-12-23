using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Models;
using webTaiGame.Services;

namespace webTaiGame.Pages
{
    public class SuaGameModel : PageModel
    {
        [BindProperty] public Game GameCanSua { get; set; } = new Game();
        public IActionResult OnGet(int id)
        {
            // Bảo mật: Chặn nếu không phải Admin
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToPage("/Login");

            // Lấy thông tin game cũ lên để điền vào form
            GameService service = new GameService();
            var game = service.GetGameById(id);

            if (game == null) return RedirectToPage("/Index"); // Không tìm thấy thì về trang chủ

            GameCanSua = game; // Đổ dữ liệu vào biến
            return Page();
        }

        public IActionResult OnPost()
        {
            // Gọi service lưu thông tin mới
            GameService service = new GameService();
            service.UpdateGame(GameCanSua);

            return RedirectToPage("/Index");
        }
    }
}