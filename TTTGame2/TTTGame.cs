/// <summary>
/// 
/// @author Ben Sabah.
/// 
/// TTTGame - this class make and handle an ascii Tic-Tac-Toe game.
///           Happy cow says: "Muuuuuuu.."
///           
/// </summary>

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

public class TTTGame
{
    public const int MIN_SIZE = 3;
    public const int MAX_SIZE = 10;
    public const int DEFAULT_SIZE = 3;

    public int BoardWidth { get; private set; }
    public int BoardHeight { get; private set; }
    public int WinLength { get; private set; }

    public enum Player
    {
        X, O, NONE
    }

    /**
	 * All the needed fields.
	 */
    private Player winner;
    private bool gameOver;
    private Point[] winIndices;
    private Player currentPlayer;
    private Player[,] gameTable;

    public TTTGame() : this(DEFAULT_SIZE, DEFAULT_SIZE, DEFAULT_SIZE)
    {
    }

    public TTTGame(int width, int height) : this(width, height, DEFAULT_SIZE)
    {
    }

    public TTTGame(int width, int height, int winLength)
    {
        SetBoardSize(width, height, winLength);
    }

    public void SetBoardSize(int width, int height)
    {
        int maxWin = Math.Max(width, height);
        int winLength = Math.Min(Math.Max(DEFAULT_SIZE, MIN_SIZE), maxWin);
        SetBoardSize(width, height, winLength);
    }

    public void SetBoardSize(int width, int height, int winLength)
    {
        if (width < MIN_SIZE || width > MAX_SIZE)
        {
            throw new ArgumentOutOfRangeException(nameof(width), string.Format("Width must be between {0} and {1}.", MIN_SIZE, MAX_SIZE));
        }
        if (height < MIN_SIZE || height > MAX_SIZE)
        {
            throw new ArgumentOutOfRangeException(nameof(height), string.Format("Height must be between {0} and {1}.", MIN_SIZE, MAX_SIZE));
        }
        int maxWin = Math.Max(width, height);
        if (winLength < MIN_SIZE || winLength > maxWin)
        {
            throw new ArgumentOutOfRangeException(nameof(winLength), string.Format("Win length must be between {0} and {1}.", MIN_SIZE, maxWin));
        }

        BoardWidth = width;
        BoardHeight = height;
        WinLength = winLength;
        ResetGame();
    }

    public void ResetGame()
    {
        winIndices = null;
        gameOver = false;
        winner = Player.NONE;
        currentPlayer = Player.X;
        gameTable = new Player[BoardWidth, BoardHeight];

        // Set the player's game table.
        for (int y = 0; y < BoardHeight; y++)
        {
            for (int x = 0; x < BoardWidth; x++)
            {
                SetPosition(x, y, Player.NONE);
            }
        }
    }

    /**
	 * try to place a piece at the given indexes.
	 * 
	 * @param xPos
	 * @param yPos
	 * @return true if placed player successfully, false if failed.
	 */
    // Check if the cell input is valid and return if able to place.
    public bool TryToPlacePiece(int x, int y)
    {
        if (IsSelectionValid(x, y))
        {
            SetPosition(x, y, currentPlayer);
            SwitchPlayer();
            return true;
        }
        return false;
    }

    public bool IsGameFinished()
    {
        if (gameOver)
        {
            return true;
        }

        HashSet<Pattern> patterns = Pattern.GetDefaultPattern(WinLength);
        HashSet<Point> winningIndicesSet = new HashSet<Point>();

        for (int y = 0; y < BoardHeight; y++)
        {
            for (int x = 0; x < BoardWidth; x++)
            {
                foreach (Pattern pattern in patterns)
                {
                    HashSet<Point> basePoints = pattern.GetPoints();
                    if (!isPatternValid(basePoints, x, y))
                    {
                        continue;
                    }

                    if (arePointsOccupiedBy(basePoints, x, y, Player.X) ||
                        arePointsOccupiedBy(basePoints, x, y, Player.O))
                    {
                        foreach (Point p in basePoints)
                        {
                            winningIndicesSet.Add(new Point(p.X + x, p.Y + y));
                        }
                    }
                }
            }
        }

        if (winningIndicesSet.Count != 0)
        {
            winIndices = new Point[winningIndicesSet.Count];
            winningIndicesSet.CopyTo(winIndices);
            winner = GetPosition(winIndices[0]);
            gameOver = true;
            return true;
        }

        if (isAllOccupied())
        {
            winner = Player.NONE;
            gameOver = true;
            return true;
        }

        return false;
    }

