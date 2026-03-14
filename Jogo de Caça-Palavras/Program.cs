using System;
using System.Windows.Forms;

namespace JogoCacaPalavras
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread] // Necessário para que o Windows Forms funcione corretamente com a UI
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia o jogo abrindo a tela de seleção de dificuldade
            Application.Run(new MenuPrincipal());
        }
    }
}