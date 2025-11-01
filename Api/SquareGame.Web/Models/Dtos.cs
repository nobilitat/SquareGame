namespace SquareGame.Web.Models
{
    public class BoardDto
    {
        public int Size { get; set; }
        public string Data { get; set; }
        public char NextPlayerColor { get; set; }
    }

    public class SimpleMoveDto
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Color { get; set; }
    }

    public class GameStatusDto
    {
        public GameStatus Status { get; set; }
        public char? Color { get; set; }
        public string Message { get; set; }
    }

    public enum GameStatus
    {
        InProgress,
        Win,
        Draw
    }
}