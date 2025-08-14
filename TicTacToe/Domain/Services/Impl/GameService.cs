using System;
using System.Drawing;
using TicTacToe.Common.Enums;
using TicTacToe.DataSource.Service;
using TicTacToe.Domain.Models;

namespace TicTacToe.Domain.Services.Impl;

public class GameService(IDataService dataService) : IGameService
{
    private readonly IDataService _dataService = dataService;
    private const int _fieldSize = Options.Options.FieldSize;
    private bool _isSecondMove = false;

    public GameState IsGameOver(GameSession session)
    {
        if (session?.GameField?.Field is null)
            throw new ArgumentNullException(nameof(session), "Session is corrupted.");

        var field = session.GameField;

        bool diag1WinX = true;
        bool diag1WinO = true;
        bool diag2WinX = true;
        bool diag2WinO = true;
        bool hasFreeCells = false;

        for (int y = 0; y < _fieldSize; y++)
        {
            bool rowWinX = true, rowWinO = true;
            bool colWinX = true, colWinO = true;

            for (int x = 0; x < _fieldSize; x++)
            {
                // Check row
                if (field[y, x] != Cell.X) rowWinX = false;
                if (field[y, x] != Cell.O) rowWinO = false;

                // Check col
                if (field[x, y] != Cell.X) colWinX = false;
                if (field[x, y] != Cell.O) colWinO = false;

                // Check free cells
                if (field[y, x] == Cell.None) hasFreeCells = true;
            }

            if (rowWinX || colWinX) return GameState.XWinner;
            if (rowWinO || colWinO) return GameState.OWinner;

            // Check diagonals
            if (field[y, y] != Cell.X) diag1WinX = false;
            if (field[y, y] != Cell.O) diag1WinO = false;
            if (field[y, _fieldSize - 1 - y] != Cell.X) diag2WinX = false;
            if (field[y, _fieldSize - 1 - y] != Cell.O) diag2WinO = false;
        }

        if (diag1WinX || diag2WinX) return GameState.XWinner;
        if (diag1WinO || diag2WinO) return GameState.OWinner;

        return hasFreeCells ? GameState.Playing : GameState.Draw;
    }


    public bool ValidateSession(GameSession newSession)
    {
        if (newSession?.GameField?.Field is null)
            throw new ArgumentNullException(nameof(newSession), "Session is corrupted.");

        var savedSession = _dataService.GetSession(newSession.Id);

        if (savedSession?.GameField is null) return false;

        if (newSession.Id != savedSession.Id) return false;
        if (newSession.PlayerSide != savedSession.PlayerSide) return false;
        if (newSession.GameDifficulty != savedSession.GameDifficulty) return false;

        return ValidateGameField(newSession);
    }


    public bool ValidateGameField(GameSession session)
    {
        if (session?.GameField?.Field is null)
            throw new ArgumentNullException(nameof(session), "Session is corrupted.");


        var previousSession = _dataService.GetSession(session.Id);

        if (previousSession is null) return false;

        var previousField = previousSession.GameField;
        var newField = session.GameField;
        int differences = 0;

        for (int y = 0; y < _fieldSize; y++)
        {
            for (int x = 0; x < _fieldSize; x++)
            {
                var previousCell = previousField[y, x];
                var newCell = newField[y, x];

                if (previousCell != Cell.None && previousCell != newCell)
                    return false;

                if (previousCell != newCell)
                {
                    if (++differences > 1)
                        return false;
                }
            }
        }

        return true;
    }


    public void MakeMove(GameSession session)
    {
        if (session?.GameField?.Field is null)
            throw new ArgumentNullException(nameof(session), "Session is corrupted.");

        if ((session.GameState = IsGameOver(session)) != GameState.Playing)
        {
            session.WinningCells = GetWinningCombination(session);
            return;
        }

        Cell playerSymbol = session.PlayerSide == Player.PlayerX
                ? Cell.O
                : Cell.X;

        Move? bestMove = null;

        if (session.GameDifficulty == GameDifficulty.Easy)
        {
            bestMove = GetMoveForEasyDifficulty(session);
        }
        else if (session.GameDifficulty == GameDifficulty.Medium)
        {
            bestMove = GetMoveForMediumDifficulty(session);
        }
        else if (session.GameDifficulty == GameDifficulty.Hard)
        {

            if (GetAvailableMoves(session).Count >= 8)
            {
                var goodMoves = GetGoodMoves(session);
                var random = new Random();
                bestMove = goodMoves.ElementAt(random.Next(goodMoves.Count));
            }
            else
            {
                (bestMove, _) = Minimax(session, isMax: true, playerSymbol, 0);
            }
        }
        else if (session.GameDifficulty == GameDifficulty.TwoPlayers)
        {
            session.PlayerSide = session.PlayerSide == Player.PlayerX
                ? Player.PlayerO
                : Player.PlayerX;
        }

        if (bestMove is not null)
        {
            session.GameField[bestMove.Y, bestMove.X] = playerSymbol;
        }

        if ((session.GameState = IsGameOver(session)) != GameState.Playing)
        {
            session.WinningCells = GetWinningCombination(session);
            return;
        }

        _dataService.SaveSession(session);
    }


