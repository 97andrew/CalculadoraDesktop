using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    // =========================
    // ESTADO DO PROGRAMA
    // =========================

    TextBox display;

    double primeiroNumero = 0;
    string operacaoAtual = "";
    bool novoNumero = true;

    // =========================
    // CONSTRUTOR
    // =========================
    public Form1()
    {
        CriarTela();

        // Permite capturar teclado
        this.KeyPreview = true;
        this.KeyDown += Form1_KeyDown;
    }

    // =========================
    // CRIAÇÃO DA TELA
    // =========================
    void CriarTela()
    {
        this.Text = "Calculadora";
        this.Size = new Size(320, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.BackColor = Color.FromArgb(30, 30, 30);

        display = new TextBox();
        display.ReadOnly = true;
        display.Font = new Font("Segoe UI", 24);
        display.Text = "0";
        display.TextAlign = HorizontalAlignment.Right;
        display.Location = new Point(10, 10);
        display.Size = new Size(280, 50);
        display.BackColor = Color.Black;
        display.ForeColor = Color.Lime;
        display.BorderStyle = BorderStyle.None;

        this.Controls.Add(display);

        CriarBotoes();
    }

    // =========================
    // CRIAÇÃO DOS BOTÕES
    // =========================
    void CriarBotoes()
    {
        string[] textos =
        {
            "7","8","9","/",
            "4","5","6","*",
            "1","2","3","-",
            "0","C","=","+"
        };

        int x = 10;
        int y = 80;

        foreach (string texto in textos)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Segoe UI", 14);
            btn.Size = new Size(65, 50);
            btn.Location = new Point(x, y);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.BackColor = Color.FromArgb(60, 60, 60);

            if ("+-*/=".Contains(texto))
                btn.BackColor = Color.FromArgb(0, 120, 215);

            if (texto == "C")
                btn.BackColor = Color.DarkRed;

            btn.Click += BotaoClicado;

            this.Controls.Add(btn);

            x += 70;
            if (x > 220)
            {
                x = 10;
                y += 60;
            }
        }
    }

    // =========================
    // EVENTO DE CLIQUE
    // =========================
    void BotaoClicado(object sender, EventArgs e)
    {
        Button botao = (Button)sender;
        ProcessarEntrada(botao.Text);
    }

    // =========================
    // PROCESSAMENTO CENTRAL
    // =========================
    void ProcessarEntrada(string valor)
    {
        // NÚMEROS
        if (char.IsDigit(valor, 0))
        {
            if (display.Text == "0" || novoNumero)
            {
                display.Text = valor;
                novoNumero = false;
            }
            else
            {
                display.Text += valor;
            }
            return;
        }

        // LIMPAR
        if (valor == "C")
        {
            display.Text = "0";
            primeiroNumero = 0;
            operacaoAtual = "";
            novoNumero = true;
            return;
        }

        // OPERADORES
        if (valor == "+" || valor == "-" || valor == "*" || valor == "/")
        {
            primeiroNumero = double.Parse(display.Text);
            operacaoAtual = valor;
            novoNumero = true;
            return;
        }

        // RESULTADO
        if (valor == "=")
        {
            CalcularResultado();
        }
    }

    // =========================
    // 🔗 CONEXÃO COM Calculadora.cs
    // =========================
    void CalcularResultado()
    {
        double segundoNumero = double.Parse(display.Text);

        try
        {
            // 👉 AQUI É A CONEXÃO REAL
            // Form1 chama a lógica pura da classe Calculadora
            double resultado = Calculadora.Calcular(
                primeiroNumero,
                segundoNumero,
                operacaoAtual
            );

            display.Text = resultado.ToString();
            novoNumero = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    // =========================
    // TECLADO
    // =========================
    void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (char.IsDigit((char)e.KeyCode))
            ProcessarEntrada(((char)e.KeyCode).ToString());

        if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            ProcessarEntrada("+");

        if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            ProcessarEntrada("-");

        if (e.KeyCode == Keys.Multiply)
            ProcessarEntrada("*");

        if (e.KeyCode == Keys.Divide)
            ProcessarEntrada("/");

        if (e.KeyCode == Keys.Enter)
            ProcessarEntrada("=");

        if (e.KeyCode == Keys.Back)
            ApagarUltimo();
    }

    // =========================
    // BACKSPACE
    // =========================
    void ApagarUltimo()
    {
        if (display.Text.Length > 1)
            display.Text = display.Text.Substring(0, display.Text.Length - 1);
        else
            display.Text = "0";
    }
}