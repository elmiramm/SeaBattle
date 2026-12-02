namespace SeaBattle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Board playerBoard = new Board();
            Board botBoard = new Board();
            BotAI bot = new BotAI();

            string message = "Ваш ход! Введите координаты (например, Б4 или B4):";

            while (!playerBoard.AllShipsDestroy && !botBoard.AllShipsDestroy)
            {
                Console.Clear();
                PrintBothBoards(playerBoard, botBoard);

                Console.WriteLine($"\nСчет — Вы: {botBoard.HitsCount}/20 | Бот: {playerBoard.HitsCount}/20");
                Console.WriteLine(message);
                Console.Write("Ваш выстрел: ");

                string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (!TryParseCoordinates(input, out int row, out int col))
                {
                    message = "Ошибка! Введите букву (А-К или A-J) и число (1-10), например: В5";
                    continue;
                }

                ShotResult result = botBoard.Shoot(row, col);

                switch (result)
                {
                    case ShotResult.Destroyed:
                        message = $"УБИТ! Вы потопили корабль на {input}! Стреляйте еще раз.";
                        break;
                    case ShotResult.Hit:
                        message = $"РАНИЛ по {input}! Стреляйте еще раз.";
                        break;
                    case ShotResult.Miss:
                        string botLog = bot.MakeTurn(playerBoard);
                        message = $"Вы промахнулись ({input}).\n{botLog}";
                        break;
                    case ShotResult.AlreadyShot:
                        message = $"Вы уже стреляли в {input}! Выберите другую клетку.";
                        break;
                }
            }

            Console.Clear();
            PrintBothBoards(playerBoard, botBoard, revealBotShips: true);

            Console.WriteLine(botBoard.AllShipsDestroy
                ? "\nПОБЕДА! Вы разгромили флот компьютера!"
                : "\nПОРАЖЕНИЕ! Компьютер потопил все ваши корабли.");
        }

        static bool TryParseCoordinates(string input, out int row, out int col)
        {
            row = -1;
            col = -1;

            if (input.Length < 2 || input.Length > 3) return false;

            string rusLetters = "АБВГДЕЖЗИК";
            string engLetters = "ABCDEFGHIJ";

            char letter = input[0];
            col = rusLetters.IndexOf(letter);
            if (col == -1) col = engLetters.IndexOf(letter);

            if (col == -1) return false;
            if (!int.TryParse(input.Substring(1), out int rowNumber)) return false;
            if (rowNumber < 1 || rowNumber > 10) return false;

            row = rowNumber - 1;
            return true;
        }

        static void PrintBothBoards(Board playerBoard, Board botBoard, bool revealBotShips = false)
        {
            Console.WriteLine("        ВАШЕ ПОЛЕ                  ПОЛЕ ПРОТИВНИКА");
            Console.WriteLine("   А Б В Г Д Е Ж З И К          А Б В Г Д Е Ж З И К");

            for (int row = 0; row < 10; row++)
            {
                // Левое поле (ваше)
                Console.Write($"{row + 1:D2} ");
                for (int col = 0; col < 10; col++)
                {
                    char cell = playerBoard.GetCell(row, col);
                    PrintColoredCell(cell);
                }

                Console.Write("      "); // Отступ между полями

                // Правое поле (бота)
                Console.Write($"{row + 1:D2} ");
                for (int col = 0; col < 10; col++)
                {
                    char cell = botBoard.GetCell(row, col, HideShips: !revealBotShips);
                    PrintColoredCell(cell);
                }

                Console.WriteLine();
            }
        }

        // Метод для отрисовки одной клетки нужным цветом
        static void PrintColoredCell(char cell)
        {
            Console.ForegroundColor = cell switch
            {
                '~' => ConsoleColor.DarkCyan,  // Вода — темно-голубая
                'S' => ConsoleColor.Green,     // Целый корабль — зеленый
                'X' => ConsoleColor.Red,       // Попадание — ярко-красный
                '*' => ConsoleColor.DarkGray,  // Промах — тускло-серый
                _ => ConsoleColor.White        // Любой другой символ (на всякий случай)
            };

            Console.Write(cell + " ");
            Console.ResetColor(); // Обязательно сбрасываем цвет обратно!
        }
    }
}