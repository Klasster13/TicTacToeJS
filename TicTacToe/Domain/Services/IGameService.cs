using TicTacToe.Common.Enums;
using TicTacToe.Domain.Models;

namespace TicTacToe.Domain.Services;

public interface IGameService
{

    GameSession? CreateSession(GameSession session);
    GameSession? GetSession(Guid id);
    bool DeleteSession(Guid id);
    void MakeMove(GameSession session);
    bool ValidateSession(GameSession newSession);
    bool ValidateGameField(GameSession session);
    GameState IsGameOver(GameSession session);
}
