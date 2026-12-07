// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace ImageShackAdmin.Vues;

public sealed record Point2(string Etiquette, double Valeur, string Infobulle);

// Shared hover tooltip that follows the mouse
public abstract class GraphiqueBase : FrameworkElement
{
    protected IReadOnlyList<Point2> Points = Array.Empty<Point2>();
    protected int Survol = -1;
    private readonly ToolTip bulle = new() { Placement = PlacementMode.Relative, HasDropShadow = true };
    protected static readonly Typeface Police = new(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

    protected GraphiqueBase()
    {
        ToolTip = bulle;
        ToolTipService.SetInitialShowDelay(this, 0);
        ToolTipService.SetShowDuration(this, int.MaxValue);
        bulle.PlacementTarget = this;
        bulle.Opened += (_, _) => { if (Survol < 0) bulle.IsOpen = false; };
        Cursor = Cursors.Arrow;
    }

    public void Definir(IReadOnlyList<Point2> points)
    {
        Points = points;
        InvalidateVisual();
    }

    protected abstract int IndexA(Point p);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        var p = e.GetPosition(this);
        int i = IndexA(p);
        if (i != Survol)
        {
            Survol = i;
            InvalidateVisual();
        }
        if (i >= 0)
        {
            bulle.Content = Points[i].Infobulle;
            bulle.HorizontalOffset = p.X + 14;
            bulle.VerticalOffset = p.Y + 18;
            bulle.IsOpen = true;
        }
        else bulle.IsOpen = false;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        Survol = -1;
        bulle.IsOpen = false;
        InvalidateVisual();
    }

