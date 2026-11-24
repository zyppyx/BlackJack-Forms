using System.Drawing.Drawing2D;
using BLACKJACK_FORMS;
public class cardsengine : IDisposable
{
    private readonly Bitmap _folha;
    private readonly Random _rnd = new();
    private readonly cardservice[] _todas;          // as 52 cartas, fixas
    private Queue<cardservice> _monte = new();      // fila embaralhada

    // Valores estimados: calibre com o tamanho real da sua imagem
    private const int OrigemX = 17, OrigemY = 22;
    private const int CartaW = 56, CartaH = 78;
    private const int PassoX = 71, PassoY = 96;
    private const int Escala = 2;

    public cardsengine(Bitmap folha)
    {
        _folha = folha;
        _todas = Enumerable.Range(0, 52).Select(id => new cardservice(id)).ToArray();
    }

    public int Restantes => _monte.Count;

    public cardservice Comprar()
    {
        if (_monte.Count == 0)
            Embaralhar();
        return _monte.Dequeue();
    }

    public cardservice PorId(int id) => _todas[id];

    public Bitmap Imagem(cardservice carta) => Recortar(carta.Coluna, carta.Linha);

    public Bitmap Verso(int naipe = 0) => Recortar(0, naipe);

    private void Embaralhar()
    {
        var lista = _todas.ToList();
        for (int i = lista.Count - 1; i > 0; i--)   // Fisher-Yates
        {
            int j = _rnd.Next(i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
        _monte = new Queue<cardservice>(lista);
    }

    private Bitmap Recortar(int coluna, int linha)
    {
        var origem = new Rectangle(
            OrigemX + coluna * PassoX,
            OrigemY + linha * PassoY,
            CartaW, CartaH);

        var resultado = new Bitmap(CartaW * Escala, CartaH * Escala);
        using var g = Graphics.FromImage(resultado);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(_folha, new Rectangle(0, 0, resultado.Width, resultado.Height),
                    origem, GraphicsUnit.Pixel);
        return resultado;
    }

    public void Dispose() => _folha.Dispose();
}