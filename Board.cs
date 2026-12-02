namespace SeaBattle
{
    public class Board
    {
        private readonly char[,] _grid = new char[10,10];
        public int HitsCount { get; private set; }
        public int TotalDecks => 20;
        public bool AllShipsDestroy => HitsCount >= TotalDecks;

        public Board()
        {
            FillWater();
            PlaceAllShips();
        }

        public char GetCell(int row, int col, bool HideShips = false)
        {
            char cell = _grid[row, col];
            if (HideShips & cell == 'S') return '~';
            return cell;
        }

        // Главный метод выстрела по этому полю
        public ShotResult Shoot(int row, int col)
        {
            if (_grid[row, col] == 'X' || _grid[row, col] == '*')
                return ShotResult.AlreadyShot;

            if (_grid[row, col] == 'S')
            {
                _grid[row, col] = 'X';
                HitsCount++;

                if (IsShipDestroyed(row, col, out var shipCells))
                {
                    MarkAroundDestroyedShip(shipCells);
                    return ShotResult.Destroyed;
                }

                return ShotResult.Hit;
            }

            _grid[row, col] = '*';
            return ShotResult.Miss;
        }

        private void FillWater()
        {
            for (int r = 0; r < 10; r++)
                for (int c = 0; c < 10; c++)
                    _grid[r, c] = '~';
        }

        private void PlaceAllShips()
        {
            int[] shipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
            foreach (int size in shipSizes)
                PlaceSingleShip(size);
        }

        private void PlaceSingleShip(int size)
        {
            while (true)
            {
                int row = Random.Shared.Next(0, 10);
                int col = Random.Shared.Next(0, 10);
                bool isHorizontal = Random.Shared.Next(0, 2) == 0;

                if (CanPlaceShip(row, col, size, isHorizontal))
                {
                    for (int i = 0; i < size; i++)
                    {
                        int r = isHorizontal ? row : row + i;
                        int c = isHorizontal ? col + i : col;
                        _grid[r, c] = 'S';
                    }
                    return;
                }
            }
        }

        private bool CanPlaceShip(int startRow, int startCol, int size, bool isHorizontal)
        {
            if (isHorizontal && startCol + size > 10) return false;
            if (!isHorizontal && startRow + size > 10) return false;

            for (int i = 0; i < size; i++)
            {
                int r = isHorizontal ? startRow : startRow + i;
                int c = isHorizontal ? startCol + i : startCol;

                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int checkRow = r + dr;
                        int checkCol = c + dc;

                        if (checkRow >= 0 && checkRow < 10 && checkCol >= 0 && checkCol < 10)
                        {
                            if (_grid[checkRow, checkCol] == 'S') return false;
                        }
                    }
                }
            }
            return true;
        }

        private bool IsShipDestroyed(int hitRow, int hitCol, out List<(int r, int c)> shipCells)
        {
            shipCells = new List<(int r, int c)> { (hitRow, hitCol) };
            int[] dRow = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            for (int dir = 0; dir < 4; dir++)
            {
                int r = hitRow + dRow[dir];
                int c = hitCol + dCol[dir];

                while (r >= 0 && r < 10 && c >= 0 && c < 10 && (_grid[r, c] == 'S' || _grid[r, c] == 'X'))
                {
                    if (_grid[r, c] == 'S') return false;

                    shipCells.Add((r, c));
                    r += dRow[dir];
                    c += dCol[dir];
                }
            }
            return true;
        }

        private void MarkAroundDestroyedShip(List<(int r, int c)> shipCells)
        {
            foreach (var cell in shipCells)
            {
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int r = cell.r + dr;
                        int c = cell.c + dc;

                        if (r >= 0 && r < 10 && c >= 0 && c < 10 && _grid[r, c] == '~')
                            _grid[r, c] = '*';
                    }
                }
            }
        }
    }
}
