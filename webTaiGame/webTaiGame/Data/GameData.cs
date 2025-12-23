using System.Collections.Generic;

// Khai bao 2 cai nay de thuc hien chuc nang luu du lieu co ban (khong can SQL)
using System.IO; // Thu vien thao tac file
using System.Text.Json; // Thu vien doc/ghi JSON

using webTaiGame.Models; // Goi toi file model de dung class Game da tao

namespace webTaiGame.Data
{
    public static class GameData // class static nghia la class nay chi co 1 ban duy nhat (tuc la mo 100 tab trinh duyet thi cung chi co 1 list nay)
    {
        private static string _filepath = "danhsachgame.json"; // File luu du lieu

        private static List<Game> _games = new List<Game>(); // List chua game (1 cai database don gian)
        public static List<Game> GetGames() // Ham lay danh sach game
        {
            if (_games.Count == 0)
            {
                if (File.Exists(_filepath))
                {
                    string jsonContent = File.ReadAllText(_filepath); // Doc noi dung file json

                    // Cu phap cua json de chuyen text thanh list object (Deserialize)
                    _games = JsonSerializer.Deserialize<List<Game>>(jsonContent) ?? new List<Game>();
                }

                if (_games.Count == 0)
                {
                    // Hai ham de thao tac tren du lieu
                    TaoDuLieuMau();
                    LuuVaoFile();
                }
            }
            return _games;
        }

        public static void LuuVaoFile() // Ham luu (Them/ Sua/ Xoa)
        {
            // Chuyen list object thanh chu
            string jsonContent = JsonSerializer.Serialize(_games, new JsonSerializerOptions
            {
                WriteIndented = true,
            });

            // Ghi de vao file json
            File.WriteAllText(_filepath, jsonContent);
        }
        public static void TaoDuLieuMau()
        {
            _games.Add(new Game()
            {
                Id = 1,
                GameName = "League of Legends",
                GameGenre = "Strategy",
                Thumbnail = "https://cdn.akamai.steamstatic.com/steam/apps/1203220/header.jpg",
                DownloadURL = "#",
                Description = "A fast-paced, competitive online game...",
                SystemReq = "Windows 10, 4GB RAM"
            });
        }
    }
}