    protected FormattedText Texte(string t, double taille, Brush couleur)
        => new(t, CultureInfo.GetCultureInfo("fr-FR"), FlowDirection.LeftToRight, Police, taille, couleur, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    protected static double Echelle(double max)
    {
        if (max <= 0) return 1;
        double p = Math.Pow(10, Math.Floor(Math.Log10(max)));
        foreach (double m in new[] { 1, 1.2, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10 }) if (m * p >= max) return m * p;
        return 10 * p;
    }
}

// History graph of the Windows 7 Resource Monitor: black, dark green grid, bright
// green line with a translucent fill
public sealed class GraphiqueMoniteur : GraphiqueBase
{
    private static readonly Brush Fond = Gele(new SolidColorBrush(Colors.Black));
    private static readonly Pen Grille = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0x14, 0x46, 0x1E)), 1));
    private static readonly Pen Ligne = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0x5A, 0xD0, 0x5A)), 1.5) { LineJoin = PenLineJoin.Round });
    private static readonly Brush Remplissage = Gele(new LinearGradientBrush(Color.FromArgb(0x5A, 0x3C, 0xC0, 0x3C), Color.FromArgb(0x20, 0x3C, 0xC0, 0x3C), 90));
    private static readonly Pen Curseur = Gele(new Pen(new SolidColorBrush(Color.FromArgb(0xC0, 0xFF, 0xFF, 0xFF)), 1) { DashStyle = new DashStyle(new double[] { 2, 2 }, 0) });
    private static readonly Brush TexteVert = Gele(new SolidColorBrush(Color.FromRgb(0x5A, 0xD0, 0x5A)));
    private static T Gele<T>(T f) where T : Freezable { f.Freeze(); return f; }

    private const double MargeBas = 4, MargeHaut = 18;

    protected override int IndexA(Point p)
    {
        if (Points.Count < 2) return -1;
        double pas = ActualWidth / (Points.Count - 1);
        int i = (int)Math.Round(p.X / pas);
        return i >= 0 && i < Points.Count ? i : -1;
    }

    protected override void OnRender(DrawingContext dc)
    {
        double l = ActualWidth, h = ActualHeight;
        dc.DrawRectangle(Fond, null, new Rect(0, 0, l, h));
        // 10 px grid, like the Windows 7 graphs
        for (double x = l - 0.5; x > 0; x -= 12) dc.DrawLine(Grille, new Point(x, 0), new Point(x, h));
        for (double y = h - 0.5; y > 0; y -= 12) dc.DrawLine(Grille, new Point(0, y), new Point(l, y));
        if (Points.Count < 2) return;

        double max = Echelle(Points.Max(p => p.Valeur) * 1.1);
        double zone = h - MargeBas - MargeHaut;
        double pas = l / (Points.Count - 1);
        Point Pt(int i) => new(i * pas, h - MargeBas - Points[i].Valeur / max * zone);

        var courbe = new StreamGeometry();
        using (var c = courbe.Open())
        {
            c.BeginFigure(Pt(0), false, false);
            for (int i = 1; i < Points.Count; i++) c.LineTo(Pt(i), true, true);
        }
        var aire = new StreamGeometry();
        using (var c = aire.Open())
        {
            c.BeginFigure(new Point(0, h), true, true);
            for (int i = 0; i < Points.Count; i++) c.LineTo(Pt(i), true, true);
            c.LineTo(new Point(l, h), true, true);
        }
        dc.DrawGeometry(Remplissage, null, aire);
        dc.DrawGeometry(null, Ligne, courbe);

        // Scale in the corner, like "100 %" in the Resource Monitor
        dc.DrawText(Texte(EtiquetteMax?.Invoke(max) ?? max.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")), 11, TexteVert), new Point(4, 2));
        var zero = Texte("0", 11, TexteVert);
        dc.DrawText(zero, new Point(4, h - zero.Height - 1));

        if (Survol >= 0)
        {
            var p = Pt(Survol);
            dc.DrawLine(Curseur, new Point(Math.Round(p.X) + 0.5, 0), new Point(Math.Round(p.X) + 0.5, h));
            dc.DrawEllipse(Brushes.White, Ligne, p, 3.2, 3.2);
        }
    }

    public Func<double, string>? EtiquetteMax { get; set; }
}

// Vertical bars in the blue of Explorer's drive bars, on white
public sealed class GraphiqueBarres : GraphiqueBase
{
    private static readonly Pen Grille = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0xE6, 0xEB, 0xF1)), 1));
    private static readonly Pen Axe = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0xA0, 0xAD, 0xC1)), 1));
    private static readonly Brush TexteGris = Gele(new SolidColorBrush(Color.FromRgb(0x5A, 0x67, 0x79)));
    private static T Gele<T>(T f) where T : Freezable { f.Freeze(); return f; }

    public static readonly Brush Bleu = Gele(new LinearGradientBrush(new GradientStopCollection
    {
        new(Color.FromRgb(0x8F, 0xD2, 0xFA), 0), new(Color.FromRgb(0x4F, 0xB3, 0xF0), 0.45),
        new(Color.FromRgb(0x25, 0x95, 0xE2), 0.5), new(Color.FromRgb(0x3A, 0xA6, 0xEC), 1),
    }, new Point(0, 0), new Point(1, 0)));
    public static readonly Brush BleuSurvol = Gele(new LinearGradientBrush(new GradientStopCollection
    {
        new(Color.FromRgb(0xB8, 0xE6, 0xFF), 0), new(Color.FromRgb(0x72, 0xC9, 0xFA), 0.45),
        new(Color.FromRgb(0x3F, 0xAE, 0xF2), 0.5), new(Color.FromRgb(0x5B, 0xBB, 0xF6), 1),
    }, new Point(0, 0), new Point(1, 0)));
    public static readonly Brush Rouge = Gele(new LinearGradientBrush(new GradientStopCollection
    {
        new(Color.FromRgb(0xF7, 0x9C, 0x8E), 0), new(Color.FromRgb(0xE8, 0x55, 0x40), 0.45),
        new(Color.FromRgb(0xD3, 0x2B, 0x1C), 0.5), new(Color.FromRgb(0xE0, 0x43, 0x2C), 1),
    }, new Point(0, 0), new Point(1, 0)));
    private static readonly Pen Contour = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0x24, 0x77, 0xBC)), 1));
    private static readonly Pen ContourRouge = Gele(new Pen(new SolidColorBrush(Color.FromRgb(0x9E, 0x1E, 0x12)), 1));

    public bool Alerte { get; set; }
    public int PasEtiquettes { get; set; } = 1;
    private const double MargeGauche = 34, MargeBas = 18, MargeHaut = 6;

    private double Largeur => (ActualWidth - MargeGauche) / Math.Max(1, Points.Count);

    protected override int IndexA(Point p)
    {
        if (Points.Count == 0 || p.X < MargeGauche || p.Y > ActualHeight - MargeBas) return -1;
        int i = (int)((p.X - MargeGauche) / Largeur);
        return i >= 0 && i < Points.Count ? i : -1;
    }

    protected override void OnRender(DrawingContext dc)
    {
        double l = ActualWidth, h = ActualHeight;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, l, h));
        if (Points.Count == 0) return;
        double max = Echelle(Math.Max(1, Points.Max(p => p.Valeur)));
        double zone = h - MargeBas - MargeHaut;
        for (int k = 0; k <= 4; k++)
        {
            double y = Math.Round(MargeHaut + zone * k / 4) + 0.5;
            dc.DrawLine(k == 4 ? Axe : Grille, new Point(MargeGauche, y), new Point(l, y));
            var t = Texte((max * (4 - k) / 4).ToString("N0", CultureInfo.GetCultureInfo("fr-FR")), 10, TexteGris);
            dc.DrawText(t, new Point(MargeGauche - 5 - t.Width, y - t.Height / 2));
        }
        double larg = Largeur;
        double barre = Math.Max(2, larg - Math.Max(2, larg * 0.28));
        for (int i = 0; i < Points.Count; i++)
        {
            double v = Points[i].Valeur / max * zone;
            double x = Math.Round(MargeGauche + i * larg + (larg - barre) / 2);
            if (v > 0)
            {
                var r = new Rect(x + 0.5, Math.Round(h - MargeBas - v) + 0.5, Math.Round(barre) - 1, Math.Max(1, Math.Round(v) - 1));
                dc.DrawRectangle(Alerte ? Rouge : i == Survol ? BleuSurvol : Bleu, Alerte ? ContourRouge : Contour, r);
            }
            if (i % PasEtiquettes == 0)
            {
                var t = Texte(Points[i].Etiquette, 10, TexteGris);
                dc.DrawText(t, new Point(MargeGauche + i * larg + larg / 2 - t.Width / 2, h - MargeBas + 3));
            }
        }
    }
}
