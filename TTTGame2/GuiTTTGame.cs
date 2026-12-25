using System;
using System.Drawing;
using System.Windows.Forms;
using static TTTGame;

namespace TTTGame2
{
    public partial class GuiTTTGame : Form
    {
        private const int PaddingPx = 13;
        private const int CellGapPx = 5;
        private const int MaxCellPx = 80;
        private const int MinCellPx = 48;
        private const int TopBarHeightPx = 36;
        private const int ResetButtonHeightPx = 45;

        private RadioButton[,] buttons;
        private Panel boardPanel;
        private Font cellFont;
        private NumericUpDown widthInput;
        private NumericUpDown heightInput;
        private NumericUpDown winLengthInput;
        private Button startButton;
        private Color buttonBaseColor;
        private string resetButtonText;
        private TTTGame curGame = new TTTGame();

        public GuiTTTGame()
        {
            InitializeComponent();

            // Replace fixed 3x3 designer buttons with a dynamic grid + size selector.
            RadioButton[] legacyButtons = {
                radioButton1, radioButton2, radioButton3,
                radioButton4, radioButton5, radioButton6,
                radioButton7, radioButton8, radioButton9
            };
            foreach (RadioButton legacy in legacyButtons)
            {
                Controls.Remove(legacy);
                legacy.Dispose();
            }

            buttonBaseColor = resetButton.ForeColor;
            resetButtonText = resetButton.Text;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            BuildSizeControls();
            boardPanel = new Panel();
            Controls.Add(boardPanel);

            BuildBoard(TTTGame.DEFAULT_SIZE, TTTGame.DEFAULT_SIZE, TTTGame.DEFAULT_SIZE);
        }

        private void BuildSizeControls()
        {
            Label widthLabel = new Label
            {
                Text = "Width:",
                AutoSize = true,
                Location = new Point(PaddingPx, PaddingPx + 5)
            };

            widthInput = new NumericUpDown
            {
                Minimum = TTTGame.MIN_SIZE,
                Maximum = TTTGame.MAX_SIZE,
                Value = TTTGame.DEFAULT_SIZE,
                Width = 46,
                Location = new Point(widthLabel.Right - 45, PaddingPx + 2)
            };

            Label heightLabel = new Label
            {
                Text = "Height:",
                AutoSize = true
            };

            heightInput = new NumericUpDown
            {
                Minimum = TTTGame.MIN_SIZE,
                Maximum = TTTGame.MAX_SIZE,
                Value = TTTGame.DEFAULT_SIZE,
                Width = 46
            };

            Label winLabel = new Label
            {
                Text = "In a row:",
                AutoSize = true
            };

            winLengthInput = new NumericUpDown
            {
                Minimum = TTTGame.MIN_SIZE,
                Maximum = TTTGame.DEFAULT_SIZE,
                Value = TTTGame.DEFAULT_SIZE,
                Width = 46
            };

            widthInput.ValueChanged += boardDimension_ValueChanged;
            heightInput.ValueChanged += boardDimension_ValueChanged;

            startButton = new Button
            {
                Text = "Start",
                Width = 60,
                Height = 25
            };
            startButton.Click += startButton_Click;

            Controls.Add(widthLabel);
            Controls.Add(widthInput);
            Controls.Add(heightLabel);
            Controls.Add(heightInput);
            Controls.Add(winLabel);
            Controls.Add(winLengthInput);
            Controls.Add(startButton);

            // Lay out horizontally after controls are added so PreferredWidth is accurate.
            widthLabel.Location = new Point(PaddingPx, PaddingPx + 5);
            widthInput.Location = new Point(widthLabel.Right + 4, PaddingPx + 2);
            heightLabel.Location = new Point(widthInput.Right + 10, PaddingPx + 5);
            heightInput.Location = new Point(heightLabel.Right + 4, PaddingPx + 2);
            winLabel.Location = new Point(heightInput.Right + 10, PaddingPx + 5);
            winLengthInput.Location = new Point(winLabel.Right + 4, PaddingPx + 2);
            startButton.Location = new Point(winLengthInput.Right + 10, PaddingPx + 1);
            AcceptButton = startButton;
        }

