using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing.Constraints;

namespace webTaiGame.Pages.OnWebGame.Caro
{
    public class IndexModel : PageModel
    {
        public const int AI = 1; // Quy dinh nuoc di cua AI
        public const int Player = -1; // Nuoc di cua player
        public const int Empty = 0; // O trong
        // Lua chon su dung integer nham toi uu hoa va thuan tien hon cho ham check win

        public int[,]? Board { get; set; }

        public int[] dr = { 0, 1, 1, 1 };
        public int[] dc = { 1, 0, 1, -1 };
        public void OnGet()
        {
            Board = new int[15, 15];
        }
        public IActionResult OnPostPlayTurn([FromBody] MoveData data)
        {
            int[,] tempBoard = new int[15, 15];
            if (data.CurrentBoard != null)
            {
                for (int i = 0; i < 15; i++)
                    for (int j = 0; j < 15; j++)
                        if (i < data.CurrentBoard.Count && j < data.CurrentBoard[i].Count)
                            tempBoard[i, j] = data.CurrentBoard[i][j];
            }

            if (CheckWin(tempBoard, Player, data.Row, data.Col))
                return new JsonResult(new { win = true, message = "You are the Greatest!" });

            tempBoard[data.Row, data.Col] = Player;

            var aiMove = GetBestMove(tempBoard);

            if (aiMove.MaxScore != int.MinValue)
            {
                tempBoard[aiMove.dr, aiMove.dc] = AI;
                bool aiWin = CheckWin(tempBoard, AI, aiMove.dr, aiMove.dc);

                return new JsonResult(new
                {
                    win = aiWin,
                    message = aiWin ? "You lost, practice more Noob" : "",
                    aiRow = aiMove.dr,
                    aiCol = aiMove.dc
                });
            }
            return new JsonResult(new { win = false });
        }

        public bool CheckWin(int[,] board, int roleP, int Pr, int Pc)
        {

            for (int i = 0; i < dr.Length; i++)
            {
                int count = 1;

                // Positive direction
                count += CountInDirection(board, roleP, Pr, Pc, dr[i], dc[i]);
                // Negative direction
                count += CountInDirection(board, roleP, Pr, Pc, -dr[i], -dc[i]);

                if (count >= 5) return true;
            }

            return false;
        }
        private int CountInDirection(int[,] board, int roleP, int Pr, int Pc, int dr, int dc)
        // Dem so phan tu tao thanh 1 chuoi
        {
            int count = 0;
            int nc = Pc + dc;
            int nr = Pr + dr;
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);

            while (nc >= 0 && nr >= 0 && nc < cols && nr < rows && board[nr, nc] == roleP)
            {
                count++;
                nc = nc + dc;
                nr = nr + dr;
            }

            return count;
        }

        private bool IsOnBoard(int[,] board, int r, int c)
        {
            if (r >= 0 && c >= 0 && r <= board.GetLength(0) && c <= board.GetLength(1)) return true;

            return false;
        }
        public (int minR, int minC, int maxR, int maxC) GetBoundingBox(int[,] board)
        // Tao 1 cai Bounding Box de gioi han 1 khu vuc nho vua du tren ban co ma
        // AI can quan tam de tinh toan nuoc di tiep theo
        {
            int minC = board.GetLength(1), minR = board.GetLength(0);
            int maxC = 0, maxR = 0;

            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] != 0)
                    {
                        if (i < minR) minR = i;
                        if (j < minC) minC = j;

                        if (i > maxR) maxR = i;
                        if (j > maxC) maxC = j;
                    }
                }
            }

            return (minR, minC, maxR, maxC);
        }
        private long[] ScoreConfig = { 0, 10, 100, 1000, 10000, 100000, 1000000 };
        private long GetPointAtCell(int[,] board, int Pr, int Pc, int roleP)
        // Tinh diem de danh gia the co hien tai
        {
            long total = 0;

            for (int i = 0; i < 4; i++)
            {
                int count = 1; // So quan hien co tao thanh 1 chuoi (tinh luon quan o o hien tai)
                int blocked = 0; // So vi tri bi chan {0, 1, 2}

                // Quet theo chieu duong
                int tr = Pr + dr[i], tc = Pc + dc[i];
                while (IsOnBoard(board, tr, tc) && board[tr, tc] == roleP)
                {
                    count++;
                    tr += dr[i];
                    tc += dc[i];
                }
                if (!IsOnBoard(board, tr, tc) || board[tr, tc] != 0) blocked++;

                // Quet theo chieu am
                tr = Pr - dr[i]; tc = Pc - dc[i];
                while (IsOnBoard(board, tr, tc) && board[tr, tc] == roleP)
                {
                    count++;
                    tr -= dr[i];
                    tc -= dc[i];
                }
                if (!IsOnBoard(board, tr, tc) || board[tr, tc] != 0) blocked++;

                // Tinh diem the co
                if (blocked == 2) {
                    if (count >= 5)
                        total += ScoreConfig[5];
                }
                else
                {
                    int idx = count > 5 ? 5 : count; // Gan gia tri cho count theo logic count > 5 thi count = 5, con lai = count
                    long score = ScoreConfig[idx];

                    // Trong truong hop bi chan 1 dau thi the co bi giam 1 nua diem
                    if (blocked == 1) score /= 2;

                    total += score;
                }
            }
            return total;
        }
        private (long MaxScore, int dr, int dc) GetBestMove(int[,] board)
        {
            long MaxScore = long.MinValue;
            int moveR = -1, moveC = -1;

            var box = GetBoundingBox(board);

            // Vung danh gia duoc mo rong 2 o moi chieu (neu co khoang trong)
            box.minR = Math.Max(0, box.minR - 2);
            box.minC = Math.Max(0, box.minC - 2);
            box.maxR = Math.Min(board.GetLength(0) - 1, box.maxR + 2);
            box.maxC = Math.Min(board.GetLength(1) - 1, box.maxC + 2);

            for (int i = box.minR; i <= box.maxR; i++)
            {
                for (int j = box.minC; j <= box.maxC; j++)
                {
                    if (board[i, j] == 0) // Xet o trong de thu cac case kha thi
                    {
                        // Diem tan cong neu AI danh vao o nay
                        long attackScore = GetPointAtCell(board, i, j, AI);
                        // Diem phong thu neu nguoi choi danh vao o nay
                        long defenseScore = GetPointAtCell(board, i, j, Player);

                        long currentScore = 0;

                        // Cach danh gia dua tren muc do uu tien cua tung the co {Priority P[_]}
                        // P[1] chac thang
                        if (attackScore >= ScoreConfig[5]) currentScore = 200_000_000;

                        // P[2] cuu thua
                        else if (defenseScore >= ScoreConfig[5]) currentScore = 100_000_000;

                        // P[3] tao Checkmate _XXX_
                        else if (attackScore >= ScoreConfig[4]) currentScore = 50_000_000;

                        // P[4] chan Checkmate
                        else if (defenseScore >= ScoreConfig[4]) currentScore = 40_000_000;

                        else currentScore = attackScore + (long)(defenseScore * 1.5);

                        if (currentScore > MaxScore)
                        {
                            MaxScore = currentScore;
                            moveR = i;
                            moveC = j;
                        }
                    }
                }
            }

            return (MaxScore, moveR, moveC);
        }

    }
    public class MoveData
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public List<List<int>>? CurrentBoard { get; set; }
    }
}
