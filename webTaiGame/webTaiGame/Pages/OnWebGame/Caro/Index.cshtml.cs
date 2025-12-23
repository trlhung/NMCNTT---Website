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

        private bool IsSafe(int[,] board, int roleP, int Pr, int Pc, int type)
        // Kiem tra xem o hien tai co phai o dau tien cua 1 day khong
        // Dung cho ham danh gia cua AI
        {
            switch (type)
            {
                case 0: // Check point huong sang phai
                    if (Pc - 1 >= 0 && board[Pr, Pc - 1] == roleP) return false;
                    return true;

                case 1: // Check point huong xuong duoi
                    if (Pr - 1 >= 0 && board[Pr - 1, Pc] == roleP) return false;
                    return true;

                case 2: // Check point cheo chinh (tren trai xuong phai)
                    if (Pr - 1 >= 0 && Pc - 1 >= 0 && board[Pr - 1, Pc - 1] == roleP) return false;
                    return true;

                case 3: // Check point cheo phu (tren phai xuong trai)
                    if (Pr - 1 >= 0 && Pc + 1 < board.GetLength(1) && board[Pr - 1, Pc + 1] == roleP) return false;
                    return true;

                default: return false;
            }
        }

        private bool IsOnBoard(int[,] board, int r, int c)
        {
            if (r >= 0 && c >= 0 && r <= board.GetLength(0) && c <= board.GetLength(1)) return true;

            return false;
        }
        private int GetScoreforOneRole(int[,] board, int roleP)
        // Danh gia the co hien tai cua player hoac AI
        {
            int totalScore = 0;

            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] == roleP)
                    {
                        for (int type = 0; type < 4; type++)
                        {
                            if (IsSafe(board, roleP, i, j, type) == true)
                            {
                                int form = CountInDirection(board, roleP, i, j, dr[type], dc[type]) + 1;

                                int blocked = 0;

                                int headR = i - dr[type];
                                int headC = j - dc[type];
                                if (!IsOnBoard(board, headR, headC) || board[headR, headC] == -roleP)
                                    blocked++;

                                int tailR = i + form * dr[type];
                                int tailC = j + form * dc[type];
                                if (!IsOnBoard(board, tailR, tailC) || board[tailR, tailC] == -roleP)
                                    blocked++;
                              
                                switch(blocked)
                                {
                                    case 0:
                                        totalScore += (int)Math.Pow(10, form) + 1000;
                                        break;

                                    case 1:
                                        totalScore += (int)Math.Pow(10, form) + 100;
                                        break;

                                    case 2:
                                        break;
                                }
                            }
                        }
                    }
                }
            }

            return totalScore;
        }
        private int EvaluateBoard(int[,] board)
        {
            int Pscore = GetScoreforOneRole(board, -1);
            int AIscore = GetScoreforOneRole(board, 1);

            return AIscore - Pscore;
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
        private (int score, int dr, int dc) GetBestMove(int[,] board)
        {
            (int score, int dr, int dc) bestSol = (int.MinValue, 0, 0);

            var box = GetBoundingBox(board);

            box.minR = Math.Max(0, box.minR - 2);
            box.minC = Math.Max(0, box.minC - 2);
            box.maxR = Math.Min(board.GetLength(0) - 1, box.maxR + 2);
            box.maxC = Math.Min(board.GetLength(1) - 1, box.maxC + 2);

            for (int i = box.minR; i <= box.maxR; i++)
            {
                for (int j = box.minC; j <= box.maxC; j++)
                {
                    if (board[i, j] == 0)
                    {
                        board[i, j] = 1;
                        int bestMove = EvaluateBoard(board);

                        if (bestMove > bestSol.score)
                        {
                            bestSol.score = bestMove;
                            bestSol.dr = i;
                            bestSol.dc = j;
                        }

                        board[i, j] = 0;
                    }
                }
            }

            return bestSol;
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

            if (aiMove.score != int.MinValue)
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
    }
    public class MoveData
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public List<List<int>>? CurrentBoard { get; set; }
    }
}
