// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ImageShackAdmin.Donnees;

namespace ImageShackAdmin.Vues;

// Thumbnails of uploaded files. Pictures are downloaded once and kept in memory;
// videos get a film tile; demo files get a small generated landscape.
public static class Miniatures
{
    private static readonly Dictionary<string, BitmapImage> Cache = new();

    public static FrameworkElement Creer(Fichier f, double taille, bool demo)
    {
        if (f.Type == "video") return TuileVideo(f, taille);
        if (demo) return Paysage(f, taille);
        string? adresse = Format.Miniature(f);
        if (adresse == null) return TuileVideo(f, taille);

        var image = new Image { Stretch = Stretch.UniformToFill, Width = taille, Height = taille, StretchDirection = StretchDirection.Both };
        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        if (!Cache.TryGetValue(adresse, out var bitmap))
        {
            bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(adresse);
            bitmap.DecodePixelWidth = 160;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
            bitmap.EndInit();
            if (Cache.Count > 600) Cache.Clear();
            Cache[adresse] = bitmap;
        }
        var conteneur = new Grid { Width = taille, Height = taille, ClipToBounds = true, Background = new SolidColorBrush(Color.FromRgb(0xF4, 0xF6, 0xF8)) };
        var attente = new Image { Source = (ImageSource)Application.Current.FindResource("Ico.Image"), Width = Math.Min(32, taille / 2), Height = Math.Min(32, taille / 2), Opacity = 0.35 };
        conteneur.Children.Add(attente);
        conteneur.Children.Add(image);
        image.Source = bitmap;
        void Echec(object? s, ExceptionEventArgs e)
        {
            Cache.Remove(adresse);
            image.Source = null;
            attente.Opacity = 0.8;
        }
        if (bitmap.IsDownloading)
        {
            bitmap.DownloadFailed += Echec;
            bitmap.DecodeFailed += Echec;
        }
        return conteneur;
    }

