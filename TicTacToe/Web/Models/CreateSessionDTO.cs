using System.ComponentModel.DataAnnotations;
using TicTacToe.Common.Enums;

namespace TicTacToe.Web.Models;

public class CreateSessionDTO
{
    /// <summary>
    /// Null for new session, not null after game restart
    /// </summary>
    public Guid? Id { get; set; }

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
}
