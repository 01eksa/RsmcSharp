using System.Collections;
using System.Numerics;
using System.Runtime.InteropServices;

namespace RsmcSharp;

/// <summary>
/// A set of up to 64 board cells stored as a <see cref="ulong"/>. Mirrors <c>RsmcBitMap</c> from the native library.
/// Typically used to represent a position (cells occupied by one player) or a set of possible moves.
/// </summary>
/// <remarks>
/// Bit <c>i</c> corresponds to the cell with <c>x = i % <see cref="Board.Size"/></c> and
/// <c>y = i / <see cref="Board.Size"/></c>, so cell (0, 0) is the least significant bit.
/// Unlike <see cref="BitCell"/>, which marks a single cell, a <see cref="BitBoard"/> may contain any number of cells.
/// </remarks>
/// <param name="bits">Bitboard stored as <see cref="ulong"/>.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct BitBoard(ulong bits) : IEquatable<BitBoard>, IEnumerable<BitCell>
{
    /// <summary>
    /// Bitboard stored as <see cref="ulong"/>.
    /// </summary>
    public ulong Value { get; } = bits;

    /// <summary>
    /// Check if <see cref="BitBoard"/> is empty.
    /// </summary>
    public bool IsEmpty => Value == 0;

    /// <summary>
    /// Get count of bits set.
    /// </summary>
    public int Count => BitOperations.PopCount(Value);

    /// <summary>
    /// Determines whether the specified cell is set on this bitboard.
    /// </summary>
    /// <param name="bitCell">The cell to look for. <c>default(BitCell)</c> is never contained.</param>
    /// <returns><see langword="true"/> if the cell is set on this bitboard; otherwise, <see langword="false"/>.</returns>
    public bool Contains(BitCell bitCell) => (Value & bitCell) != 0;

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"BitBoard(0x{Value:X})";
    }

    // Type conversions

    /// <summary>
    /// Implicit conversion to <see cref="ulong"/>.
    /// </summary>
    /// <param name="bitboard"><see cref="BitBoard"/> to convert.</param>
    /// <returns>The underlying <see cref="ulong"/> value.</returns>
    public static implicit operator ulong(BitBoard bitboard) => bitboard.Value;

    /// <summary>
    /// Implicit conversion from <see cref="ulong"/>.
    /// </summary>
    /// <param name="bitboard">Bitboard stored as <see cref="ulong"/>.</param>
    /// <returns>A new <see cref="BitBoard"/> with the specified value.</returns>
    public static implicit operator BitBoard(ulong bitboard) => new(bitboard);

    /// <summary>
    /// Implicit conversion from <see cref="BitCell"/>.
    /// </summary>
    /// <param name="cell"><see cref="BitCell"/> to convert.</param>
    /// <returns>A new <see cref="BitBoard"/> with the specified value.</returns>
    public static implicit operator BitBoard(BitCell cell) => new(cell.Value);

    // Bit operators

    /// <summary>
    /// Computes the union of two boards: a cell is set if it is set in either operand.
    /// </summary>
    /// <param name="left">The first board.</param>
    /// <param name="right">The second board.</param>
    /// <returns>A <see cref="BitBoard"/> with every cell that is set in <paramref name="left"/> or <paramref name="right"/>.</returns>
    public static BitBoard operator |(BitBoard left, BitBoard right) => new(left.Value | right.Value);

    /// <summary>
    /// Computes the intersection of two boards: a cell is set only if it is set in both operands.
    /// </summary>
    /// <param name="left">The first board.</param>
    /// <param name="right">The second board.</param>
    /// <returns>A <see cref="BitBoard"/> with every cell that is set in both <paramref name="left"/> and <paramref name="right"/>.</returns>
    public static BitBoard operator &(BitBoard left, BitBoard right) => new(left.Value & right.Value);

    /// <summary>
    /// Computes the symmetric difference of two boards: a cell is set if it is set in exactly one operand.
    /// </summary>
    /// <param name="left">The first board.</param>
    /// <param name="right">The second board.</param>
    /// <returns>A <see cref="BitBoard"/> with every cell that is set in <paramref name="left"/> or <paramref name="right"/>, but not in both.</returns>
    public static BitBoard operator ^(BitBoard left, BitBoard right) => new(left.Value ^ right.Value);

    /// <summary>
    /// Computes the complement of a board: every set cell becomes unset and every unset cell becomes set.
    /// </summary>
    /// <param name="bitboard">The board to invert.</param>
    /// <returns>A <see cref="BitBoard"/> with every cell that is not set in <paramref name="bitboard"/>.</returns>
    public static BitBoard operator ~(BitBoard bitboard) => new(~bitboard.Value);

    // IEquatable and related

    /// <summary>
    /// Indicates whether this instance is equal to another <see cref="BitBoard"/>.
    /// </summary>
    /// <param name="other">The <see cref="BitBoard"/> to compare with this instance.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="other"/> has the same value as this instance;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Equals(BitBoard other)
    {
        return Value == other.Value;
    }

    /// <summary>
    /// Returns a value indicating whether this instance is equal to a specified object.
    /// </summary>
    /// <param name="obj">An object to compare to this instance.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="obj"/> is a <see cref="BitBoard"/> with the same value as this instance;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public override bool Equals(object? obj)
    {
        return obj is BitBoard other && Equals(other);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// Determines whether two specified <see cref="BitBoard"/> instances are equal.
    /// </summary>
    /// <param name="left">The first <see cref="BitBoard"/> to compare.</param>
    /// <param name="right">The second <see cref="BitBoard"/> to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> have the same value;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator ==(BitBoard left, BitBoard right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether two specified <see cref="BitBoard"/> instances are not equal.
    /// </summary>
    /// <param name="left">The first <see cref="BitBoard"/> to compare.</param>
    /// <param name="right">The second <see cref="BitBoard"/> to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> have different values;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator !=(BitBoard left, BitBoard right)
    {
        return !(left == right);
    }

    // IEnumerable

    /// <summary>
    /// Enumerates the cells of a <see cref="BitBoard"/> from the least significant bit,
    /// that is row by row starting at (0, 0).
    /// </summary>
    public struct BitCellEnumerator : IEnumerator<BitCell>
    {
        private ulong _remaining;

        /// <summary>
        /// Gets the <see cref="BitCell"/> at the current position of the enumerator.
        /// </summary>
        public BitCell Current { get; private set; }

        readonly object IEnumerator.Current => Current;

        /// <summary>Initializes a new enumerator over the set bits of <paramref name="remaining"/>.</summary>
        /// <param name="remaining">The bitboard value to enumerate.</param>
        internal BitCellEnumerator(ulong remaining)
        {
            _remaining = remaining;
        }

        /// <summary>
        /// Advances the enumerator to the next set cell.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the enumerator was successfully advanced to the next cell;
        /// <see langword="false"/> if the enumerator has passed the end of the bitboard.
        /// </returns>
        public bool MoveNext()
        {
            if (_remaining == 0)
            {
                return false;
            }

            var temp = _remaining & (_remaining - 1);
            Current = new BitCell(_remaining ^ temp);
            _remaining = temp;
            return true;
        }

        /// <inheritdoc/>
        public readonly void Dispose()
        {
        }

        /// <summary>
        /// This operation is not supported. <see cref="BitCellEnumerator"/> cannot be reset.
        /// </summary>
        /// <exception cref="NotSupportedException">Always thrown.</exception>
        public readonly void Reset()
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Returns an enumerator that iterates through the set cells of this <see cref="BitBoard"/>.
    /// Cells are returned from the least significant bit, that is row by row starting at (0, 0).
    /// </summary>
    /// <returns>A <see cref="BitCellEnumerator"/> for this <see cref="BitBoard"/>.</returns>
    public BitCellEnumerator GetEnumerator() => new(Value);

    IEnumerator<BitCell> IEnumerable<BitCell>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Identifies a single board cell: either exactly one bit is set, or zero (the value of <c>default</c>), which means no cell.
/// Mirrors <c>RsmcBitMask</c> from the native library.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct BitCell : IEquatable<BitCell>
{
    /// <summary>
    /// Bit mask stored as <see cref="ulong"/>.
    /// </summary>
    public ulong Value { get; }

    /// <summary>
    /// Creates a <see cref="BitCell"/> from a raw <see cref="ulong"/> value.
    /// </summary>
    /// <param name="bits">Zero, or a value with exactly one bit set.</param>
    /// <exception cref="ArgumentException"><paramref name="bits"/> has more than one bit set.</exception>
    public BitCell(ulong bits)
    {
        if (BitOperations.PopCount(bits) > 1)
        {
            throw new ArgumentException($"0x{bits:X} has more than one bit set.", nameof(bits));
        }

        Value = bits;
    }

    /// <summary>
    /// Creates a <see cref="BitCell"/> with a single bit set for the cell at the given coordinates.
    /// </summary>
    /// <param name="x">Column (X coordinate).</param>
    /// <param name="y">Row (Y coordinate).</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="x"/> or <paramref name="y"/> is outside [0, <see cref="Board.Size"/>).
    /// </exception>
    public BitCell(int x, int y)
    {
        if ((uint)x >= Board.Size)
        {
            throw new ArgumentException($"x={x} must be in [0, {Board.Size - 1}]", nameof(x));
        }

        if ((uint)y >= Board.Size)
        {
            throw new ArgumentException($"y={y} must be in [0, {Board.Size - 1}]", nameof(y));
        }

        var index = y * Board.Size + x;
        Value = 1ul << index;
    }

    /// <summary>
    /// Returns the coordinates of this cell.
    /// </summary>
    /// <returns>
    /// The coordinates of the cell, the inverse of <see cref="BitCell(int, int)"/>. For <c>default(BitCell)</c>,
    /// which does not refer to any cell, the coordinates are outside the board and
    /// <see cref="Coords.IsValid"/> returns <see langword="false"/>.
    /// </returns>
    public Coords ToCoords()
    {
        var index = BitOperations.TrailingZeroCount(Value);
        return new Coords(X: index % Board.Size, Y: index / Board.Size);
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"BitCell(0x{Value:X})";
    }

    // Type conversions

    /// <summary>Implicit conversion to <see cref="ulong"/>.</summary>
    /// <param name="bitCell"><see cref="BitCell"/> to convert.</param>
    /// <returns>The underlying <see cref="ulong"/> value.</returns>
    public static implicit operator ulong(BitCell bitCell) => bitCell.Value;

    // IEquatable and related

    /// <summary>
    /// Indicates whether this instance is equal to another <see cref="BitCell"/>.
    /// </summary>
    /// <param name="other">The <see cref="BitCell"/> to compare with this instance.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="other"/> has the same value as this instance;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool Equals(BitCell other)
    {
        return Value == other.Value;
    }

    /// <summary>
    /// Returns a value indicating whether this instance is equal to a specified object.
    /// </summary>
    /// <param name="obj">An object to compare to this instance.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="obj"/> is a <see cref="BitCell"/> with the same value as this instance;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public override bool Equals(object? obj)
    {
        return obj is BitCell other && Equals(other);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// Determines whether two specified <see cref="BitCell"/> instances are equal.
    /// </summary>
    /// <param name="left">The first <see cref="BitCell"/> to compare.</param>
    /// <param name="right">The second <see cref="BitCell"/> to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> have the same value;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator ==(BitCell left, BitCell right)
    {
        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether two specified <see cref="BitCell"/> instances are not equal.
    /// </summary>
    /// <param name="left">The first <see cref="BitCell"/> to compare.</param>
    /// <param name="right">The second <see cref="BitCell"/> to compare.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> have different value;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator !=(BitCell left, BitCell right)
    {
        return !(left == right);
    }
}

/// <summary>
/// Represents a player's color.
/// </summary>
public enum Player : byte
{
    /// <summary>
    /// Black player.
    /// </summary>
    Black = 0,

    /// <summary>
    /// White player.
    /// </summary>
    White = 1,
}

/// <summary>
/// Extensions for <see cref="Player"/>.
/// </summary>
public static class PlayerExtensions
{
    extension(Player player)
    {
        /// <summary>
        /// Returns the opposite player.
        /// </summary>
        /// <returns><see cref="Player.White"/> for <see cref="Player.Black"/> and vice versa.</returns>
        public Player Opposite()
        {
            return (Player)(((byte)player + 1) % 2);
        }

        /// <summary>
        /// Returns the <see cref="BoardCell"/> that holds this player's disc.
        /// </summary>
        /// <returns><see cref="BoardCell.Black"/> for <see cref="Player.Black"/>, <see cref="BoardCell.White"/> for <see cref="Player.White"/>.</returns>
        public BoardCell ToCell()
        {
            return (BoardCell)((byte)player + 1);
        }
    }
}

/// <summary>
/// Represents the game status.
/// </summary>
public enum GameStatus : byte
{
    /// <summary>
    /// Game is not finished.
    /// </summary>
    Continue = 0,

    /// <summary>
    /// Game ended in a draw.
    /// </summary>
    Draw = 1,

    /// <summary>
    /// Game ended with a win for the black player.
    /// </summary>
    BlackWin = 2,

    /// <summary>
    /// Game ended with a win for the white player.
    /// </summary>
    WhiteWin = 3,
}

/// <summary>
/// Represents the contents of a board cell.
/// </summary>
public enum BoardCell : byte
{
    /// <summary>
    /// Cell is empty.
    /// </summary>
    Empty = 0,

    /// <summary>
    /// Cell contains a black disc.
    /// </summary>
    Black = 1,

    /// <summary>
    /// Cell contains a white disc.
    /// </summary>
    White = 2,
}

/// <summary>
/// Contains the score of both players.
/// </summary>
/// <param name="BlackScore">Black player's score (number of black discs).</param>
/// <param name="WhiteScore">White player's score (number of white discs).</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct PlayersScore(byte BlackScore, byte WhiteScore);

/// <summary>
/// Represents the game state: score and status.
/// </summary>
/// <param name="Score">Current score of both players.</param>
/// <param name="GameStatus">Current status of the game.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct GameState(PlayersScore Score, GameStatus GameStatus);

/// <summary>
/// Represents the game board.
/// </summary>
/// <remarks>
/// The board is stored as two <see cref="BitBoard"/> values (black and white discs).
/// Bit <c>y * <see cref="Size"/> + x</c> corresponds to the cell at column <c>x</c> and row <c>y</c>.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Board
{
    /// <summary>
    /// <see cref="BitBoard"/> that stores black discs.
    /// </summary>
    public BitBoard Black { get; }

    /// <summary>
    /// <see cref="BitBoard"/> that stores white discs.
    /// </summary>
    public BitBoard White { get; }


    /// <summary>
    /// Creates a <see cref="Board"/> from two bitboards.
    /// </summary>
    /// <param name="black"><see cref="BitBoard"/> that stores black discs.</param>
    /// <param name="white"><see cref="BitBoard"/> that stores white discs.</param>
    /// <exception cref="ArgumentException"><paramref name="black"/> and <paramref name="white"/> have common cells.</exception>
    public Board(BitBoard black, BitBoard white)
    {
        if ((black & white) != 0)
        {
            throw new ArgumentException(
                $"Bitboards must not overlap: {black} and {white} share cells 0x{(ulong)(black & white):X}."
            );
        }

        Black = black;
        White = white;
    }

    /// <summary>
    /// Creates a <see cref="Board"/> from a two-dimensional array of cells.
    /// </summary>
    /// <remarks>
    /// Only for tests.
    /// </remarks>
    /// <param name="cells">
    /// Cells of the board, indexed as <c>[row, column]</c> (that is, <c>[y, x]</c>).
    /// Both dimensions must be equal to <see cref="Size"/>.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="cells"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">One of the dimensions doesn't match <see cref="Size"/>.</exception>
    internal Board(BoardCell[,] cells)
    {
        ArgumentNullException.ThrowIfNull(cells);

        if (cells.GetLength(0) != Size || cells.GetLength(1) != Size)
        {
            throw new ArgumentException(
                $"Expected size {Size}x{Size}, got {cells.GetLength(0)}x{cells.GetLength(1)}");
        }

        BitBoard black = 0;
        BitBoard white = 0;


        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                switch (cells[y, x])
                {
                    case BoardCell.Black:
                        black |= new BitCell(x, y);
                        break;
                    case BoardCell.White:
                        white |= new BitCell(x, y);
                        break;
                    case BoardCell.Empty:
                    default:
                        continue;
                }
            }
        }

        Black = black;
        White = white;
    }

    /// <summary>
    /// Number of rows and columns of the board.
    /// </summary>
    public const int Size = 8;

    /// <summary>
    /// Gets the contents of the specified cell.
    /// </summary>
    /// <param name="cell">
    /// The cell to look up. A default (zero) <see cref="BitCell"/> refers to no cell on the board,
    /// so it is never occupied and is reported as <see cref="BoardCell.Empty"/>.
    /// </param>
    /// <returns>
    /// <see cref="BoardCell.Black"/> or <see cref="BoardCell.White"/> if the cell holds a disc of that player;
    /// otherwise <see cref="BoardCell.Empty"/>.
    /// </returns>
    public BoardCell this[BitCell cell]
    {
        get
        {
            if (Black.Contains(cell))
            {
                return BoardCell.Black;
            }

            if (White.Contains(cell))
            {
                return BoardCell.White;
            }

            return BoardCell.Empty;
        }
    }
}

/// <summary>
/// Represents the native rsmc library version.
/// </summary>
/// <remarks>
/// The version is packed into a single <see cref="uint"/> as <c>(Major &lt;&lt; 24) | (Minor &lt;&lt; 16) | Patch</c>,
/// so versions are compared by comparing the encoded values.
/// </remarks>
/// <param name="Encoded">Version packed into <see cref="uint"/>.</param>
public readonly record struct RsmcVersion(uint Encoded)
{
    private const int MajorOffset = 24;
    private const int MinorOffset = 16;
    private const int PatchOffset = 0;

    /// <summary>
    /// Creates a <see cref="RsmcVersion"/> from Major, Minor and Patch values.
    /// </summary>
    /// <param name="Major">Major version.</param>
    /// <param name="Minor">Minor version.</param>
    /// <param name="Patch">Patch version.</param>
    public RsmcVersion(byte Major, byte Minor, ushort Patch)
        : this(((uint)Major << MajorOffset) | ((uint)Minor << MinorOffset) | ((uint)Patch << PatchOffset))
    {
    }

    /// <summary>
    /// Major version.
    /// </summary>
    public byte Major => (byte)(Encoded >> MajorOffset);

    /// <summary>
    /// Minor version.
    /// </summary>
    public byte Minor => (byte)(Encoded >> MinorOffset);

    /// <summary>
    /// Patch version.
    /// </summary>
    public ushort Patch => (ushort)(Encoded >> PatchOffset);

    /// <summary>
    /// Determines whether the left version is lower than the right one.
    /// </summary>
    /// <param name="left">Left operand.</param>
    /// <param name="right">Right operand.</param>
    /// <returns><c>true</c> if <paramref name="left"/> is lower than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator <(RsmcVersion left, RsmcVersion right)
    {
        return left.Encoded < right.Encoded;
    }

    /// <summary>
    /// Determines whether the left version is lower than or equal to the right one.
    /// </summary>
    /// <param name="left">Left operand.</param>
    /// <param name="right">Right operand.</param>
    /// <returns><c>true</c> if <paramref name="left"/> is lower than or equal to <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator <=(RsmcVersion left, RsmcVersion right)
    {
        return left.Encoded <= right.Encoded;
    }

    /// <summary>
    /// Determines whether the left version is greater than the right one.
    /// </summary>
    /// <param name="left">Left operand.</param>
    /// <param name="right">Right operand.</param>
    /// <returns><c>true</c> if <paramref name="left"/> is greater than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator >(RsmcVersion left, RsmcVersion right)
    {
        return left.Encoded > right.Encoded;
    }

    /// <summary>
    /// Determines whether the left version is greater than or equal to the right one.
    /// </summary>
    /// <param name="left">Left operand.</param>
    /// <param name="right">Right operand.</param>
    /// <returns><c>true</c> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator >=(RsmcVersion left, RsmcVersion right)
    {
        return left.Encoded >= right.Encoded;
    }

    /// <summary>
    /// Converts the version to a human-readable tag in the format <c>vMAJOR.MINOR.PATCH</c>.
    /// </summary>
    /// <returns>Human-readable version tag.</returns>
    public override string ToString() => $"v{Major}.{Minor}.{Patch}";
}

/// <summary>
/// Represents a position or an offset on the board.
/// </summary>
/// <remarks>
/// <see cref="X"/> is the column and <see cref="Y"/> is the row.
/// Values may be negative or outside the board (e.g. when used as direction offsets).
/// </remarks>
/// <param name="X">X coordinate (column).</param>
/// <param name="Y">Y coordinate (row).</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Coords(int X, int Y)
{
    /// <summary>
    /// Determines whether these coordinates refer to a cell on the board.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if both <see cref="X"/> and <see cref="Y"/> are in the range
    /// <c>[0, <see cref="Board.Size"/>)</c>; otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>
    /// Coordinates obtained by adding an offset may lie outside the board. Check them with this method before
    /// passing them to <see cref="BitCell(int, int)"/>, which throws for coordinates outside the board.
    /// </remarks>
    public bool IsValid()
    {
        return X is >= 0 and < Board.Size && Y is >= 0 and < Board.Size;
    }

    /// <summary>
    /// Adds two <see cref="Coords"/> instances component-wise.
    /// </summary>
    /// <param name="left">The base position.</param>
    /// <param name="right">The offset to add.</param>
    /// <returns>A new <see cref="Coords"/> representing the sum of the two coordinates.</returns>
    public static Coords operator +(Coords left, Coords right)
    {
        return new Coords(left.X + right.X, left.Y + right.Y);
    }

    /// <summary>
    /// Subtracts one <see cref="Coords"/> instance from another component-wise.
    /// </summary>
    /// <param name="left">The base position.</param>
    /// <param name="right">The offset to subtract.</param>
    /// <returns>A new <see cref="Coords"/> representing the difference between the two coordinates.</returns>
    public static Coords operator -(Coords left, Coords right)
    {
        return new Coords(left.X - right.X, left.Y - right.Y);
    }
}
