using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using RsmcSharp;

namespace ReversiCLI;

internal static class Program
{
    private static void Main()
    {
        // first setup
        var currentPlayer = Player.Black;
        var board = Rsmc.StartPosition;
        var currentState = Rsmc.GetGameState(board);

        do
        {
            // game loop
            var validMoves = Rsmc.GetValidMoves(board, currentPlayer);
            ShowGameState(currentState, board, validMoves, currentPlayer);

            // check if current player has moves
            if (validMoves.IsEmpty)
            {
                Console.WriteLine("No moves. Press Enter to pass move...");
                Console.ReadLine();
            }
            else
            {
                var move = AskMove(validMoves);
                board = Rsmc.ApplyMove(board, move, currentPlayer);
            }

            // toggle player and update game state info
            currentPlayer = currentPlayer.Opposite();
            currentState = Rsmc.GetGameState(board);
        } while (currentState.GameStatus == GameStatus.Continue);

        // game ended, no valid moves -- show result
        ShowGameState(currentState, board, default);
    }

    private static void ShowGameState(GameState gameState, Board board, BitBoard validMoves,
        Player? currentPlayer = null)
    {
        var render =
            $"Black score: {gameState.Score.BlackScore}\n" +
            $"White score: {gameState.Score.WhiteScore}\n" +
            RenderBoard(board, validMoves) +
            "X - Black, O - White\n" +
            $"Status: {gameState.GameStatus.ToString()}\n" +
            (currentPlayer.HasValue ? $"Player to move: {currentPlayer.Value}\n" : "");

        Console.Clear();
        Console.WriteLine(render);
    }

    private static BitCell AskMove(BitBoard validMoves)
    {
        var errMsg = $"Coord must be a number between 0 and {Board.Size - 1}!";
        while (true)
        {
            var x = AskNumber<sbyte>("Enter x: ", errMsg, 0, Board.Size - 1);
            var y = AskNumber<sbyte>("Enter y: ", errMsg, 0, Board.Size - 1);

            var move = new BitCell(x, y);
            if (validMoves.Contains(move))
            {
                return move;
            }

            Console.WriteLine("Invalid move!");
        }
    }

    private static T AskNumber<T>(
        string askMsg,
        string errMsg,
        T minValue,
        T maxValue
    ) where T : INumber<T>
    {
        while (true)
        {
            Console.Write(askMsg);
            var input = Console.ReadLine() ?? throw new EndOfStreamException("Unexpected EOF.");
            if (T.TryParse(input, CultureInfo.InvariantCulture, out var number) && // input is a number
                number >= minValue && number <= maxValue) // input is in bounds
            {
                return number;
            }

            Console.WriteLine(errMsg);
        }
    }

    private static string RenderBoard(Board board, BitBoard validMoves)
    {
        var builder = new StringBuilder();
        for (var y = 0; y < Board.Size; ++y)
        {
            for (var x = 0; x < Board.Size; ++x)
            {
                var cell = new BitCell(x, y);
                var content = board[cell];
                var cellRender = content switch
                {
                    BoardCell.Empty => validMoves.Contains(cell) ? "*" : ".",
                    BoardCell.Black => "X",
                    BoardCell.White => "O",
                    _ => throw new UnreachableException($"Invalid BoardCell value: {(int)content}")
                };
                builder.Append($" {cellRender} ");
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }
}
