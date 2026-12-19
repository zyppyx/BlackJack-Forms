using Microsoft.AspNetCore.SignalR.Client;

namespace BLACKJACK_FORMS
{
    public enum ResultadoOnline { Perdeu = -1, Empate = 0, Venceu = 1 }

    /// <summary>
    /// Conexão com o servidor do jogo. Só traduz as mensagens do servidor em eventos.
    /// Os eventos chegam numa thread de fundo: a tela precisa usar BeginInvoke para mexer nos controles.
    /// </summary>
    public class client : IAsyncDisposable
    {
        // Servidor na Railway. Para testar local, use http://localhost:5201/jogo
        public const string EnderecoPadrao = "https://blackjack-forms-production.up.railway.app/jogo";

        private HubConnection? _conexao;

        public bool Conectado => _conexao?.State == HubConnectionState.Connected;

        public event Action? Aguardando;                                  // na fila, sem oponente ainda
        public event Action<int>? PartidaEncontrada;                      // você é o jogador 1 ou 2
        public event Action? RodadaIniciada;                              // mãos zeradas, podem comprar
        public event Action<cardservice, bool>? CartaRecebida;            // sua carta; true = você não pode mais comprar
        public event Action<int, bool>? OponenteAtualizou;                // quantas cartas ele tem; true = ele parou
        public event Action<List<cardservice>, List<cardservice>, ResultadoOnline>? FimDaRodada;  // sua mão, mão dele, resultado
        public event Action? AguardandoNovaRodada;                        // você pediu, falta o oponente
        public event Action? OponentePronto;                              // ele já quer outra rodada
        public event Action? OponenteSaiu;
        public event Action<string>? Desconectado;                        // conexão caiu

        public async Task ConectarAsync(string url)
        {
            await DesconectarAsync();

            var c = new HubConnectionBuilder()
                .WithUrl(url)
                .Build();

            c.On("Aguardando", () => Aguardando?.Invoke());
            c.On<int>("PartidaEncontrada", numero => PartidaEncontrada?.Invoke(numero));
            c.On("RodadaIniciada", () => RodadaIniciada?.Invoke());
            c.On<int, bool>("CartaRecebida", (id, parou) => CartaRecebida?.Invoke(new cardservice(id), parou));
            c.On<int, bool>("OponenteAtualizou", (qtd, parou) => OponenteAtualizou?.Invoke(qtd, parou));
            c.On<int[], int[], int>("FimDaRodada", (minha, dele, resultado) =>
                FimDaRodada?.Invoke(
                    minha.Select(id => new cardservice(id)).ToList(),
                    dele.Select(id => new cardservice(id)).ToList(),
                    (ResultadoOnline)resultado));
            c.On("AguardandoNovaRodada", () => AguardandoNovaRodada?.Invoke());
            c.On("OponentePronto", () => OponentePronto?.Invoke());
            c.On("OponenteSaiu", () => OponenteSaiu?.Invoke());

            // Só avisa se a conexão caiu sozinha; quando nós mesmos fechamos, _conexao já não é esta
            c.Closed += erro =>
            {
                if (ReferenceEquals(c, _conexao)) Desconectado?.Invoke(erro?.Message ?? "conexão encerrada");
                return Task.CompletedTask;
            };

            _conexao = c;
            try
            {
                await c.StartAsync();
            }
            catch
            {
                _conexao = null;
                await c.DisposeAsync();
                throw;
            }
        }

        public Task EntrarNaFilaAsync() => Chamar("EntrarNaFila");
        public Task ComprarAsync() => Chamar("Comprar");
        public Task PararAsync() => Chamar("Parar");
        public Task NovaRodadaAsync() => Chamar("NovaRodada");

        private Task Chamar(string metodo) =>
            _conexao is { State: HubConnectionState.Connected }
                ? _conexao.InvokeAsync(metodo)
                : Task.CompletedTask;

        public async Task DesconectarAsync()
        {
            var c = _conexao;
            _conexao = null;
            if (c == null) return;

            await c.DisposeAsync();
        }

        public ValueTask DisposeAsync() => new(DesconectarAsync());
    }
}