    private bool isAllOccupied()
    {
        for (int y = 0; y < BoardHeight; y++)
        {
            for (int x = 0; x < BoardWidth; x++)
            {
                if (!IsOccupied(x, y))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool arePointsOccupiedBy(HashSet<Point> points, int offsetX, int offsetY, Player player)
    {
        foreach (Point point in points)
        {
            if (gameTable[point.X + offsetX, point.Y + offsetY] != player)
            {
                return false;
            }
        }

        return true;
    }

    private bool isPatternValid(HashSet<Point> points, int x, int y)
    {
        foreach (Point point in points)
        {
            int calcX = x + point.X;
            int calcY = y + point.Y;

            if (calcX < 0 || calcY < 0 || calcX >= BoardWidth || calcY >= BoardHeight)
            {
                return false;
            }
        }

        return true;
    }

    private bool IsOccupied(int x, int y)
    {
        return GetPosition(x, y) != Player.NONE;
    }

    // Return the player's enum if asked.
    public Player GetWinner()
    {
        return winner;
    }

    public Player GetCurrentPlayer()
    {
        return currentPlayer;
    }

    /**
     * return the current player in given index.
     * 
     * @param x
     * @param y
     * @return the player of the given indexes.
     */
    public Player GetPlayerInIndex(int x, int y)
    {
        // Check if valid indexes.
        if (x < 0 || x >= BoardWidth || y < 0 || y >= BoardHeight)
        {
            throw new ArgumentOutOfRangeException(null, string.Format("Index ({0},{1}), doesn't exist", x, y));
        }
        return GetPosition(x, y);
    }

    // Return a array of points that represent the winner's cells.
    public Point[] GetWinnerIndexes()
    {
        if (winIndices == null)
        {
            return null;
        }

        return (Point[])winIndices.Clone();
    }

    // Return a string that present the current game.
    public string GetCurrentTable()
    {
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < BoardHeight; y++)
        {
            sb.Append('|');

            for (int x = 0; x < BoardWidth; x++)
            {
                switch (GetPosition(x, y))
                {
                    case Player.X:
                        sb.Append('x');
                        break;
                    case Player.O:
                        sb.Append('o');
                        break;
                    case Player.NONE:
                    default:
                        sb.Append('-');
                        break;
                }
                sb.Append("|");
            }
            sb.Append("\n");
        }
        sb.Append(new string('_', BoardWidth * 2 + 1));
        return sb.ToString();
    }

    // Switch player.
    private void SwitchPlayer()
    {
        currentPlayer = (currentPlayer == Player.X) ? Player.O : Player.X;
    }

    private bool IsSelectionValid(int x, int y)
    {
        // Check if game over
        if (gameOver) return false;

        // Check if valid indexes.
        if (x < 0 || x >= BoardWidth || y < 0 || y >= BoardHeight) return false;

        // Check if empty cell.
        if (GetPosition(x, y) != Player.NONE) return false;

        return true;
    }

    private void SetPosition(int x, int y, Player player)
    {
        gameTable[x, y] = player;
    }

    private Player GetPosition(Point p)
    {
        return GetPosition(p.X, p.Y);
    }

    private Player GetPosition(int x, int y)
    {
        return gameTable[x, y];
    }
}
