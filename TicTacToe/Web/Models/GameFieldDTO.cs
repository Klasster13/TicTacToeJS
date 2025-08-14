using System.ComponentModel.DataAnnotations;
using TicTacToe.Common.Enums;

namespace TicTacToe.Web.Models;

public class GameFieldDTO
{
    [Required]
    public List<List<Cell>> Field { get; set; } = null!;
}
