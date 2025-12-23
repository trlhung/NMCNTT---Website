using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using webTaiGame.Data;
using webTaiGame.Models;
using System.Linq;

namespace webTaiGame.Pages
{
    public class DangGameModel : PageModel
    {
        [BindProperty] public Game GameMoi { get; set; } = new Game();
        public IActionResult OnGet()
        {
            // Kiem tra role admin co ton tai hay khong
            string? role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/Login");
            }
            return Page();
        }
        public IActionResult OnPost()
        {
            var allGames = GameData.GetGames();

            // Tu tao id moi cho game
            int newId = allGames.Count == 0 ? 1 : allGames.Max(g => g.Id) + 1;
            GameMoi.Id = newId;

            allGames.Add(GameMoi);

            GameData.LuuVaoFile();

            return RedirectToPage("/Index");

        }
    }
}
