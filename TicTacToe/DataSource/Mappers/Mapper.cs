using TicTacToe.DataSource.Models;
using TicTacToe.Domain.Models;

namespace TicTacToe.DataSource.Mappers;

public static class GameSessionDAOMapper
{
    public static GameSessionDAO ToDAO(this GameSession session)
    {
        return new GameSessionDAO
        {
            GameDifficulty = session.GameDifficulty,
            PlayerSide = session.PlayerSide,
            GameState = session.GameState,
            GameField = session.GameField.ToDAO(),
        };
    }

    public static GameSession FromDAO(this GameSessionDAO dao, Guid id)
    {
        return new GameSession
        {
            Id = id,
            GameDifficulty = dao.GameDifficulty,
            PlayerSide = dao.PlayerSide,
            GameState = dao.GameState,
            GameField = dao.GameField.FromDAO()
        };
    }
}

public static class GameFieldDAOMapper
{
    public static GameFieldDAO ToDAO(this GameField field)
    {
        return new GameFieldDAO
        {
            Field = field.Field
        };
    }

    public static GameField FromDAO(this GameFieldDAO dao)
    {
        return new GameField
        {
            Field = dao.Field
        };
    }
}