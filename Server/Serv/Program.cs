using System.Collections.Concurrent;
using BLACKJACK_FORMS;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();
app.MapHub<JogoHub>("/jogo");
app.Run();

/// <summary>
/// Uma partida entre dois jogadores. O baralho e as mãos ficam SÓ aqui no servidor:
/// o cliente nunca escolhe carta, só pede "Comprar" ou "Parar".
/// </summary>
class Sala
{
    public string Id { get; } = Guid.NewGuid().ToString();
    public string[] Jogadores { get; }                       // [0] = jogador 1, [1] = jogador 2
    public List<cardservice>[] Maos { get; } = { new(), new() };
    public bool[] Parou { get; } = new bool[2];
    public bool[] Pronto { get; } = new bool[2];             // quer jogar a próxima rodada
    public bool EmRodada { get; set; }
    public object Trava { get; } = new();

    private Queue<int> _monte = new();

    public Sala(string jogador1, string jogador2) => Jogadores = new[] { jogador1, jogador2 };

    public int Indice(string connectionId) => Jogadores[0] == connectionId ? 0 : 1;
    public string Outro(string connectionId) => Jogadores[Indice(connectionId) == 0 ? 1 : 0];

    // Chamar dentro de lock (Trava)
    public void NovaRodada()
    {
        var ids = Enumerable.Range(0, 52).ToArray();
        for (int i = ids.Length - 1; i > 0; i--)             // Fisher-Yates
        {
            int j = Random.Shared.Next(i + 1);
            (ids[i], ids[j]) = (ids[j], ids[i]);
        }
        _monte = new Queue<int>(ids);

        foreach (var mao in Maos) mao.Clear();
        Array.Clear(Parou);
        Array.Clear(Pronto);
        EmRodada = true;
    }

    public cardservice Comprar() => new cardservice(_monte.Dequeue());
}

class JogoHub : Hub
{
    static string? esperando;                                           // quem está na fila
    static readonly object travaFila = new();
    static readonly ConcurrentDictionary<string, Sala> salaDe = new();  // connectionId -> sala

    // Entrar na fila. Quando chega o segundo jogador, a sala é criada e a primeira rodada começa.
    public async Task EntrarNaFila()
    {
        if (salaDe.ContainsKey(Context.ConnectionId)) return;           // já está numa partida

        string? oponente = null;
        lock (travaFila)
        {
            if (esperando == null || esperando == Context.ConnectionId)
                esperando = Context.ConnectionId;
            else
            {
                oponente = esperando;
                esperando = null;
            }
        }

        if (oponente == null)
        {
            await Clients.Caller.SendAsync("Aguardando");
            return;
        }

        var sala = new Sala(oponente, Context.ConnectionId);
        lock (sala.Trava) sala.NovaRodada();
        salaDe[oponente] = sala;
        salaDe[Context.ConnectionId] = sala;

        await Groups.AddToGroupAsync(oponente, sala.Id);
        await Groups.AddToGroupAsync(Context.ConnectionId, sala.Id);

        await Clients.Client(oponente).SendAsync("PartidaEncontrada", 1);
        await Clients.Caller.SendAsync("PartidaEncontrada", 2);
        await Clients.Group(sala.Id).SendAsync("RodadaIniciada");
    }

    // Os dois jogam ao mesmo tempo; um não vê as cartas do outro até a rodada acabar.
    public async Task Comprar()
    {
        if (!salaDe.TryGetValue(Context.ConnectionId, out var sala)) return;
        int eu = sala.Indice(Context.ConnectionId);

        int cartaId, qtd;
        bool parou, terminou;
        Fim? fim = null;

        lock (sala.Trava)
        {
            if (!sala.EmRodada || sala.Parou[eu]) return;

            var carta = sala.Comprar();
            sala.Maos[eu].Add(carta);
            cartaId = carta.Id;
            qtd = sala.Maos[eu].Count;

            int pontos = thebot.Pontuar(sala.Maos[eu]);
            bool estourou = pontos > thebot.Limite;
            parou = pontos >= thebot.Limite || qtd >= thebot.MaxCartas;   // 21, mão cheia ou estouro
            if (parou) sala.Parou[eu] = true;

            // Quem estoura primeiro perde na hora (igual ao modo contra o Bot)
            terminou = estourou || (sala.Parou[0] && sala.Parou[1]);
            if (terminou) fim = EncerrarRodada(sala);
        }

        await Clients.Caller.SendAsync("CartaRecebida", cartaId, parou);

        if (fim != null) await EnviarFim(sala, fim);
        else await Clients.Client(sala.Outro(Context.ConnectionId)).SendAsync("OponenteAtualizou", qtd, parou);
    }

