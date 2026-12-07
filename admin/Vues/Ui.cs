// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ImageShackAdmin.Vues;

// Small builders shared by the pages
internal static class Ui
{
    public static Brush Pinceau(string cle) => (Brush)Application.Current.FindResource(cle);
    public static ImageSource Icone(string cle) => (ImageSource)Application.Current.FindResource(cle);

    // Explorer group header: "Hard Disk Drives (2)" in blue with a fading line
    public static ContentControl Entete(string texte) => new()
    {
        Content = texte,
        Style = (Style)Application.Current.FindResource("EnteteGroupe"),
    };

    public static TextBlock Texte(string t, double taille = 12, Brush? couleur = null, FontWeight? poids = null) => new()
    {
        Text = t,
        FontSize = taille,
        Foreground = couleur ?? Brushes.Black,
        FontWeight = poids ?? FontWeights.Normal,
        TextTrimming = TextTrimming.CharacterEllipsis,
    };

    public static TextBlock Gris(string t, double taille = 12) => Texte(t, taille, Pinceau("Texte.Gris"));

    // Content tile with Explorer's hover box (like the items of the Control Panel)
    public static ListBoxItem Tuile(string icone, string valeur, string libelle, string? detail, double largeur = 232)
    {
        var g = new Grid { Width = largeur - 12, Height = 56 };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
        g.ColumnDefinitions.Add(new ColumnDefinition());
        g.Children.Add(new Image { Source = Icone(icone), Width = 32, Height = 32, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(2, 4, 0, 0) });
        var texte = new StackPanel();
        Grid.SetColumn(texte, 1);
        texte.Children.Add(Texte(valeur, 19, Pinceau("Texte.Bleu")));
        texte.Children.Add(Texte(libelle));
        if (detail != null) texte.Children.Add(Gris(detail, 11));
        g.Children.Add(texte);
        return new ListBoxItem { Content = g, Style = (Style)Application.Current.FindResource("ElementListe"), Padding = new Thickness(4, 3, 4, 3) };
    }

    // List that looks like Explorer's content area: no border, Windows 7 hover and selection
    public static ListBox ListeTuiles()
    {
        var l = new ListBox { BorderThickness = new Thickness(0), Background = Brushes.Transparent, Padding = new Thickness(0) };
        l.ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(WrapPanel)));
        ScrollViewer.SetHorizontalScrollBarVisibility(l, ScrollBarVisibility.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(l, ScrollBarVisibility.Disabled);
        l.PreviewMouseWheel += (s, e) =>
        {
            // Let the page scroll, not the inner list
            e.Handled = true;
            DependencyObject? parent = VisualTreeHelper.GetParent((DependencyObject)s);
            while (parent != null && parent is not ScrollViewer) parent = VisualTreeHelper.GetParent(parent);
            if (parent is ScrollViewer sv) sv.ScrollToVerticalOffset(sv.VerticalOffset - e.Delta / 3.0);
        };
        return l;
    }

    // Page body: white, scrolls vertically, 14 px margin like Explorer's content
    public static (ScrollViewer defilement, StackPanel corps) Page()
    {
        var corps = new StackPanel { Margin = new Thickness(14, 2, 16, 16) };
        var defilement = new ScrollViewer { Content = corps, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Background = Brushes.White };
        return (defilement, corps);
    }

    public static string Variation(int aujourdhui, int hier)
    {
        if (hier == 0) return aujourdhui == 0 ? "Comme hier" : "Hier : aucun";
        double d = (aujourdhui - hier) * 100.0 / hier;
        return $"{(d >= 0 ? "+" : "")}{d:0} % par rapport à hier ({hier})";
    }

    public static string Pourcent(double part) => (part * 100).ToString(part < 0.1 ? "0.#" : "0", Donnees.Format.Fr) + " %";
}
