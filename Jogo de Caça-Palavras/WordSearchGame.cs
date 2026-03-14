using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public partial class WordSearchGame : Form
{
    private string difficulty;
    private int gridSize;
    private List<string> wordsToFind;
    private List<string> foundWords = new List<string>();
    private char[,] grid;
    private Label[,] labels;
    private List<Label> selectedLabels = new List<Label>();
    
    private System.Windows.Forms.Timer gameTimer; 
    private int secondsElapsed = 0;
    private Label lblTimer;
    private FlowLayoutPanel listPanel; 
    private Panel boardPanel;

    private string[] wordBank = { 
        "CSHARP", "DOTNET", "VISUALSTUDIO", "CODIGO", "INTERFACE", "LOGICA", "PROGRAMA",
        "VARIAVEL", "OBJETO", "CLASSE", "METODO", "COMPILADOR", "DESENVOLVIMENTO",
        "WINDOWS", "FORMS", "BATERIA", "PROCESSADOR", "TECLADO", "MOUSE", "SISTEMA"
    };

    public WordSearchGame(string level)
    {
        this.difficulty = level;
        InitializeGameSettings();
        SetupGrid();
        StartTimer();
    }

    private void InitializeGameSettings()
    {
        // Grids aumentados para suportar palavras longas
        switch (difficulty)
        {
            case "Fácil": gridSize = 15; wordsToFind = wordBank.OrderBy(x => Guid.NewGuid()).Take(5).ToList(); break;
            case "Médio": gridSize = 18; wordsToFind = wordBank.OrderBy(x => Guid.NewGuid()).Take(10).ToList(); break;
            case "Difícil": gridSize = 22; wordsToFind = wordBank.OrderBy(x => Guid.NewGuid()).Take(15).ToList(); break;
        }
        grid = new char[gridSize, gridSize];
        labels = new Label[gridSize, gridSize];
    }

    private void SetupGrid()
    {
        this.Text = "Caça-Palavras - " + difficulty;
        this.Size = new Size(gridSize * 35 + 350, gridSize * 35 + 120);
        this.BackColor = Color.FromArgb(20, 20, 20);
        this.DoubleBuffered = true; 
        this.StartPosition = FormStartPosition.CenterScreen;

        boardPanel = new Panel { 
            Location = new Point(20, 60), 
            Size = new Size(gridSize * 32, gridSize * 32),
            BackColor = Color.Transparent 
        };
        
        boardPanel.MouseDown += BoardPanel_Action;
        boardPanel.MouseMove += BoardPanel_Action;
        boardPanel.MouseUp += (s, e) => { CheckSelection(); ResetHighlight(); selectedLabels.Clear(); };
        this.Controls.Add(boardPanel);

        lblTimer = new Label { Text = "00:00", ForeColor = Color.Cyan, Font = new Font("Consolas", 22, FontStyle.Bold), Location = new Point(20, 10), AutoSize = true };
        this.Controls.Add(lblTimer);

        Label lblTitulo = new Label { Text = "PALAVRAS:", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(gridSize * 32 + 50, 30), AutoSize = true };
        this.Controls.Add(lblTitulo);

        listPanel = new FlowLayoutPanel { 
            Location = new Point(gridSize * 32 + 50, 65), 
            Size = new Size(280, 600), 
            FlowDirection = FlowDirection.TopDown,
            BackColor = Color.Transparent 
        };
        this.Controls.Add(listPanel);

        UpdateWordList();
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        Random rnd = new Random();
        for (int i = 0; i < gridSize; i++)
            for (int j = 0; j < gridSize; j++) grid[i, j] = '.';

        foreach (var word in wordsToFind)
        {
            bool placed = false;
            int attempts = 0;
            while (!placed && attempts < 400)
            {
                int row = rnd.Next(gridSize), col = rnd.Next(gridSize);
                
                // LÓGICA SEM DIAGONAL:
                // Sorteia 0 para Horizontal ou 1 para Vertical
                int orientacao = rnd.Next(2); 
                int dirX = 0, dirY = 0;

                if (orientacao == 0) // Horizontal
                    dirY = rnd.Next(2) == 0 ? 1 : -1; // Direita ou Esquerda
                else // Vertical
                    dirX = rnd.Next(2) == 0 ? 1 : -1; // Baixo ou Cima

                if (CanPlace(word, row, col, dirX, dirY))
                {
                    for (int i = 0; i < word.Length; i++)
                        grid[row + i * dirX, col + i * dirY] = word[i];
                    placed = true;
                }
                attempts++;
            }
        }

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                if (grid[i, j] == '.') grid[i, j] = (char)('A' + rnd.Next(26));
                Label lbl = new Label {
                    Text = grid[i, j].ToString(),
                    Size = new Size(30, 30),
                    Location = new Point(j * 32, i * 32),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Enabled = false,
                    BackColor = Color.Transparent,
                    Tag = false 
                };
                labels[i, j] = lbl;
                boardPanel.Controls.Add(lbl);
            }
        }
    }

    private bool CanPlace(string word, int r, int c, int dx, int dy)
    {
        for (int i = 0; i < word.Length; i++)
        {
            int nr = r + i * dx, nc = c + i * dy;
            if (nr < 0 || nr >= gridSize || nc < 0 || nc >= gridSize) return false;
            if (grid[nr, nc] != '.' && grid[nr, nc] != word[i]) return false;
        }
        return true;
    }

    private void BoardPanel_Action(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Control ctrl = boardPanel.GetChildAtPoint(e.Location);
            if (ctrl is Label lbl && !selectedLabels.Contains(lbl))
            {
                selectedLabels.Add(lbl);
                lbl.BackColor = Color.Green; 
            }
        }
    }

    private void CheckSelection()
    {
        if (selectedLabels.Count == 0) return;
        string selectedWord = string.Join("", selectedLabels.Select(l => l.Text));
        string reversedWord = new string(selectedWord.ToCharArray().Reverse().ToArray());

        string found = wordsToFind.FirstOrDefault(w => w == selectedWord || w == reversedWord);

        if (found != null && !foundWords.Contains(found))
        {
            foundWords.Add(found);
            foreach (var lbl in selectedLabels)
            {
                lbl.BackColor = Color.Green; // Fundo verde permanente no grid
                lbl.Tag = true;
            }
            UpdateWordList();
            if (foundWords.Count == wordsToFind.Count) EndGame();
        }
    }

    private void ResetHighlight()
    {
        foreach (var lbl in labels)
            if (!(bool)lbl.Tag) lbl.BackColor = Color.Transparent;
    }

    private void UpdateWordList()
    {
        listPanel.Controls.Clear();
        foreach (var w in wordsToFind)
        {
            Label item = new Label { 
                Text = w, 
                AutoSize = true, 
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Margin = new Padding(0, 5, 0, 5)
            };

            if (foundWords.Contains(w))
            {
                item.ForeColor = Color.DodgerBlue; // Azul na lista
                item.Font = new Font(item.Font, FontStyle.Strikeout | FontStyle.Bold); // Riscado na lista
            }
            else
            {
                item.ForeColor = Color.White;
            }
            listPanel.Controls.Add(item);
        }
    }

    private void StartTimer()
    {
        gameTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        gameTimer.Tick += (s, e) => {
            secondsElapsed++;
            lblTimer.Text = TimeSpan.FromSeconds(secondsElapsed).ToString(@"mm\:ss");
        };
        gameTimer.Start();
    }

    private void EndGame()
    {
        gameTimer.Stop();
        HighScoreManager.SaveScore(difficulty, lblTimer.Text);
        MessageBox.Show($"Parabéns! Nível {difficulty} concluído em {lblTimer.Text}!");
        this.Close();
    }
}