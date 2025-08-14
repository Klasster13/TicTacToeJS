using TicTacToe.Domain.Models;

namespace TicTacToe.DataSource.Service;

public interface IDataService
{
    GameSession? GetSession(Guid id);
    bool SaveSession(GameSession session);
    bool DeleteSession(Guid id);
}