        private void boardDimension_ValueChanged(object sender, EventArgs e)
        {
            int maxWin = Math.Max((int)widthInput.Value, (int)heightInput.Value);
            winLengthInput.Maximum = maxWin;
            if (winLengthInput.Value > maxWin)
            {
                winLengthInput.Value = maxWin;
            }
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            int width = (int)widthInput.Value;
            int height = (int)heightInput.Value;
            int winLength = (int)winLengthInput.Value;
            BuildBoard(width, height, winLength);
        }

        private void BuildBoard(int width, int height, int winLength)
        {
            curGame.SetBoardSize(width, height, winLength);

            boardPanel.SuspendLayout();
            foreach (Control existing in boardPanel.Controls)
            {
                existing.Dispose();
            }
            boardPanel.Controls.Clear();

            int maxDim = Math.Max(width, height);
            int cellSize = maxDim <= 5 ? MaxCellPx : Math.Max(MinCellPx, 520 / maxDim);
            float fontSize = cellSize >= 70 ? 20f : (cellSize >= 56 ? 16f : 13f);

            cellFont?.Dispose();
            cellFont = new Font(Font.FontFamily, fontSize, FontStyle.Bold);

            int gridWidth = width * cellSize + (width - 1) * CellGapPx;
            int gridHeight = height * cellSize + (height - 1) * CellGapPx;
            int minFormContentWidth = startButton.Right + PaddingPx;
            int contentWidth = Math.Max(gridWidth + PaddingPx * 2, minFormContentWidth);

            buttons = new RadioButton[width, height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    RadioButton cell = new RadioButton
                    {
                        Appearance = Appearance.Button,
                        Size = new Size(cellSize, cellSize),
                        Location = new Point(x * (cellSize + CellGapPx), y * (cellSize + CellGapPx)),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = cellFont,
                        UseVisualStyleBackColor = true,
                        Tag = new Point(x, y)
                    };
                    cell.CheckedChanged += radioButton_CheckedChanged;
                    buttons[x, y] = cell;
                    boardPanel.Controls.Add(cell);
                }
            }

            int boardX = (contentWidth - gridWidth) / 2;
            int boardY = PaddingPx + TopBarHeightPx;
            boardPanel.Location = new Point(boardX, boardY);
            boardPanel.Size = new Size(gridWidth, gridHeight);
            boardPanel.ResumeLayout();

            resetButton.Location = new Point(PaddingPx, boardY + gridHeight + PaddingPx);
            resetButton.Size = new Size(contentWidth - PaddingPx * 2, ResetButtonHeightPx);
            resetButton.Text = resetButtonText;

            ClientSize = new Size(contentWidth, resetButton.Bottom + PaddingPx);
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            curGame.ResetGame();
            ResetButtons();
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton button = sender as RadioButton;
            if (button == null || !button.Checked || !(button.Tag is Point pos))
            {
                return;
            }

            Player placingPlayer = curGame.GetCurrentPlayer();
            if (!curGame.TryToPlacePiece(pos.X, pos.Y))
            {
                return;
            }

            button.Text = placingPlayer.ToString();
            button.Enabled = false;
            ColorButton(button, Color.Black);

            if (curGame.IsGameFinished())
            {
                FinishTasks();
            }
        }

        private void ResetButtons()
        {
            for (int y = 0; y < curGame.BoardHeight; y++)
            {
                for (int x = 0; x < curGame.BoardWidth; x++)
                {
                    buttons[x, y].Text = string.Empty;
                    buttons[x, y].Enabled = true;
                    ColorButton(buttons[x, y], buttonBaseColor);
                    buttons[x, y].Checked = false;
                }
            }
            resetButton.Text = resetButtonText;
        }

        private void FinishTasks()
        {
            Point[] winIndices = curGame.GetWinnerIndexes();
            if (winIndices != null)
            {
                foreach (Point point in winIndices)
                {
                    ColorButton(buttons[point.X, point.Y], Color.Red);
                }
            }

            SetAllGameButtonsTo(false);
            resetButton.Text = GetWinnerString();
        }

        private string GetWinnerString()
        {
            Player winner = curGame.GetWinner();
            return (winner == Player.NONE) ? "It's a draw!" : string.Format("{0} wins!", winner);
        }

        private void SetAllGameButtonsTo(bool state)
        {
            for (int y = 0; y < curGame.BoardHeight; y++)
            {
                for (int x = 0; x < curGame.BoardWidth; x++)
                {
                    buttons[x, y].Enabled = state;
                }
            }
        }

        private void ColorButton(RadioButton curButton, Color color)
        {
            curButton.ForeColor = color;
        }
    }
}
