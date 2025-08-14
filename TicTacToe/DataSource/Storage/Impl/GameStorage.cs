using System.Collections.Concurrent;
using TicTacToe.DataSource.Models;

namespace TicTacToe.DataSource.Storage.Impl;

public class GameStorage : IGameStorage
{
    private readonly ConcurrentDictionary<Guid, GameSessionDAO> _storage = [];


    public GameSessionDAO? GetSession(Guid id)
    {
        return _storage.GetValueOrDefault(id);
    }


    public bool SaveSession(Guid id, GameSessionDAO session)
    {
        if (session == null || id == Guid.Empty)
            return false;

        _storage.AddOrUpdate(id, session, (id, existing) => session);
        return true;
    }

    public bool DeleteSession(Guid id) => _storage.Remove(id, out _);
}
