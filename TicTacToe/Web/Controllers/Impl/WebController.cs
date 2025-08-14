using Microsoft.AspNetCore.Mvc;
using TicTacToe.Domain.Services;
using TicTacToe.Web.Mappers;
using TicTacToe.Web.Models;

namespace TicTacToe.Web.Controllers.Impl;


[ApiController]
[Route("game")]
public class WebController(IGameService gameService) : ControllerBase, IWebController
{
    private readonly IGameService _gameService = gameService;


    /// <summary>
    /// Get session by id
    /// </summary>
    /// <param name="id">Session ID</param>
    /// <returns></returns>
    /// <remarks>
    /// Sample request:
    /// GET /game/a3d4e5f6-7890-1234-b567-c89012345678
    /// {}
    /// </remarks>
    /// <responce code="200">Success</responce>
    /// <responce code="400">Bad ID</responce>
    /// <responce code="404">Session with id was not found</responce>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GameSessionDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GameSessionDTO> GetSession(Guid id)
    {
        var session = _gameService.GetSession(id);
        if (session is null)
            return NotFound($"Game session with ID {id} not found");

        return Ok(session.ToDTO());
    }


    /// <summary>
    /// Create new session
    /// </summary>
    /// <param name="newSessionDTO">New data</param>
    /// <returns>Newly created session data</returns>
    /// <remarks>
    /// Sample request:
    /// POST /game/
    /// {
    ///     "gameDifficulty":1,
    ///     "playerSide":0
    /// }
    /// </remarks>
    /// <responce code="201">Create was successful</responce>
    /// <responce code="400">Bad data</responce>
    /// <responce code="500">Internal server error</responce>
    [HttpPost]
    [ProducesResponseType(typeof(GameSessionDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<GameSessionDTO> CreateSession([FromBody] CreateSessionDTO newSessionDTO)
    {
        try
        {
            var session = _gameService.CreateSession(newSessionDTO.FromDTO());

            if (session is null)
                return StatusCode(500, "Internal server error");

            var dto = session.ToDTO();

            return CreatedAtAction(
                nameof(GetSession),
                new { id = session.Id },
                dto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }



    /// <summary>
    /// Making next move in TicTacToe game
    /// </summary>
    /// <param name="id">Game id</param>
    /// <param name="gameSessionDTO">Game data</param>
    /// <returns>Updated session after moving</returns>
    /// <remarks>
    /// Sample request:
    /// POST /game/88079ab6-3ff3-45e9-8adc-5965f3f3ee77
    /// {
    ///     "id":"88079ab6-3ff3-45e9-8adc-5965f3f3ee77",
    ///     "gameField":{"field":[[0,0,0],[0,0,0],[0,0,1]]},
    ///     "playerSide":0,
    ///     "gameDifficulty":1
    /// }
    /// </remarks>
    /// <responce code="200">Move was successful</responce>
    /// <responce code="400">Data is corrupted</responce>
    /// <responce code="404">Session with id was not found</responce>
    [HttpPost("{id}")]
    [ProducesResponseType(typeof(GameSessionDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult MakeMove(
        Guid id,
        [FromBody]
        GameSessionDTO gameSessionDTO)
    {
        if (gameSessionDTO?.GameField?.Field is null)
        {
            return BadRequest("Data is corrupted.");
        }
        else if (Guid.Empty == id)
        {
            return BadRequest("Bad id");
        }
        else if (_gameService.GetSession(id) is null)
        {
            return NotFound($"No session found for {id}");
        }

        var newSession = gameSessionDTO.FromDTO();

        if (!_gameService.ValidateSession(newSession))
        {
            return BadRequest("Session is corrupted");
        }
        else if (!_gameService.ValidateGameField(newSession))
        {
            return BadRequest("Field is invalid.");
        }

        _gameService.MakeMove(newSession);

        return Ok(newSession.ToDTO());
    }


    /// <summary>
    /// Delete session by ID
    /// </summary>
    /// <param name="id">Session ID</param>
    /// <returns></returns>
    /// <remarks>
    /// Sample request:
    /// DELETE /game/a3d4e5f6-7890-1234-b567-c89012345678
    /// {}
    /// </remarks>
    /// <responce code="204">Delete was successful</responce>
    /// <responce code="400">Bad ID</responce>
    /// <responce code="404">Session was not found</responce>
    /// <responce code="500">Internal server error</responce>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult DeleteSession(Guid id)
    {
        try
        {
            _gameService.DeleteSession(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error");
        }
    }
}
