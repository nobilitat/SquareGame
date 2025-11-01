using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

namespace SquareGame
{
    public class Player
    {
        public string Type { get; set; } = string.Empty;
        public char Color { get; set; }
    }

    public class SquareGame
    {
        private char[,] board;
        private int size;
        private Player[] players;
        private int currentPlayerIndex;
        private bool gameStarted;
        private int movesCount;
        private int maxMoves;
        private Random random;

        public SquareGame()
        {
            random = new Random();
        }

        public void StartGame(int n, Player u1, Player u2)
        {
            size = n;
            board = new char[n, n];
            players = new Player[] { u1, u2 };
            currentPlayerIndex = 0;
            gameStarted = true;
            movesCount = 0;
            maxMoves = n * n;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    board[i, j] = ' ';
                }
            }

            Console.WriteLine("New game started");

            if (players[0].Type == "comp")
            {
                MakeComputerMove();
            }
        }

        public bool MakeMove(int x, int y)
        {
            if (!gameStarted)
            {
                Console.WriteLine("Error: Game not started");
                return false;
            }

            if (x < 0 || x >= size || y < 0 || y >= size)
            {
                Console.WriteLine("Error: Invalid coordinates");
                return false;
            }

            if (board[y, x] != ' ')
            {
                Console.WriteLine("Error: Cell already occupied");
                return false;
            }

            Player currentPlayer = players[currentPlayerIndex];
            board[y, x] = currentPlayer.Color;
            movesCount++;

            Console.WriteLine($"{currentPlayer.Color} ({x}, {y})");

            if (CheckWin(x, y, currentPlayer.Color))
            {
                Console.WriteLine($"Game finished. {currentPlayer.Color} wins!");
                gameStarted = false;
                return true;
            }

            if (movesCount >= maxMoves)
            {
                Console.WriteLine("Game finished. Draw");
                gameStarted = false;
                return true;
            }

            currentPlayerIndex = (currentPlayerIndex + 1) % 2;
            return true;
        }

        public void MakeComputerMove()
        {
            if (!gameStarted) return;

            var emptyCells = new List<(int x, int y)>();
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (board[y, x] == ' ')
                    {
                        emptyCells.Add((x, y));
                    }
                }
            }

            if (emptyCells.Count > 0)
            {
                var move = emptyCells[random.Next(emptyCells.Count)];
                MakeMove(move.x, move.y);

                if (gameStarted && players[currentPlayerIndex].Type == "comp")
                {
                    Thread.Sleep(100);
                    MakeComputerMove();
                }
            }
        }

        private bool CheckWin(int x, int y, char color)
        {
            for (int squareSize = 2; squareSize <= size; squareSize++)
            {
                for (int dy = -squareSize + 1; dy <= 0; dy++)
                {
                    for (int dx = -squareSize + 1; dx <= 0; dx++)
                    {
                        int startX = x + dx;
                        int startY = y + dy;

                        if (startX >= 0 && startY >= 0 &&
                            startX + squareSize <= size &&
                            startY + squareSize <= size)
                        {
                            if (CheckSquare(startX, startY, squareSize, color))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool CheckSquare(int startX, int startY, int squareSize, char color)
        {
            for (int i = 0; i < squareSize; i++)
            {
                if (board[startY, startX + i] != color) return false;
                if (board[startY + squareSize - 1, startX + i] != color) return false;
                if (board[startY + i, startX] != color) return false;
                if (board[startY + i, startX + squareSize - 1] != color) return false;
            }
            return true;
        }

        public void DisplayHelp()
        {
            Console.WriteLine(@"
Доступные команды:
GAME N, U1, U2 - Начать новую игру
    N - размер доски, целое число > 2
    U1, U2 - параметры игроков в формате ""TYPE C""
        TYPE: 'user' или 'comp'
        C: 'W' (белые) или 'B' (черные)
MOVE X, Y - Сделать ход, X, Y - координаты (0-based)
EXIT - Выйти из игры
HELP - Показать доступные команды (данный текст)
            ");
        }

        public void ProcessCommand(string input)
        {
            string command = input.Trim().ToUpper();

            if (command == "EXIT")
            {
                Console.WriteLine("Goodbye!");
                Environment.Exit(0);
            }

            if (command == "HELP")
            {
                DisplayHelp();
                return;
            }

            if (command.StartsWith("GAME"))
            {
                var match = Regex.Match(input, @"GAME\s+(\d+)\s*,\s*([^,]+)\s*,\s*([^,]+)", RegexOptions.IgnoreCase);
                if (!match.Success)
                {
                    Console.WriteLine("Incorrect command");
                    return;
                }

                if (!int.TryParse(match.Groups[1].Value, out int n) || n <= 2)
                {
                    Console.WriteLine("Error: Board size must be greater than 2");
                    return;
                }

                Player? ParsePlayer(string playerStr)
                {
                    var playerParts = playerStr.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (playerParts.Length != 2)
                        return null;

                    string type = playerParts[0].ToLower();
                    string colorStr = playerParts[1].ToUpper();

                    if (type != "user" && type != "comp")
                        return null;
                    if (colorStr != "W" && colorStr != "B")
                        return null;

                    return new Player { Type = type, Color = colorStr[0] };
                }

                Player? u1 = ParsePlayer(match.Groups[2].Value);
                Player? u2 = ParsePlayer(match.Groups[3].Value);

                if (u1 == null || u2 == null)
                {
                    Console.WriteLine("Incorrect command");
                    return;
                }

                StartGame(n, u1, u2);
                return;
            }

            if (command.StartsWith("MOVE"))
            {
                if (!gameStarted)
                {
                    Console.WriteLine("Error: Game not started");
                    return;
                }

                var match = Regex.Match(input, @"MOVE\s+(\d+)\s*,\s*(\d+)", RegexOptions.IgnoreCase);
                if (!match.Success || !int.TryParse(match.Groups[1].Value, out int x) || !int.TryParse(match.Groups[2].Value, out int y))
                {
                    Console.WriteLine("Incorrect command");
                    return;
                }

                if (MakeMove(x, y) && gameStarted && players[currentPlayerIndex].Type == "comp")
                {
                    System.Threading.Thread.Sleep(100);
                    MakeComputerMove();
                }
                return;
            }

            Console.WriteLine("Incorrect command");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SquareGame game = new SquareGame();
            Console.WriteLine("Square Game started. Type HELP for commands.");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                if (input == null) break;
                game.ProcessCommand(input);
            }
        }
    }
}