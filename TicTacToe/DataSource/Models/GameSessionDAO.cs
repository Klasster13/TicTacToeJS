using TicTacToe.Common.Enums;

namespace TicTacToe.DataSource.Models;

public class GameSessionDAO
{
    public GameFieldDAO GameField { get; set; } = null!;
    public GameDifficulty GameDifficulty { get; set; }
    public Player PlayerSide { get; set; }
    public GameState GameState { get; set; }
}
