using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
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

    /// <summary>
    /// Devolve uma cópia da folha de cartas em tons de azul (usada nas cartas do bot):
    /// vermelhos/rosas viram azul, o branco das faces ganha um tom azulado,
    /// e o que já é escuro/azul (paus, espadas, bordas) fica como está.
    /// </summary>
    public static Bitmap TingirAzul(Bitmap origem)
    {
        var area = new Rectangle(0, 0, origem.Width, origem.Height);
        Bitmap resultado = origem.Clone(area, PixelFormat.Format32bppArgb);

        BitmapData dados = resultado.LockBits(area, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        try
        {
            int total = Math.Abs(dados.Stride) * dados.Height;
            var px = new byte[total];
            Marshal.Copy(dados.Scan0, px, 0, total);

            for (int i = 0; i < total; i += 4)      // cada pixel é B, G, R, A
            {
                var (r, g, b) = Azular(px[i + 2], px[i + 1], px[i]);
                px[i + 2] = r;
                px[i + 1] = g;
                px[i] = b;
            }

            Marshal.Copy(px, 0, dados.Scan0, total);
        }
        finally
        {
            resultado.UnlockBits(dados);
        }
        return resultado;
    }

    private static (byte r, byte g, byte b) Azular(byte r8, byte g8, byte b8)
    {
        double r = r8 / 255.0, g = g8 / 255.0, b = b8 / 255.0;
        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double l = (max + min) / 2.0;
        double d = max - min;
        double s = 0, h = 0;

        // RGB -> HSL
        if (d > 1e-9)
        {
            s = d / (1.0 - Math.Abs(2.0 * l - 1.0));
            if (max == r) h = 60.0 * (((g - b) / d) % 6.0);
            else if (max == g) h = 60.0 * ((b - r) / d + 2.0);
            else h = 60.0 * ((r - g) / d + 4.0);
            if (h < 0) h += 360.0;
        }

        // Tons quentes (vermelho, rosa, magenta, laranja) com cor de verdade viram azul
        if (s > 0.12 && (h >= 270.0 || h <= 50.0))
        {
            h = 215.0;

            // HSL -> RGB
            double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
            double hp = h / 60.0;
            double x = c * (1.0 - Math.Abs(hp % 2.0 - 1.0));
            double m = l - c / 2.0;
            double r1, g1, b1;
            if (hp < 1) { r1 = c; g1 = x; b1 = 0; }
            else if (hp < 2) { r1 = x; g1 = c; b1 = 0; }
            else if (hp < 3) { r1 = 0; g1 = c; b1 = x; }
            else if (hp < 4) { r1 = 0; g1 = x; b1 = c; }
            else if (hp < 5) { r1 = x; g1 = 0; b1 = c; }
            else { r1 = c; g1 = 0; b1 = x; }
            r = r1 + m;
            g = g1 + m;
            b = b1 + m;
        }

        // Partes claras (faces das cartas) puxam para um azul clarinho
        double t = Math.Clamp((l - 0.78) / 0.22, 0.0, 1.0) * 0.75;
        r += (196.0 / 255.0 - r) * t;
        g += (220.0 / 255.0 - g) * t;
        b += (255.0 / 255.0 - b) * t;

        return (ParaByte(r), ParaByte(g), ParaByte(b));
    }

    private static byte ParaByte(double v) => (byte)Math.Clamp((int)Math.Round(v * 255.0), 0, 255);

    public void Dispose() => _folha.Dispose();
}