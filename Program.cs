using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Configurações padrão do Windows Forms
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // 🚀 AQUI O FORM1 É INICIADO
        Application.Run(new Form1());
    }
}