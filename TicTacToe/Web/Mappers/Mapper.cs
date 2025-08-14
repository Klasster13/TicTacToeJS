using TicTacToe.Common.Enums;
using TicTacToe.Domain.Models;
using TicTacToe.Web.Models;

namespace TicTacToe.Web.Mappers;

public static class GameSessionDTOMapper
{
    public static GameSessionDTO ToDTO(this GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session, nameof(session));

        return new GameSessionDTO
        {
            Id = session.Id,
            GameDifficulty = session.GameDifficulty,
            PlayerSide = session.PlayerSide,
            GameField = session.GameField.ToDTO(),
            GameState = session.GameState,
            WinningCells = session.WinningCells
        };
    }

    public static GameSession FromDTO(this GameSessionDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto, nameof(dto));

        return new GameSession
        {
            Id = dto.Id,
            GameDifficulty = dto.GameDifficulty,
            PlayerSide = dto.PlayerSide,
            GameField = dto.GameField.FromDTO(),
            GameState = dto.GameState ?? GameState.Playing
        };
    }
}

public static class GameFieldDTOMapper
{
    public static GameFieldDTO ToDTO(this GameField field)
    {
        return new GameFieldDTO
        {
            Field = field.Field
        };
    }

    public static GameField FromDTO(this GameFieldDTO? dao)
    {
        return dao?.Field is null ? new GameField() : new GameField { Field = dao.Field };
    }
}


public static class CreateGameDTOMapper
{
    public static GameSession FromDTO(this CreateSessionDTO dto)
    {
        return new GameSession
        {
            Id = dto.Id ?? Guid.NewGuid(),
            GameField = new GameField(),
            GameDifficulty = dto.GameDifficulty,
            PlayerSide = dto.PlayerSide,
            GameState = GameState.Playing
        };
    }
}