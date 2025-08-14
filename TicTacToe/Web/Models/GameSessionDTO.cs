using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using TicTacToe.Common.Enums;

namespace TicTacToe.Web.Models;

public class GameSessionDTO
{
    /// <summary>
    /// Game ID, can't be empty or null
    /// </summary>
    [NotNull]
    public Guid Id { get; set; }

    /// <summary>
    /// Game field
    /// </summary>
    public GameFieldDTO GameField { get; set; } = null!;

    /// <summary>
    /// 0 - Easy, 1 - Medium, 2 - Hard, 3 - TwoPlayers
    /// </summary>
    [Required]
    [AllowedValues([GameDifficulty.Easy,
                    GameDifficulty.Medium,
                    GameDifficulty.Hard,
                    GameDifficulty.TwoPlayers],
                    ErrorMessage = "Not allowed value for GameDifficulty")]
    public GameDifficulty GameDifficulty { get; set; }

    /// <summary>
    /// 0 - X, 1 - O
    /// </summary>
    [Required]
    [AllowedValues([Player.PlayerX, Player.PlayerO], ErrorMessage = "Not allowed value for Player")]
    public Player PlayerSide { get; set; }

    /// <summary>
    /// 0 - Playing, 1 - Draw, 2 - X win, 3 - O win
    /// </summary>
    [AllowedValues([Common.Enums.GameState.Playing,
                    Common.Enums.GameState.Draw,
                    Common.Enums.GameState.XWinner,
                    Common.Enums.GameState.OWinner,
                    null],
                    ErrorMessage = "Not allowed value for GameState")]
    public GameState? GameState { get; set; }

    /// <summary>
    /// Can be null, exxist only if GameState != 0
    /// </summary>
    public List<Point>? WinningCells { get; set; }
}
