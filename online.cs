using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLACKJACK_FORMS
{
    public partial class online : Form
    {
        private enum Fase { Lobby, Jogando, Fim }

        private const string CaminhoFolha = "C:\\Users\\PICHAU\\Desktop\\C#\\BLACKJACK FORMS\\Assets\\folha.jpeg";

        private const int QuantidadeSlots = thebot.MaxCartas;
        private const int CartaW = 56 * 2, CartaH = 78 * 2;   // mesmo tamanho do modo Bot (Escala = 2)
        private const int Espaco = 10;
        private const int X0 = 49;
        private const int YRotuloOponente = 10;
        private const int YCartasOponente = 36;
        private const int YRotuloJogador = 316;
        private const int YCartasJogador = 342;

        private static readonly Color AzulOponente = Color.FromArgb(90, 150, 255);
        private static readonly Color CorSlotVazio = Color.FromArgb(28, 28, 28);

        Form1 main = new Form1();

        private readonly client _cliente = new();
        private readonly cardsengine _normal;                  // minhas cartas
        private readonly cardsengine _azul;                    // cartas do oponente (azuis, igual ao Bot)

        private readonly List<PictureBox> _slots = new();      // minhas cartas
        private readonly List<PictureBox> _slotsOponente = new();
        private readonly List<cardservice> _minhaMao = new();
        private List<cardservice>? _maoDele;                   // só conhecida quando a rodada acaba
        private readonly Label lblOponente = new();
        private readonly Label lblJogador = new();

        private Fase _fase = Fase.Lobby;
        private bool _euParei;
        private int _cartasOponente;
        private bool _oponenteParou;

        public online()
        {
            InitializeComponent();

            var folha = new Bitmap(CaminhoFolha);
            _azul = new cardsengine(cardsengine.TingirAzul(folha));
            _normal = new cardsengine(folha);

            CriarRotulos();
            CriarSlots(_slotsOponente, YCartasOponente);
            CriarSlots(_slots, YCartasJogador);

            txtEndereco.Text = client.EnderecoPadrao;
            LigarEventos();
            MostrarLobby("Digite o endereço do servidor");
            AtualizarPlacar();
        }

        // ---------- eventos do servidor (chegam em thread de fundo: sempre passam por UI) ----------

        private void LigarEventos()
        {
            _cliente.Aguardando += () => UI(() =>
            {
                label1.Text = "Procurando oponente...";
                label1.ForeColor = Color.White;
            });

            _cliente.PartidaEncontrada += numero => UI(() =>
            {
                Text = $"online - jogador {numero}";
                label1.Text = "Oponente encontrado!";
                label1.ForeColor = Color.LimeGreen;
                MostrarJogo();
            });

            _cliente.RodadaIniciada += () => UI(NovaRodada);

            _cliente.CartaRecebida += (carta, parou) => UI(() => AoReceberCarta(carta, parou));

            _cliente.OponenteAtualizou += (qtd, parou) => UI(() => AoOponenteAtualizar(qtd, parou));

            _cliente.FimDaRodada += (minha, dele, resultado) => UI(() => AoFimDaRodada(minha, dele, resultado));

            _cliente.AguardandoNovaRodada += () => UI(() =>
            {
                label1.Text = "Esperando o oponente...";
                label1.ForeColor = AzulOponente;
            });

            _cliente.OponentePronto += () => UI(() =>
            {
                if (_fase == Fase.Fim && button1.Enabled)
                {
                    label1.Text = "Oponente quer jogar de novo!";
                    label1.ForeColor = AzulOponente;
                }
            });

            _cliente.OponenteSaiu += () => UI(() =>
            {
                btnProcurar.Text = "Procurar nova partida";
                MostrarLobby("O oponente saiu da partida.");
            });

            _cliente.Desconectado += motivo => UI(() =>
            {
                Text = $"online - {motivo}";
                btnProcurar.Text = "Procurar partida";
                MostrarLobby("Conexão perdida.");
            });
        }

        private void AoReceberCarta(cardservice carta, bool parou)
        {
            int pos = _minhaMao.Count;
            _minhaMao.Add(carta);
            ColocarImagem(_slots[pos], _normal.Imagem(carta));
            AtualizarPlacar();

            if (parou)
            {
                _euParei = true;
                button1.Enabled = false;
                button2.Enabled = false;

                if (thebot.Pontuar(_minhaMao) > thebot.Limite)
                {
                    label1.Text = "Você estourou!";
                    label1.ForeColor = Color.Red;
                }
                else
                {
                    label1.Text = "Esperando o oponente...";
                    label1.ForeColor = AzulOponente;
                }
            }
        }

        // O oponente só mostra quantas cartas tem (viradas): o valor delas ninguém vê até o fim.
        private void AoOponenteAtualizar(int qtd, bool parou)
        {
            for (int i = _cartasOponente; i < qtd && i < QuantidadeSlots; i++)
                ColocarImagem(_slotsOponente[i], _azul.Verso());

            _cartasOponente = qtd;
            _oponenteParou |= parou;
            AtualizarPlacar();
        }

        private void AoFimDaRodada(List<cardservice> minha, List<cardservice> dele, ResultadoOnline resultado)
        {
            _fase = Fase.Fim;
            _euParei = true;

            // O servidor é quem manda: refaz as duas mãos com o que ele devolveu e revela a do oponente
            _minhaMao.Clear();
            _minhaMao.AddRange(minha);
            _maoDele = dele;
            _cartasOponente = dele.Count;

            for (int i = 0; i < QuantidadeSlots; i++)
            {
                ColocarImagem(_slots[i], i < minha.Count ? _normal.Imagem(minha[i]) : null);
                ColocarImagem(_slotsOponente[i], i < dele.Count ? _azul.Imagem(dele[i]) : null);
            }
            AtualizarPlacar();

            int a = thebot.Pontuar(minha);
            int b = thebot.Pontuar(dele);

            switch (resultado)
            {
                case ResultadoOnline.Venceu:
                    label1.Text = b > thebot.Limite ? "Oponente estourou! Você venceu!" : $"Você venceu! {a} x {b}";
                    label1.ForeColor = Color.LimeGreen;
                    break;
                case ResultadoOnline.Perdeu:
                    label1.Text = a > thebot.Limite ? $"Você perdeu! Estourou: {a}" : $"Você perdeu! {a} x {b}";
                    label1.ForeColor = Color.Red;
                    break;
                default:
                    label1.Text = $"Empate! {a} x {b}";
                    label1.ForeColor = Color.Gold;
                    break;
            }

            button1.Text = "Nova Rodada";
            button1.Enabled = true;
            button2.Enabled = false;
        }

        // ---------- botões ----------

        private async void btnProcurar_Click(object sender, EventArgs e)
        {
            btnProcurar.Enabled = false;
            txtEndereco.Enabled = false;
            label1.Text = "Conectando...";
            label1.ForeColor = Color.White;

            try
            {
                if (!_cliente.Conectado)
                    await _cliente.ConectarAsync(txtEndereco.Text.Trim());

                await _cliente.EntrarNaFilaAsync();   // o servidor responde "Aguardando" ou "PartidaEncontrada"
            }
            catch (Exception ex)
            {
                Text = $"online - {ex.Message}";
                MostrarLobby("Servidor não encontrado.");
            }
        }

        // + Comprar (durante a rodada) / Nova Rodada (depois do resultado)
        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_fase == Fase.Fim)
                {
                    button1.Enabled = false;
                    label1.Text = "Esperando o oponente...";
                    label1.ForeColor = AzulOponente;
                    await _cliente.NovaRodadaAsync();
                }
                else if (_fase == Fase.Jogando && !_euParei)
                {
                    await _cliente.ComprarAsync();
                }
            }
            catch (Exception ex)
            {
                Text = $"online - {ex.Message}";
            }
        }

        // Parar Agora
        private async void button2_Click(object sender, EventArgs e)
        {
            if (_fase != Fase.Jogando || _euParei)
                return;

            if (_minhaMao.Count == 0)
            {
                label1.Text = "Compre ao menos uma carta!";
                return;
            }

            try
            {
                _euParei = true;
                button1.Enabled = false;
                button2.Enabled = false;
                label1.Text = "Esperando o oponente...";
                label1.ForeColor = AzulOponente;
                await _cliente.PararAsync();
            }
            catch (Exception ex)
            {
                Text = $"online - {ex.Message}";
            }
        }

        // ---------- tela ----------

        private void MostrarLobby(string mensagem)
        {
            _fase = Fase.Lobby;
            button1.Visible = false;
            button2.Visible = false;
            txtEndereco.Visible = true;
            txtEndereco.Enabled = true;
            btnProcurar.Visible = true;
            btnProcurar.Enabled = true;
            label1.Text = mensagem;
            label1.ForeColor = Color.White;
        }

        private void MostrarJogo()
        {
            txtEndereco.Visible = false;
            btnProcurar.Visible = false;
            button1.Visible = true;
            button2.Visible = true;
            button1.Enabled = false;
            button2.Enabled = false;
        }

        // A rodada começa para os dois ao mesmo tempo
        private void NovaRodada()
        {
            _fase = Fase.Jogando;
            _euParei = false;
            _minhaMao.Clear();
            _maoDele = null;
            _cartasOponente = 0;
            _oponenteParou = false;

            foreach (var pb in _slots) ColocarImagem(pb, null);
            foreach (var pb in _slotsOponente) ColocarImagem(pb, null);

            MostrarJogo();
            button1.Text = "+ Comprar";
            button1.Enabled = true;
            button2.Enabled = true;
            label1.Text = "Compre uma carta ou pare.";
            label1.ForeColor = Color.White;
            AtualizarPlacar();
        }

        private void AtualizarPlacar()
        {
            int meus = thebot.Pontuar(_minhaMao);
            lblJogador.Text = $"VOCÊ: {meus}"
                + (meus > thebot.Limite ? " - ESTOUROU" : _euParei && _fase == Fase.Jogando ? " - PAROU" : "");

            if (_maoDele != null)
            {
                int dele = thebot.Pontuar(_maoDele);
                lblOponente.Text = $"OPONENTE: {dele}" + (dele > thebot.Limite ? " - ESTOUROU" : "");
            }
            else
            {
                lblOponente.Text = $"OPONENTE: {_cartasOponente} carta(s)" + (_oponenteParou ? " - PAROU" : "");
            }
        }

        private void CriarRotulos()
        {
            ConfigurarRotulo(lblOponente, YRotuloOponente, AzulOponente);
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
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    BackColor = CorSlotVazio
                };
                Controls.Add(pb);
                destino.Add(pb);
            }
        }

        private static void ColocarImagem(PictureBox pb, Bitmap? imagem)
        {
            pb.Image?.Dispose();
            pb.Image = imagem;
        }

        // Os eventos do servidor chegam fora da thread da tela: isto leva a ação para a thread certa
        private void UI(Action acao)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try { BeginInvoke(acao); }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        // ---------- form ----------

        private void online_Load(object sender, EventArgs e)
        {

        }

        private void online_FormClosed(object sender, FormClosedEventArgs e)
        {
            _ = _cliente.DisposeAsync().AsTask();   // fecha a conexão: o oponente recebe "OponenteSaiu"
            _normal.Dispose();
            _azul.Dispose();
            main.Show();
        }
    }
}