    public async Task Parar()
    {
        if (!salaDe.TryGetValue(Context.ConnectionId, out var sala)) return;
        int eu = sala.Indice(Context.ConnectionId);

        int qtd;
        Fim? fim = null;

        lock (sala.Trava)
        {
            if (!sala.EmRodada || sala.Parou[eu] || sala.Maos[eu].Count == 0) return;   // precisa comprar ao menos uma

            sala.Parou[eu] = true;
            qtd = sala.Maos[eu].Count;
            if (sala.Parou[0] && sala.Parou[1]) fim = EncerrarRodada(sala);
        }

        if (fim != null) await EnviarFim(sala, fim);
        else await Clients.Client(sala.Outro(Context.ConnectionId)).SendAsync("OponenteAtualizou", qtd, true);
    }

    // Depois do resultado, cada um pede a próxima rodada; ela começa quando os dois pedirem.
    public async Task NovaRodada()
    {
        if (!salaDe.TryGetValue(Context.ConnectionId, out var sala)) return;
        int eu = sala.Indice(Context.ConnectionId);

        bool comecou;
        lock (sala.Trava)
        {
            if (sala.EmRodada) return;
            sala.Pronto[eu] = true;
            comecou = sala.Pronto[0] && sala.Pronto[1];
            if (comecou) sala.NovaRodada();
        }

        if (comecou)
        {
            await Clients.Group(sala.Id).SendAsync("RodadaIniciada");
        }
        else
        {
            await Clients.Caller.SendAsync("AguardandoNovaRodada");
            await Clients.Client(sala.Outro(Context.ConnectionId)).SendAsync("OponentePronto");
        }
    }

    public override async Task OnDisconnectedAsync(Exception? ex)
    {
        lock (travaFila)
        {
            if (esperando == Context.ConnectionId) esperando = null;
        }

        if (salaDe.TryRemove(Context.ConnectionId, out var sala))
        {
            // Desfaz a sala dos dois: o que ficou pode entrar na fila de novo
            var outro = sala.Outro(Context.ConnectionId);
            salaDe.TryRemove(outro, out _);
            await Clients.Client(outro).SendAsync("OponenteSaiu");
        }

        await base.OnDisconnectedAsync(ex);
    }

    // ---------- fim de rodada ----------

    record Fim(int[] Mao1, int[] Mao2, int Resultado1);   // Resultado1: 1 = jogador 1 venceu, -1 = perdeu, 0 = empate

    // Chamar dentro de lock (sala.Trava)
    static Fim EncerrarRodada(Sala sala)
    {
        sala.EmRodada = false;
        var resultado = thebot.Resolver(sala.Maos[0], sala.Maos[1]) switch
        {
            ResultadoRodada.JogadorVence => 1,
            ResultadoRodada.BotVence => -1,
            _ => 0
        };
        return new Fim(
            sala.Maos[0].Select(c => c.Id).ToArray(),
            sala.Maos[1].Select(c => c.Id).ToArray(),
            resultado);
    }

    // Cada jogador recebe a própria mão, a do oponente (agora revelada) e o resultado do ponto de vista dele
    async Task EnviarFim(Sala sala, Fim fim)
    {
        await Clients.Client(sala.Jogadores[0]).SendAsync("FimDaRodada", fim.Mao1, fim.Mao2, fim.Resultado1);
        await Clients.Client(sala.Jogadores[1]).SendAsync("FimDaRodada", fim.Mao2, fim.Mao1, -fim.Resultado1);
    }
}
