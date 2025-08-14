using TicTacToe.Common.Enums;

namespace TicTacToe.DataSource.Models;

public class GameFieldDAO
{
    public List<List<Cell>> Field { get; set; } = null!;
}
