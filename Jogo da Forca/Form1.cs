using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Jogo_da_Forca;

public partial class Form1 : Form
{
    private string palavraSecreta = "";
    private string exibicaoPalavra = "";
    private int erros = 0;
    private readonly string[] bancoPalavras = { 
        // Originais
        "ALGORITMO", "BIBLIOTECA", "VARIAVEL", "COMPILADOR", 
        "DICIONARIO", "ESPERANCA", "FRONTEIRA", "GERENCIAR",
        "HARMONIA", "INFORMATICA", "JURIDICO", "LIBERDADE",
        
        // Tecnologia e Programação
        "REQUISITO", "ESTRUTURA", "PARADIGMA", "INTERRUPCAO",
        "PROCESSO", "SERVIDOR", "SEGURANCA", "CRIPTOGRAFIA",
        "HERANCA", "POLIMORFISMO", "ABSTRACAO", "ENCAPSULAR",
        
        // Objetos e Natureza
        "AMETISTA", "CREPUSCULO", "ORQUIDEA", "PANTANAL",
        "ASTEROIDE", "CONSTELLACAO", "ESMERALDA", "FLORESTA",
        
        // Conceitos e Qualidades
        "DIGNIDADE", "RESILIENCIA", "FRATERNIDADE", "ENTUSIASMO",
        "CIDADANIA", "SABEDORIA", "PROSPERIDADE", "CURIOSIDADE",
        
        // Diversos
        "QUARENTENA", "HIDROGRAFIA", "METEOROLOGIA", "ARQUITETURA",
        "FILOSOFIA", "ASTRONOMIA", "MATEMATICA", "SOCIOLOGIA"
    };
    
    private Label lblPalavra = null!;
    private Label lblStatus = null!;
    private FlowLayoutPanel painelLetras = null!;
    private Panel headerPanel = null!;

    public Form1()
    {
        ConfigurarInterface();
        IniciarNovoJogo();
    }

    private void ConfigurarInterface()
    {
        // Configurações da Janela principal
        this.Text = "Jogo da Forca - Edição Português";
        this.Size = new Size(600, 500);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(30, 30, 30); // Dark Mode
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        // Cabeçalho estilizado
        headerPanel = new Panel {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Color.FromArgb(45, 45, 48)
        };

        Label titulo = new Label {
            Text = "JOGO DA FORCA",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };
        headerPanel.Controls.Add(titulo);

        // Label da Palavra
        lblPalavra = new Label { 
            Location = new Point(0, 100), 
            Size = new Size(600, 60),
            ForeColor = Color.FromArgb(0, 192, 255),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Consolas", 28, FontStyle.Bold) 
        };
        
        // Status de Erros
        lblStatus = new Label { 
            Location = new Point(0, 170), 
            Size = new Size(600, 30),
            ForeColor = Color.Tomato,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Text = "TENTATIVAS RESTANTES: 6" 
        };

        // Painel do Teclado
        painelLetras = new FlowLayoutPanel { 
            Location = new Point(50, 220), 
            Size = new Size(500, 220),
            Padding = new Padding(10)
        };

        this.Controls.Add(headerPanel);
        this.Controls.Add(lblPalavra);
        this.Controls.Add(lblStatus);
        this.Controls.Add(painelLetras);
        
        GerarBotoesTeclado();
    }

    private void GerarBotoesTeclado()
    {
        painelLetras.Controls.Clear();
        string alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        
        foreach (char c in alfabeto)
        {
            Button btn = new Button { 
                Text = c.ToString(), 
                Width = 55, 
                Height = 45,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BotaoLetra_Click!;
            
            // Efeito Hover simples
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(80, 80, 80);
            btn.MouseLeave += (s, e) => { if(btn.Enabled) btn.BackColor = Color.FromArgb(60, 60, 60); };
            
            painelLetras.Controls.Add(btn);
        }
    }

    private void IniciarNovoJogo()
    {
        Random rand = new Random();
        palavraSecreta = bancoPalavras[rand.Next(bancoPalavras.Length)].ToUpper();
        exibicaoPalavra = new string('_', palavraSecreta.Length);
        erros = 0;

        AtualizarDisplay();
        foreach (Control c in painelLetras.Controls) 
        {
            if (c is Button btn) {
                btn.Enabled = true;
                btn.BackColor = Color.FromArgb(60, 60, 60);
            }
        }
    }

    private void BotaoLetra_Click(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        
        btn.Enabled = false;
        btn.BackColor = Color.FromArgb(30, 30, 30);
        char letra = btn.Text[0];

        if (palavraSecreta.Contains(letra))
        {
            char[] temp = exibicaoPalavra.ToCharArray();
            for (int i = 0; i < palavraSecreta.Length; i++)
            {
                if (palavraSecreta[i] == letra) temp[i] = letra;
            }
            exibicaoPalavra = new string(temp);
        }
        else
        {
            erros++;
        }

        AtualizarDisplay();
        VerificarEstadoJogo();
    }

    private void AtualizarDisplay()
    {
        lblPalavra.Text = string.Join(" ", exibicaoPalavra.ToCharArray());
        lblStatus.Text = $"TENTATIVAS RESTANTES: {6 - erros}";
    }

    private void VerificarEstadoJogo()
    {
        if (exibicaoPalavra == palavraSecreta)
        {
            MessageBox.Show("Excelente! Você descobriu a palavra.", "Vitória!");
            IniciarNovoJogo();
        }
        else if (erros >= 6)
        {
            MessageBox.Show($"Fim de jogo. A palavra era: {palavraSecreta}", "Derrota!");
            Application.Exit(); 
        }
    }
}