using Microsoft.AspNetCore.Mvc;
using TicTacToe.Web.Models;

namespace TicTacToe.Web.Controllers;

public interface IWebController
{
    ActionResult<GameSessionDTO> CreateSession(CreateSessionDTO gameSessionDTO);
    IActionResult DeleteSession(Guid id);
    ActionResult<GameSessionDTO> GetSession(Guid id);
    IActionResult MakeMove(Guid id, GameSessionDTO gameSessionDTO);
}
