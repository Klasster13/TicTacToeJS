using TicTacToe.DataSource.Models;
using TicTacToe.DataSource.Storage;

namespace TicTacToe.DataSource.Repositories.Impl;

public class GameRepository(IGameStorage gameStorage) : IGameRepository
{
    private readonly IGameStorage _gameStorage = gameStorage;

    public GameSessionDAO? Get(Guid id) => _gameStorage.GetSession(id);

    public bool Save(Guid id, GameSessionDAO session) => _gameStorage.SaveSession(id, session);

    public bool DeleteSession(Guid id) => _gameStorage.DeleteSession(id);
}
