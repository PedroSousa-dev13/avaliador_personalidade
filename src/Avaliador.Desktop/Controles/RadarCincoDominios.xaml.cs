using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Avaliador.Desktop.ViewModels;

namespace Avaliador.Desktop.Controles;

/// <summary>
/// Grafico radar dos 5 dominios do Big Five. Desenho proprio em WPF
/// (sem bibliotecas externas): aneis de referencia, eixos, rotulos e
/// o poligono com as pontuacoos 0-100.
/// </summary>
public partial class RadarCincoDominios : UserControl
{
    public static readonly DependencyProperty PontosProperty =
        DependencyProperty.Register(
            nameof(Pontos),
            typeof(IEnumerable<PontoRadar>),
            typeof(RadarCincoDominios),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    private static readonly Brush PincelGrelha = new SolidColorBrush(Color.FromRgb(0x27, 0x2C, 0x37));
    private static readonly Brush PincelEixo = new SolidColorBrush(Color.FromRgb(0x33, 0x39, 0x46));
    private static readonly Brush PincelRotulo = new SolidColorBrush(Color.FromRgb(0x98, 0xA1, 0xB0));
    private static readonly Brush PincelArea = new SolidColorBrush(Color.FromArgb(0x4D, 0xE3, 0xB2, 0x3C));
    private static readonly Brush PincelLinha = new SolidColorBrush(Color.FromRgb(0xE3, 0xB2, 0x3C));
    private static readonly Brush PincelPonto = new SolidColorBrush(Color.FromRgb(0xF0, 0xC9, 0x6A));

    public IEnumerable<PontoRadar> Pontos
    {
        get => (IEnumerable<PontoRadar>)GetValue(PontosProperty);
        set => SetValue(PontosProperty, value);
    }

    public RadarCincoDominios()
    {
        InitializeComponent();
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var pontos = Pontos?.ToList();
        var largura = ActualWidth;
        var altura = ActualHeight;
        if (largura <= 0 || altura <= 0) return;

        var cx = largura / 2;
        var cy = altura / 2;
        var raio = Math.Min(largura, altura) / 2 - 44;

        // aneis de referencia (20/40/60/80/100)
        var canetaGrelha = new Pen(PincelGrelha, 1);
        foreach (var frac in new[] { 0.2, 0.4, 0.6, 0.8, 1.0 })
        {
            dc.DrawGeometry(null, canetaGrelha, Poligono(Vertices(raio * frac, cx, cy)));
        }

        // eixos
        var canetaEixo = new Pen(PincelEixo, 1);
        foreach (var (px, py) in Vertices(raio, cx, cy))
        {
            dc.DrawLine(canetaEixo, new Point(cx, cy), new Point(px, py));
        }

        // poligono dos valores
        if (pontos is { Count: > 0 })
        {
            var v = CalcularPoligono(pontos, raio, cx, cy);
            var fig = new PathFigure { StartPoint = v[0], IsClosed = true, IsFilled = true };
            for (var i = 1; i < v.Count; i++) fig.Segments.Add(new LineSegment(v[i], true));
            var geo = new PathGeometry(new[] { fig });
            dc.DrawGeometry(PincelArea, new Pen(PincelLinha, 2), geo);

            foreach (var p in v)
                dc.DrawEllipse(PincelPonto, null, p, 4, 4);
        }

        // rotulos nas pontas + valor numerico de cada eixo
        var typeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        var typefaceValor = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
        var vertices = Vertices(raio, cx, cy).ToList();
        for (var i = 0; i < vertices.Count; i++)
        {
            var (px, py) = vertices[i];
            var texto = pontos is null || i >= pontos.Count ? "" : pontos[i].Rotulo;
            var ft = new FormattedText(
                texto,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                typeface,
                13,
                PincelRotulo,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            var ang = -Math.PI / 2 + i * 2 * Math.PI / 5;
            var x = px + Math.Cos(ang) * 10;
            var y = py + Math.Sin(ang) * 10;

            if (Math.Abs(Math.Cos(ang)) < 0.01) x -= ft.Width / 2;                 // topo/base: centrado
            else if (Math.Cos(ang) > 0) x += 4;                                     // direita
            else x -= ft.Width + 4;                                                 // esquerda
            y -= ft.Height / 2;

            dc.DrawText(ft, new Point(x, y));

            // valor do eixo, ligeiramente para dentro do poligono
            if (pontos is not null && i < pontos.Count)
            {
                var valor = (int)Math.Clamp(Math.Round(pontos[i].Valor), 0, 100);
                var fv = new FormattedText(
                    valor.ToString(),
                    CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight,
                    typefaceValor,
                    11,
                    PincelLinha,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);
                var vx = px - Math.Cos(ang) * 26;
                var vy = py - Math.Sin(ang) * 26;
                dc.DrawText(fv, new Point(vx - fv.Width / 2, vy - fv.Height / 2));
            }
        }
    }

    /// <summary>
    /// Vertices do poligono de valores (raio proporcional a nota 0-100,
    /// 5 eixos comecando no topo). Metodo interno para ser testavel.
    /// </summary>
internal static List<Point> CalcularPoligono(IEnumerable<PontoRadar> pontos, double raio, double cx, double cy)
{
    var valores = pontos.Select(p => Math.Clamp(p.Valor, 0, 100)).ToList();
    var n = Math.Min(valores.Count, 5);
    var v = new List<Point>(n);
    for (var i = 0; i < n; i++)
    {
        var ang = -Math.PI / 2 + i * 2 * Math.PI / 5;
        var r = raio * valores[i] / 100;
        v.Add(new Point(cx + r * Math.Cos(ang), cy + r * Math.Sin(ang)));
    }
    return v;
}

private static IEnumerable<(double X, double Y)> Vertices(double raio, double cx, double cy)
    {
        for (var i = 0; i < 5; i++)
        {
            var ang = -Math.PI / 2 + i * 2 * Math.PI / 5;
            yield return (cx + raio * Math.Cos(ang), cy + raio * Math.Sin(ang));
        }
    }

    private static PathGeometry Poligono(IEnumerable<(double X, double Y)> pontos)
    {
        var lista = pontos.ToList();
        var fig = new PathFigure { StartPoint = new Point(lista[0].X, lista[0].Y), IsClosed = true, IsFilled = false };
        for (var i = 1; i < lista.Count; i++) fig.Segments.Add(new LineSegment(new Point(lista[i].X, lista[i].Y), true));
        return new PathGeometry(new[] { fig });
    }
}