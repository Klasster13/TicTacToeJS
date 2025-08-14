using System.Drawing;
using TicTacToe.Common.Enums;

namespace TicTacToe.Domain.Models;

public class GameSession
{
    public Guid Id { get; set; }
    public GameField GameField { get; set; } = null!;
    public GameDifficulty GameDifficulty { get; set; }
    public Player PlayerSide { get; set; }
    public GameState GameState { get; set; }
    public List<Point>? WinningCells { get; set; }
}
