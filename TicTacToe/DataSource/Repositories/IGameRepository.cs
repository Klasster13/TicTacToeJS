using TicTacToe.DataSource.Models;

namespace TicTacToe.DataSource.Repositories;

public interface IGameRepository
{
    GameSessionDAO? Get(Guid id);
    bool Save(Guid id, GameSessionDAO session);
    bool DeleteSession(Guid id);
}
