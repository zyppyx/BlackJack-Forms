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
        private enum Fase { Jogador, Bot, Fim }

        private const string CaminhoFolha = "C:\\Users\\PICHAU\\Desktop\\C#\\BLACKJACK FORMS\\Assets\\folha.jpeg";

        private const int QuantidadeSlots = thebot.MaxCartas;
        private const int CartaW = 56 * 2, CartaH = 78 * 2;   // tamanho da carta ampliada (Escala = 2)
        private const int Espaco = 10;
        private const int X0 = 49;                            // (largura 698 - 5 cartas e espaços) / 2
        private const int YRotuloBot = 10;
        private const int YCartasBot = 36;
        private const int YRotuloJogador = 316;
        private const int YCartasJogador = 342;
        private const int AtrasoBotMs = 900;                  // pausa entre as jogadas do bot

        private static readonly Color AzulBot = Color.FromArgb(90, 150, 255);

        Form1 main = new Form1();

        private readonly List<PictureBox> _slots = new();       // cartas do jogador
        private readonly List<PictureBox> _slotsBot = new();    // cartas do bot (azuis)
        private readonly List<cardservice> _maoJogador = new();
        private readonly List<cardservice> _maoBot = new();
        private readonly Label lblBot = new();
        private readonly Label lblJogador = new();

        private readonly cardsengine botengine;                 // baralho único + visual normal
        private readonly cardsengine azulengine;                // só o visual azul do bot

        private Fase _fase = Fase.Jogador;
        private bool _fechado = false;

        public bot()
        {
            InitializeComponent();

            var folha = new Bitmap(CaminhoFolha);
            azulengine = new cardsengine(cardsengine.TingirAzul(folha));
            botengine = new cardsengine(folha);

            CriarRotulos();
            CriarSlots(_slotsBot, YCartasBot);
            CriarSlots(_slots, YCartasJogador);
            Reiniciar();
        }

        private void bot_Load(object sender, EventArgs e)
        {

        }

        private void bot_FormClosed(object sender, FormClosedEventArgs e)
        {
            _fechado = true;
            botengine.Dispose();
            azulengine.Dispose();
            main.Show();
        }

        private void status_Click(object sender, EventArgs e)
        {

        }

        private void CriarRotulos()
        {
            ConfigurarRotulo(lblBot, YRotuloBot, AzulBot);
            ConfigurarRotulo(lblJogador, YRotuloJogador, Color.White);
        }

        private void ConfigurarRotulo(Label lbl, int y, Color cor)
        {
            lbl.AutoSize = false;
            lbl.Font = new Font(label1.Font.FontFamily, 9F, FontStyle.Regular, GraphicsUnit.Point);
            lbl.ForeColor = cor;
            lbl.Location = new Point(X0, y);
            lbl.Size = new Size(QuantidadeSlots * CartaW + (QuantidadeSlots - 1) * Espaco, 22);
            Controls.Add(lbl);
        }

        private void CriarSlots(List<PictureBox> destino, int y)
        {
            for (int i = 0; i < QuantidadeSlots; i++)
            {
                var pb = new PictureBox
                {
                    Size = new Size(CartaW, CartaH),
                    Location = new Point(X0 + i * (CartaW + Espaco), y),
                    SizeMode = PictureBoxSizeMode.CenterImage
                };
                Controls.Add(pb);
                destino.Add(pb);
            }
        }

        // Compra uma carta do baralho único e mostra no próximo slot da mão.
        // "visual" decide a cor: botengine = cartas normais, azulengine = cartas azuis do bot.
        private void DarCarta(List<cardservice> mao, List<PictureBox> slots, cardsengine visual)
        {
            cardservice carta = botengine.Comprar();
            var pb = slots[mao.Count];
            pb.Image?.Dispose();
            pb.Image = visual.Imagem(carta);
            mao.Add(carta);

            Text = $"{carta.Nome} (id {carta.Id}) - restam {botengine.Restantes}";
            AtualizarPontos();
        }

        private void AtualizarPontos()
        {
            int jogador = thebot.Pontuar(_maoJogador);
            int bot = thebot.Pontuar(_maoBot);
            lblJogador.Text = $"VOCÊ: {jogador}" + (jogador > thebot.Limite ? " - ESTOUROU" : "");
            lblBot.Text = $"BOT: {bot}" + (bot > thebot.Limite ? " - ESTOUROU" : "");
        }

        // + Comprar (durante a rodada) / Nova Rodada (depois do resultado)
        private async void button1_Click(object sender, EventArgs e)
        {
            if (_fase == Fase.Fim)
            {
                Reiniciar();
                return;
            }
            if (_fase != Fase.Jogador)
                return;

            DarCarta(_maoJogador, _slots, botengine);

            int pontos = thebot.Pontuar(_maoJogador);
            if (pontos > thebot.Limite)
            {
                label1.Text = "Você estourou!";
                label1.ForeColor = Color.Red;
                await JogarBot();
            }
            else if (pontos == thebot.Limite || _maoJogador.Count >= QuantidadeSlots)
            {
                // 21 ou mão cheia: não dá para comprar mais, então a vez passa para o bot
                await JogarBot();
            }
        }

        // Parar Agora
        private async void button2_Click(object sender, EventArgs e)
        {
            if (_fase != Fase.Jogador)
                return;

            if (_maoJogador.Count == 0)
            {
                label1.Text = "Compre ao menos uma carta!";
                return;
            }

            await JogarBot();
        }

        // Vez do bot: ele olha a mão final do jogador e decide, carta a carta, se compra.
        private async Task JogarBot()
        {
            _fase = Fase.Bot;
            button1.Enabled = false;
            button2.Enabled = false;

            if (thebot.Pontuar(_maoJogador) <= thebot.Limite)
            {
                label1.Text = "Você parou. Vez do Bot...";
                label1.ForeColor = AzulBot;
            }
            await Task.Delay(AtrasoBotMs);
            if (_fechado) return;

            while (thebot.DeveComprar(_maoBot, _maoJogador))
            {
                label1.Text = "Bot comprando...";
                label1.ForeColor = AzulBot;
                await Task.Delay(AtrasoBotMs);
                if (_fechado) return;

                DarCarta(_maoBot, _slotsBot, azulengine);
                await Task.Delay(AtrasoBotMs / 2);
                if (_fechado) return;
            }

            Finalizar();
        }

        private void Finalizar()
        {
            _fase = Fase.Fim;
            int jogador = thebot.Pontuar(_maoJogador);
            int bot = thebot.Pontuar(_maoBot);

            switch (thebot.Resolver(_maoJogador, _maoBot))
            {
                case ResultadoRodada.JogadorVence:
                    label1.Text = bot > thebot.Limite ? "Bot estourou! Você venceu!" : $"Você venceu! {jogador} x {bot}";
                    label1.ForeColor = Color.LimeGreen;
                    break;
                case ResultadoRodada.BotVence:
                    label1.Text = jogador > thebot.Limite ? $"Você perdeu! Estourou: {jogador}" : $"Você perdeu! {jogador} x {bot}";
                    label1.ForeColor = Color.Red;
                    break;
                default:
                    label1.Text = $"Empate! {jogador} x {bot}";
                    label1.ForeColor = Color.Gold;
                    break;
            }

            button1.Text = "Nova Rodada";
            button1.Enabled = true;
            button2.Enabled = false;
        }

        private void Reiniciar()
        {
            _fase = Fase.Jogador;
            _maoJogador.Clear();
            _maoBot.Clear();

            foreach (var pb in _slots)
            {
                pb.Image?.Dispose();
                pb.Image = botengine.Verso();
            }
            foreach (var pb in _slotsBot)
            {
                pb.Image?.Dispose();
                pb.Image = azulengine.Verso();
            }

            button1.Text = "+ Comprar";
            button1.Enabled = true;
            button2.Enabled = true;
            label1.Text = "Clique no botão para comprar uma carta.";
            label1.ForeColor = Color.White;
            AtualizarPontos();
        }
    }
}
