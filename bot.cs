using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BLACKJACK_FORMS
{
    public partial class bot : Form
    {
        Form1 main = new Form1();
        private readonly List<PictureBox> _slots = new();
        private const int QuantidadeSlots = 5;
        private int _proximo = 0;
        private readonly cardsengine botengine = new cardsengine(new Bitmap("C:\\Users\\PICHAU\\Desktop\\C#\\BLACKJACK FORMS\\Assets\\folha.jpeg"));
        public bot()
        {
            
            InitializeComponent();
            button1.Click += (s, e) => ColocarCarta();
            CriarSlots();
        }

        private void bot_Load(object sender, EventArgs e)
        {

        }

        private void bot_FormClosed(object sender, FormClosedEventArgs e)
        {
            main.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
           
        }

        private void status_Click(object sender, EventArgs e)
        {
            
        }
        private void CriarSlots()
        {
            // tamanho de uma carta ampliada (ajuste conforme a Escala usada)
            int w = 56 * 2, h = 78 * 2;          // exemplo com Escala = 2
            int espaco = 10;
            int x0 = 20, y0 = 20;

            for (int i = 0; i < QuantidadeSlots; i++)
            {
                var pb = new PictureBox
                {
                    Size = new Size(w, h),
                    Location = new Point(x0 + i * (w + espaco), y0),
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Image = botengine.Verso()      // começa mostrando o verso
                };
                Controls.Add(pb);
                _slots.Add(pb);
            }

            // joga o botão para baixo das cartas
            button1.Location = new Point(x0, y0 + h + 20);
        }

        private bool SomarCartas()
        {
            int soma = 0;
            foreach (var pb in _slots)
            {
                if (pb.Tag is cardservice carta)
                    soma += carta.Valor;
            }
            if (soma > 21) 
            {
                return true;
            }
            else
            {
                return false;
            }

            
                
        }

        private async Task ColocarCarta()
        {
            
            if (_proximo >= _slots.Count)
            {
                Reiniciar();
                return;
            }

            cardservice carta = botengine.Comprar();
            var pb = _slots[_proximo];
            pb.Image?.Dispose();
            pb.Image = botengine.Imagem(carta);
            pb.Tag = carta;                      // guarda a carta no próprio PictureBox
            _proximo++;
            
            Text = $"{carta.Nome} (id {carta.Id}) - restam {botengine.Restantes}";
            if (SomarCartas() == true)
            {
                label1.Text = "Você perdeu!";
                button1.Enabled = false;
                label1.ForeColor = Color.Red;
                await Task.Delay(1000); // Aguarda 2 segundos antes de reiniciar
                Reiniciar();
            }
        }

        private void Reiniciar()
        {
            button1.Enabled = true;
            label1.Text = "Clique no botão para comprar uma carta.";
            label1.ForeColor = Color.White;
            foreach (var pb in _slots)
            {
                pb.Image?.Dispose();
                pb.Image = botengine.Verso();
                pb.Tag = null;
            }
            _proximo = 0;
        }
    }
}