    private static FrameworkElement TuileVideo(Fichier f, double taille)
    {
        var g = new Grid { Width = taille, Height = taille };
        g.Children.Add(new Rectangle
        {
            Fill = new LinearGradientBrush(Color.FromRgb(0x3A, 0x4D, 0x63), Color.FromRgb(0x14, 0x1C, 0x26), 90),
        });
        // Sprocket holes on both sides
        for (int cote = 0; cote < 2; cote++)
        {
            var bande = new StackPanel { HorizontalAlignment = cote == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right, Margin = new Thickness(taille * 0.04, taille * 0.06, taille * 0.04, 0) };
            for (int i = 0; i < 6; i++)
                bande.Children.Add(new Rectangle { Width = taille * 0.07, Height = taille * 0.07, Fill = new SolidColorBrush(Color.FromArgb(0xC0, 0xDD, 0xE6, 0xEF)), Margin = new Thickness(0, 0, 0, taille * 0.085), RadiusX = 1, RadiusY = 1 });
            g.Children.Add(bande);
        }
        var lecture = new Path
        {
            Data = Geometry.Parse("M0,0 L10,6 L0,12 Z"),
            Fill = Brushes.White,
            Stretch = Stretch.Uniform,
            Width = taille * 0.28,
            Height = taille * 0.3,
            Opacity = 0.92,
            Margin = new Thickness(taille * 0.05, 0, 0, 0),
        };
        g.Children.Add(lecture);
        g.Children.Add(new TextBlock
        {
            Text = Format.Extension(f.Url),
            Foreground = new SolidColorBrush(Color.FromArgb(0xD0, 0xFF, 0xFF, 0xFF)),
            FontSize = Math.Max(8, taille * 0.11),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, taille * 0.05),
            Visibility = taille >= 40 ? Visibility.Visible : Visibility.Collapsed,
        });
        return g;
    }

    // Generated landscapes in the colors of the Windows 7 sample pictures
    private static readonly (Color ciel, Color horizon, Color sol, Color sol2)[] Palettes =
    {
        (Color.FromRgb(0x2F, 0x7F, 0xD8), Color.FromRgb(0xB8, 0xE2, 0xFF), Color.FromRgb(0x6C, 0xB8, 0x2E), Color.FromRgb(0x2E, 0x70, 0x12)),
        (Color.FromRgb(0xE8, 0x6A, 0x2A), Color.FromRgb(0xFF, 0xD7, 0x7A), Color.FromRgb(0x8A, 0x3E, 0x1C), Color.FromRgb(0x4A, 0x1E, 0x0E)),
        (Color.FromRgb(0x1D, 0x4E, 0x9A), Color.FromRgb(0x84, 0xC8, 0xF5), Color.FromRgb(0x1F, 0x8F, 0xC2), Color.FromRgb(0x0E, 0x4B, 0x7A)),
        (Color.FromRgb(0xC9, 0x8E, 0xD9), Color.FromRgb(0xFF, 0xE1, 0xF0), Color.FromRgb(0x4F, 0x9E, 0x3E), Color.FromRgb(0x2A, 0x5E, 0x22)),
        (Color.FromRgb(0x5D, 0xA8, 0xE8), Color.FromRgb(0xF4, 0xF0, 0xD0), Color.FromRgb(0xE0, 0xA4, 0x52), Color.FromRgb(0xA9, 0x6A, 0x2A)),
        (Color.FromRgb(0x0F, 0x22, 0x44), Color.FromRgb(0x3E, 0x5C, 0x9A), Color.FromRgb(0x24, 0x3A, 0x22), Color.FromRgb(0x0E, 0x18, 0x10)),
        (Color.FromRgb(0x7A, 0xC7, 0xF0), Color.FromRgb(0xE9, 0xF8, 0xFF), Color.FromRgb(0xF2, 0xF6, 0xFA), Color.FromRgb(0xB9, 0xC9, 0xD8)),
    };

    private static FrameworkElement Paysage(Fichier f, double taille)
    {
        var r = new Random(f.Url.GetHashCode());
        var p = Palettes[r.Next(Palettes.Length)];
        double h = taille;
        double ligne = h * (0.45 + r.NextDouble() * 0.2);
        var g = new Grid { Width = taille, Height = taille, ClipToBounds = true };
        g.Children.Add(new Rectangle { Fill = new LinearGradientBrush(p.ciel, p.horizon, 90) });
        var soleil = new Ellipse
        {
            Width = h * 0.22, Height = h * 0.22,
            Fill = new RadialGradientBrush(Color.FromArgb(0xF0, 0xFF, 0xF6, 0xC8), Color.FromArgb(0x00, 0xFF, 0xF6, 0xC8)),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(h * (0.15 + r.NextDouble() * 0.6), h * (0.1 + r.NextDouble() * 0.2), 0, 0),
        };
        g.Children.Add(soleil);
        double a = ligne - h * r.NextDouble() * 0.15, b = ligne + h * (r.NextDouble() - 0.5) * 0.2;
        var colline = Geometry.Parse(FormattableString.Invariant(
            $"M0,{a} C{h * 0.3},{a - h * 0.18} {h * 0.55},{b + h * 0.12} {h},{b - h * 0.08} V{h} H0 Z"));
        g.Children.Add(new Path { Data = colline, Fill = new LinearGradientBrush(p.sol, p.sol2, 90) });
        if (f.Type == "gif")
            g.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xB0, 0, 0, 0)), CornerRadius = new CornerRadius(2),
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 3, 3), Padding = new Thickness(3, 0, 3, 1),
                Child = new TextBlock { Text = "GIF", Foreground = Brushes.White, FontSize = Math.Max(7, taille * 0.1), FontWeight = FontWeights.Bold },
                Visibility = taille >= 40 ? Visibility.Visible : Visibility.Collapsed,
            });
        return g;
    }
}
