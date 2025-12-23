using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using webTaiGame.Models;
using webTaiGame.Services;

namespace webTaiGame.Pages
{
    public class ChiTietModel : PageModel
    {
        public Game? SelectedGame { get; set; }
        public IActionResult OnGet(int id)
        {
            GameService service = new GameService();

            SelectedGame = service.GetGameById(id);

            if (SelectedGame == null)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}
