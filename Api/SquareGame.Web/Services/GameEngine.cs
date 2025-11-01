using SquareGame.Web.Models;
using System;
using System.Collections.Generic;

namespace SquareGame.Web.Services
{
    public class SquareGameEngine
    {
        private char[,] board;
        private int size;
        private char nextPlayerColor;

        public void InitializeBoard(int boardSize, string boardData, char playerColor)
        {
            size = boardSize;
            nextPlayerColor = playerColor;
            board = new char[size, size];

            for (int i = 0; i < boardData.Length; i++)
            {
                int row = i / size;
                int col = i % size;
                char cell = boardData[i];
                board[row, col] = cell == ' ' ? '\0' : cell;
            }
        }

        public SimpleMoveDto GetNextMove()
        {
            if (board == null)
            {
                throw new InvalidOperationException("Board not initialized");
            }

            var emptyCells = new List<(int x, int y)>();
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (board[y, x] == '\0')
                    {
                        emptyCells.Add((x, y));
                    }
                }
            }

            if (emptyCells.Count == 0)
            {
                throw new InvalidOperationException("No available moves");
            }

            var random = new Random();
            var move = emptyCells[random.Next(emptyCells.Count)];

            return new SimpleMoveDto
            {
                X = move.x,
                Y = move.y,
                Color = nextPlayerColor
            };
        }

        public GameStatusDto GetGameStatus()
        {
            if (board == null)
            {
                throw new InvalidOperationException("Board not initialized");
            }

            bool blackWins = CheckColorWin('b');
            bool whiteWins = CheckColorWin('w');

            if (blackWins)
            {
                return new GameStatusDto
                {
                    Status = GameStatus.Win,
                    Color = 'b',
                    Message = "Black wins"
                };
            }

            if (whiteWins)
            {
                return new GameStatusDto
                {
                    Status = GameStatus.Win,
                    Color = 'w',
                    Message = "White wins"
                };
            }

            bool isBoardFull = IsBoardFull();
            if (isBoardFull)
            {
                return new GameStatusDto
                {
                    Status = GameStatus.Draw,
                    Color = null,
                    Message = "Draw"
                };
            }

            return new GameStatusDto
            {
                Status = GameStatus.InProgress,
                Color = nextPlayerColor,
                Message = "Game in progress"
            };
        }

        private bool CheckColorWin(char color)
        {
            for (int squareSize = 2; squareSize <= size; squareSize++)
            {
                for (int y = 0; y <= size - squareSize; y++)
                {
                    for (int x = 0; x <= size - squareSize; x++)
                    {
                        if (CheckSquare(x, y, squareSize, color))
                        {
                            return true;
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

        private bool IsBoardFull()
        {
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (board[y, x] == '\0')
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}