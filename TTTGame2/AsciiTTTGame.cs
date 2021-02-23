using System;
using static TTTGame;

namespace TTTGame2
{
    public class AsciiTTTGame
    {
        public static void Main2(string[] args)
        {
            // Setting up the game.
            int width = TTTGame.DEFAULT_SIZE;
            int height = TTTGame.DEFAULT_SIZE;
            Console.WriteLine($"This is a new TTT game (default {TTTGame.DEFAULT_SIZE}x{TTTGame.DEFAULT_SIZE}, range {TTTGame.MIN_SIZE}-{TTTGame.MAX_SIZE})");
            Console.Write("Enter width (Enter for default): ");
            string widthInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(widthInput) && (!int.TryParse(widthInput, out width) || width < TTTGame.MIN_SIZE || width > TTTGame.MAX_SIZE))
            {
                width = TTTGame.DEFAULT_SIZE;
            }
            Console.Write("Enter height (Enter for default): ");
            string heightInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(heightInput) && (!int.TryParse(heightInput, out height) || height < TTTGame.MIN_SIZE || height > TTTGame.MAX_SIZE))
            {
                height = TTTGame.DEFAULT_SIZE;
            }

            int maxWin = Math.Max(width, height);
            int winLength = TTTGame.DEFAULT_SIZE;
            Console.Write($"Enter win length ({TTTGame.MIN_SIZE}-{maxWin}, Enter for default {TTTGame.DEFAULT_SIZE}): ");
            string winInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(winInput) && (!int.TryParse(winInput, out winLength) || winLength < TTTGame.MIN_SIZE || winLength > maxWin))
            {
                winLength = TTTGame.DEFAULT_SIZE;
            }

            TTTGame curGame = new TTTGame(width, height, winLength);
            Console.WriteLine($"Started {width}x{height} board ({winLength} in a row to win).");

            while (!curGame.IsGameFinished())
            {
                // Ask for index to place player sign.
                Console.WriteLine("its " + curGame.GetCurrentPlayer() + " turn, please type position: ");
                if (!int.TryParse(Console.ReadLine(), out int x) || !int.TryParse(Console.ReadLine(), out int y))
                {
                    Console.WriteLine("invalid input, please enter two numbers.");
                    continue;
                }

                // try to place the sign and respond if not available.
                if (!curGame.TryToPlacePiece(x, y))
                {
                    Console.WriteLine("that position is marked / unavailable, please try again.");
                }

                // Print the current game table.
                Console.WriteLine(curGame.GetCurrentTable());
            }

            // Output according to result
            Console.WriteLine(GetWinnerString(curGame.GetWinner()));
        }


        private static string GetWinnerString(Player winner)
        {
            return (winner == Player.NONE) ? "It's a draw!" : string.Format("{0} wins!", winner);
        }
    }
}
