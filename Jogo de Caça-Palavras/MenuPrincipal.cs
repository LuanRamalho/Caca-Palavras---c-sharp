using System;
using System.Drawing;
using System.Windows.Forms;

public partial class MenuPrincipal : Form
{
    public MenuPrincipal()
    {
        this.Text = "Menu Caça-Palavras";
        this.Size = new Size(300, 400);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(30, 30, 30);

        CreateButton("Fácil", 50);
        CreateButton("Médio", 130);
        CreateButton("Difícil", 210);
    }

    private void CreateButton(string level, int y)
    {
        Button btn = new Button {
            Text = $"{level}\nRecorde: {HighScoreManager.GetHighScore(level)}",
            Size = new Size(200, 60),
            Location = new Point(40, y),
            BackColor = Color.Cyan,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        btn.Click += (s, e) => {
            WordSearchGame game = new WordSearchGame(level);
            this.Hide();
            game.ShowDialog();
            this.Show();
            // Atualiza recordes ao voltar
            this.Controls.Clear();
            new MenuPrincipal(); 
        };
        this.Controls.Add(btn);
    }
}