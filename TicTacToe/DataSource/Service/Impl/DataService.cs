using TicTacToe.DataSource.Mappers;
using TicTacToe.DataSource.Repositories;
using TicTacToe.Domain.Models;

namespace TicTacToe.DataSource.Service.Impl;

public class DataService(IGameRepository gameRepository) : IDataService
{
    private readonly IGameRepository _gameRepository = gameRepository;


    public GameSession? GetSession(Guid id)
    {
        var session = _gameRepository.Get(id);

        return session?.FromDAO(id);
    }

    public bool SaveSession(GameSession session)
    {
        if (session is null) return false;

        return _gameRepository.Save(session.Id, session.ToDAO());
    }

    public bool DeleteSession(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Bad ID", nameof(id));

        if (!_gameRepository.DeleteSession(id))
            throw new InvalidOperationException($"Session with ID {id} was not found");

        return true;
    }

}