    private static Move? GetMoveForEasyDifficulty(GameSession session)
    {
        var availableMoves = GetAvailableMoves(session);
        var random = new Random();

        return availableMoves.ElementAt(random.Next(availableMoves.Count));
    }


    private Move? GetMoveForMediumDifficulty(GameSession session)
    {
        var availableMoves = GetAvailableMoves(session);
        var random = new Random();

        if (_isSecondMove)
        {
            _isSecondMove = false;
            Cell playerSymbol = session.PlayerSide == Player.PlayerX
                ? Cell.X
                : Cell.O;
            (Move? move, _) = Minimax(session, isMax: true, playerSymbol, 0);
            return move;
        }

        _isSecondMove = true;
        return availableMoves.OrderBy(_ => random.Next()).First();
    }


    private static HashSet<Move> GetGoodMoves(GameSession session)
    {
        var field = session.GameField;
        var goodMoves = new HashSet<Move>();

        for (int i = 0; i < _fieldSize; i++)
        {
            if (field[i, i] == Cell.None)
                goodMoves.Add(new(i, i));
            else if (field[i, _fieldSize - 1 - i] == Cell.None)
                goodMoves.Add(new(i, _fieldSize - 1 - i));
        }

        return goodMoves;
    }


    private (Move? move, int score) Minimax(GameSession session, bool isMax, Cell playerSymbol, int depth)
    {
        var gameState = IsGameOver(session);

        if (gameState != GameState.Playing)
        {
            return (null, GetScore(gameState, playerSymbol, depth));
        }

        depth++;
        var field = session.GameField;
        var availableMoves = GetAvailableMoves(session);

        int score;
        List<int> scores = [];
        HashSet<Move> moves = [];

        foreach (var move in availableMoves)
        {
            if (isMax)
            {
                field[move.Y, move.X] = playerSymbol;
                (_, score) = Minimax(session, isMax: false, playerSymbol, depth);
                field[move.Y, move.X] = Cell.None;
            }
            else
            {
                field[move.Y, move.X] = playerSymbol == Cell.X
                    ? Cell.O
                    : Cell.X;
                (_, score) = Minimax(session, isMax: true, playerSymbol, depth);
                field[move.Y, move.X] = Cell.None;
            }
            scores.Add(score);
            moves.Add(move);
        }

        int finalScore = isMax ? scores.Max() : scores.Min();
        var random = new Random();

        var bestMove = moves
            .Select((move, i) => (move, score: scores[i]))
            .Where(x => x.score == finalScore)
            .OrderBy(_ => random.Next())
            .First().move;

        return (bestMove, finalScore);
    }


    private static int GetScore(GameState gameState, Cell playerSymbol, int depth)
    {

        return gameState switch
        {
            GameState.XWinner when playerSymbol == Cell.X => 10 - depth,
            GameState.OWinner when playerSymbol == Cell.O => 10 - depth,

            GameState.XWinner when playerSymbol == Cell.O => depth - 10,
            GameState.OWinner when playerSymbol == Cell.X => depth - 10,
            _ => 0
        };
    }


    private static HashSet<Move> GetAvailableMoves(GameSession session)
    {
        var field = session.GameField;
        var moves = new HashSet<Move>();
        for (int y = 0; y < _fieldSize; y++)
        {
            for (int x = 0; x < _fieldSize; x++)
            {
                if (field[y, x] == Cell.None)
                    moves.Add(new Move(y, x));
            }
        }
        return moves;
    }

    public GameSession? CreateSession(GameSession session)
    {
        if (_dataService.SaveSession(session))
        {
            if (session.PlayerSide == Player.PlayerO)
            {
                MakeMove(session);
            }
            return session;
        }
        return null;
    }

    public GameSession? GetSession(Guid id) => _dataService.GetSession(id);
    public bool DeleteSession(Guid id) => _dataService.DeleteSession(id);


    private static List<Point>? GetWinningCombination(GameSession session)
    {
        var field = session.GameField;

        for (int x = 0; x < 3; x++)
        {
            if (field[0, x] != 0 && field[0, x] == field[1, x] && field[1, x] == field[2, x])
            {
                return [new Point(0, x),
                        new Point(1, x),
                        new Point(2, x)];
            }
        }

        for (int y = 0; y < 3; y++)
        {
            if (field[y, 0] != 0 && field[y, 0] == field[y, 1] && field[y, 1] == field[y, 2])
            {
                return [new Point( y, 0),
                        new Point(y, 1),
                        new Point(y, 2)];
            }
        }

        if (field[0, 0] != 0 && field[0, 0] == field[1, 1] && field[1, 1] == field[2, 2])
        {
            return [new Point( 0, 0),
                    new Point(1, 1),
                    new Point(2, 2)];
        }

        if (field[2, 0] != 0 && field[2, 0] == field[1, 1] && field[1, 1] == field[0, 2])
        {
            return [new Point( 2, 0),
                    new Point(1, 1),
                    new Point(0, 2)];
        }

        return null;
    }

}
