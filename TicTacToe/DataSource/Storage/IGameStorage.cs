using TicTacToe.DataSource.Models;

namespace TicTacToe.DataSource.Storage;

public interface IGameStorage
{
    GameSessionDAO? GetSession(Guid id);
    bool SaveSession(Guid id, GameSessionDAO session);
    bool DeleteSession(Guid id);
}
