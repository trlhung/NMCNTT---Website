using System;

namespace webTaiGame.Models // Duoc dat theo ten thu muc de biet file nam o dau trong project C#
{
    public class Game // Day tuong tu nhu 1 struct trong C++, public cho phep cac file khac doc duoc
    {
        // { get; set; }: get cho phep ben ngoai doc va set cho phep sua
        public int Id { get; set; } // Id cua tung game
        public string GameName { get; set; } = ""; // Ten game duoc mac dinh la chuoi rong de tranh NULL
        public string GameGenre { get; set; } = ""; // The loai game, mac dinh rong nhu tren
        public string Thumbnail { get; set; } = ""; // Anh bia game
        public string DownloadURL { get; set; } = ""; // Link tai game
        public string SystemReq { get; set; } = ""; // Cau hinh may
        public string Description { get; set; } = ""; // Mo ta
    }
}
