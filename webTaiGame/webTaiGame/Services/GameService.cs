using System.Collections.Generic;
using System.Linq; // Dung thu viec linq de search Where
using webTaiGame.Models;
using webTaiGame.Data;

namespace webTaiGame.Services
{
    public class GameService
    {
        public List<Game> FilterGame(string searchString, string genre) // Ham loc (search) game
        {
            List<Game> danhsachGoc = GameData.GetGames(); // Lay data

            // neu searchstring chua nhap thi rong
            string tukhoaThuong = (searchString ?? "").ToLower();  // chuan hoa ve chu thuong de de loc
            var Result = danhsachGoc.Where(g =>
            {
                string tenGameThuong = (g.GameName ?? "").ToLower(); // Lay ten game doi ra chu thuong

                // User khong nhap ten hoac la ten chua tu khoa duoc nhap
                bool thoamanTen = string.IsNullOrEmpty(tukhoaThuong) || tenGameThuong.Contains(tukhoaThuong);

                string theloaiGame = (g.GameGenre ?? ""); // Lay the loai game

                bool thoamanGenre = string.IsNullOrEmpty(genre) || theloaiGame == genre;

                return thoamanTen && thoamanGenre;
            }).ToList(); // Ket qua tra ve vao list game

            return Result;
        }

        public Game? GetGameById(int id)
        {
            return GameData.GetGames().FirstOrDefault(g => g.Id == id);
        }
        public void DeleteGame(int id)
        {
            var list = GameData.GetGames();
            var gameToDelete = list.FirstOrDefault(g => g.Id == id);
            if (gameToDelete != null)
            {
                list.Remove(gameToDelete);
                GameData.LuuVaoFile();
            }
        }
        public void UpdateGame(Game updatedGame)
        {
            var list = GameData.GetGames();
            var oldGame = list.FirstOrDefault(g => g.Id == updatedGame.Id);
            if (oldGame != null)
            {
                // cap nhat thong tin
                oldGame.GameName = updatedGame.GameName;
                oldGame.GameGenre = updatedGame.GameGenre;
                oldGame.Thumbnail = updatedGame.Thumbnail;
                oldGame.DownloadURL = updatedGame.DownloadURL;
                GameData.LuuVaoFile();
            }
        }
    }
}
