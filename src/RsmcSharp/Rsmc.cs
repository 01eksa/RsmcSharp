using System.Runtime.InteropServices;

namespace RsmcSharp;

/// <summary>
/// Provides a managed API wrapper and P/Invoke bindings for interacting with the native <c>rsmc</c> library.
/// </summary>
/// <remarks>
/// The native library is loaded and its version is checked on the first access to this class.
/// If the library cannot be found, a <see cref="DllNotFoundException"/> is thrown; if the version check fails,
/// an <see cref="UnsupportedVersionException"/> is thrown. Both are thrown from the static constructor,
/// so callers observe them as the <see cref="Exception.InnerException"/> of a <see cref="TypeInitializationException"/>,
/// and the failure is permanent for the lifetime of the process.
/// Configure the library location with <see cref="RsmcNative"/> before the first access.
/// </remarks>
public static partial class Rsmc
{
    static Rsmc()
    {
        NativeLoader.EnsureRegistered();
        try
        {
            NativeVersion = new RsmcVersion(Version());
        }
        catch (EntryPointNotFoundException)
        {
            throw new UnsupportedVersionException("Expected method rsmc_version not found in the native library.");
        }

        if (NativeVersion < MinimalVersion)
        {
            throw new UnsupportedVersionException(
                $"Version {NativeVersion} is too low. At least {MinimalVersion} expected.");
        }

        if (NativeVersion.Major > MinimalVersion.Major)
        {
            throw new UnsupportedVersionException(
                $"Major version {NativeVersion} is too high. v{MinimalVersion.Major}.X.X expected."
            );
        }

        StartPosition = rsmc_get_start_position();
    }

    /// <summary>
    /// Cached initial position of Reversi.
    /// </summary>
    public static Board StartPosition { get; }

    /// <summary>
    /// Minimal compatible version of the native rsmc library.
    /// </summary>
    /// <remarks>
    /// The native library is accepted if its version is not lower than this value
    /// and its major version is equal to the major version of this value.
    /// </remarks>
    public static RsmcVersion MinimalVersion { get; } = new(1, 0, 0);

    /// <summary>
    /// Cached version of the native rsmc library.
    /// </summary>
    /// <remarks>
    /// The version is decoded from the <see cref="uint"/> returned by the native <c>rsmc_version</c> function.
    /// </remarks>
    public static RsmcVersion NativeVersion { get; }

    private const string LibName = NativeLoader.LibraryName;

    [LibraryImport(LibName)]
    private static partial uint rsmc_version();


    [LibraryImport(LibName)]
    private static partial Board rsmc_get_start_position();

    [LibraryImport(LibName)]
    private static partial Board rsmc_apply_move(Board board, BitCell move, Player player);

    [LibraryImport(LibName)]
    private static partial PlayersScore rsmc_get_players_score(Board board);

    [LibraryImport(LibName)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool rsmc_is_move_valid(Board board, BitCell move, Player player);

    [LibraryImport(LibName)]
    private static partial BitBoard rsmc_get_valid_moves(Board board, Player player);

    [LibraryImport(LibName)]
    private static partial GameState rsmc_get_game_state(Board board);

    /// <summary>
    /// Gets version of the native rsmc library.
    /// </summary>
    /// <remarks>
    /// Calls native library. Better use cached <see cref="NativeVersion"/> value.
    /// </remarks>
    /// <returns></returns>
    public static uint Version()
    {
        return rsmc_version();
    }

    /// <summary>
    /// Gets the initial position of Reversi.
    /// </summary>
    /// <remarks>
    /// Calls native library. Better use cached <see cref="StartPosition"/> value.
    /// </remarks>
    /// <returns>A <see cref="Board"/> with the standard starting position.</returns>
    public static Board GetStartPosition()
    {
        return rsmc_get_start_position();
    }

    /// <summary>
    /// Applies a move to the board for the specified player.
    /// </summary>
    /// <remarks>
    /// If the move is not legal (including <c>default(BitCell)</c>), the board is returned unchanged.
    /// </remarks>
    /// <param name="board">The <see cref="Board"/> on which to apply the move.</param>
    /// <param name="move">The cell to place a disc on.</param>
    /// <param name="player">The <see cref="Player"/> making the move.</param>
    /// <returns>A new <see cref="Board"/> with the move applied. The original board is not modified.</returns>
    public static Board ApplyMove(Board board, BitCell move, Player player)
    {
        return rsmc_apply_move(board, move, player);
    }

    /// <summary>
    /// Calculates the current score of both players.
    /// </summary>
    /// <param name="board">The <see cref="Board"/> to evaluate.</param>
    /// <returns>A <see cref="PlayersScore"/> containing the score of each player.</returns>
    public static PlayersScore GetPlayersScore(Board board)
    {
        return rsmc_get_players_score(board);
    }

    /// <summary>
    /// Determines whether the specified move is legal for the player.
    /// </summary>
    /// <param name="board">The <see cref="Board"/> to analyze.</param>
    /// <param name="move">The cell to place a disc on. <c>default(BitCell)</c> is never a legal move.</param>
    /// <param name="player">The <see cref="Player"/> attempting the move.</param>
    /// <returns><see langword="true"/> if the move is legal; otherwise, <see langword="false"/>.</returns>
    public static bool IsMoveValid(Board board, BitCell move, Player player)
    {
        return rsmc_is_move_valid(board, move, player);
    }

    /// <summary>
    /// Gets all valid moves available for the specified player.
    /// </summary>
    /// <param name="board">The <see cref="Board"/> to analyze.</param>
    /// <param name="player">The <see cref="Player"/> whose valid moves to retrieve.</param>
    /// <returns>A <see cref="BitBoard"/> with a bit set for every cell where the player can make a legal move.</returns>
    public static BitBoard GetValidMoves(Board board, Player player)
    {
        return rsmc_get_valid_moves(board, player);
    }

    /// <summary>
    /// Gets the current state of the game.
    /// </summary>
    /// <param name="board">The <see cref="Board"/> to inspect.</param>
    /// <returns>The <see cref="GameState"/> (score and status) for the given board.</returns>
    public static GameState GetGameState(Board board)
    {
        return rsmc_get_game_state(board);
    }
}
