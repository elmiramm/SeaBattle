namespace SeaBattle
{
    public class BotAI
    {
        private readonly List<(int r, int c)> _targets = new();

        public string MakeTurn(Board playerBoard)
        {
            string letters = "АБВГДЕЖЗИК";
            string log = "";

            while (!playerBoard.AllShipsDestroy)
            {
                int row, col;

                if (_targets.Count > 0)
                {
                    (row, col) = _targets[0];
                    _targets.RemoveAt(0);
                }
                else
                {
                    row = Random.Shared.Next(0, 10);
                    col = Random.Shared.Next(0, 10);
                }

                ShotResult result = playerBoard.Shoot(row, col);

                if (result == ShotResult.AlreadyShot)
                    continue;

                string coord = $"{letters[col]}{row + 1}";

                if (result == ShotResult.Destroyed)
                {
                    _targets.Clear();
                    log += $"Бот выстрелил в {coord} — УБИЛ ваш корабль! ";
                }
                else if (result == ShotResult.Hit)
                {
                    UpdateTargets(playerBoard, row, col);
                    log += $"Бот выстрелил в {coord} — РАНИЛ! ";
                }
                else
                {
                    log += $"Бот выстрелил в {coord} — МИМО.";
                    break;
                }
            }

            return log;
        }

        private void UpdateTargets(Board board, int hitRow, int hitCol)
        {
            bool isHorizontal = (hitCol > 0 && board.GetCell(hitRow, hitCol - 1) == 'X') ||
                                (hitCol < 9 && board.GetCell(hitRow, hitCol + 1) == 'X');

            bool isVertical = (hitRow > 0 && board.GetCell(hitRow - 1, hitCol) == 'X') ||
                              (hitRow < 9 && board.GetCell(hitRow + 1, hitCol) == 'X');

            if (isHorizontal)
            {
                _targets.RemoveAll(t => t.r != hitRow);

                int leftCol = hitCol;
                while (leftCol > 0 && board.GetCell(hitRow, leftCol - 1) == 'X') leftCol--;
                if (leftCol > 0 && IsCellAvailable(board, hitRow, leftCol - 1))
                    _targets.Add((hitRow, leftCol - 1));

                int rightCol = hitCol;
                while (rightCol < 9 && board.GetCell(hitRow, rightCol + 1) == 'X') rightCol++;
                if (rightCol < 9 && IsCellAvailable(board, hitRow, rightCol + 1))
                    _targets.Add((hitRow, rightCol + 1));
            }
            else if (isVertical)
            {
                _targets.RemoveAll(t => t.c != hitCol);

                int topRow = hitRow;
                while (topRow > 0 && board.GetCell(topRow - 1, hitCol) == 'X') topRow--;
                if (topRow > 0 && IsCellAvailable(board, topRow - 1, hitCol))
                    _targets.Add((topRow - 1, hitCol));

                int bottomRow = hitRow;
                while (bottomRow < 9 && board.GetCell(bottomRow + 1, hitCol) == 'X') bottomRow++;
                if (bottomRow < 9 && IsCellAvailable(board, bottomRow + 1, hitCol))
                    _targets.Add((bottomRow + 1, hitCol));
            }
            else
            {
                int[] dRow = { -1, 1, 0, 0 };
                int[] dCol = { 0, 0, -1, 1 };

                for (int i = 0; i < 4; i++)
                {
                    int r = hitRow + dRow[i];
                    int c = hitCol + dCol[i];

                    if (r >= 0 && r < 10 && c >= 0 && c < 10 && IsCellAvailable(board, r, c))
                        _targets.Add((r, c));
                }
            }
        }

        private bool IsCellAvailable(Board board, int r, int c)
        {
            char cell = board.GetCell(r, c);
            return cell == '~' || cell == 'S';
        }
    }
}
