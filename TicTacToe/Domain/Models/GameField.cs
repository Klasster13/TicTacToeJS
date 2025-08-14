using TicTacToe.Common.Enums;

namespace TicTacToe.Domain.Models;

public class GameField
{
    public List<List<Cell>> Field { get; set; } = null!;

    public GameField()
    {
        Field = Enumerable.Range(0, 3)
            .Select(_ => Enumerable.Repeat(Cell.None, 3).ToList())
            .ToList();
    }

    public Cell this[int y, int x]
    {
        get => Field[y][x];
        set => Field[y][x] = value;
    }
}