// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ImageShackAdmin.Aero;
using ImageShackAdmin.Donnees;
using ImageShackAdmin.Vues;

namespace ImageShackAdmin;

// Windows 7 dialog layout: white content with a blue main instruction, grey button
// strip at the bottom, inside the glass frame
internal static class Dialogue
{
    public static FrameworkElement Corps(UIElement contenu, UIElement? gauche, params Button[] boutons)
    {
        var bas = new DockPanel { LastChildFill = false };
        if (gauche != null)
        {
            DockPanel.SetDock(gauche, Dock.Left);
            bas.Children.Add(gauche);
        }
        foreach (var b in boutons.Reverse())
        {
            b.MinWidth = 75;
            b.Height = 23;
            b.Margin = new Thickness(8, 0, 0, 0);
            DockPanel.SetDock(b, Dock.Right);
            bas.Children.Add(b);
        }
        var bande = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xDF, 0xDF, 0xDF)),
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(12, 10, 12, 10),
            Child = bas,
        };
        DockPanel.SetDock(bande, Dock.Bottom);
        var dock = new DockPanel();
        dock.Children.Add(bande);
        dock.Children.Add(new Border { Padding = new Thickness(12, 12, 14, 14), Child = contenu });
        return new Border
        {
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xDB, 0xEC, 0xFD)),
            BorderThickness = new Thickness(1),
            Child = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(0x62, 0x6C, 0x76)), BorderThickness = new Thickness(1), Background = Brushes.White, Child = dock },
        };
    }

    public static TextBlock Instruction(string texte) => new()
    {
        Text = texte,
        FontSize = 15.5,
        Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0x33, 0x99)),
        Margin = new Thickness(0, 0, 0, 8),
        TextWrapping = TextWrapping.Wrap,
    };
}

public sealed class FenetreConnexion : FenetreAero
{
    private readonly Reglages reglages;
    private readonly PasswordBox cle = new() { Height = 23, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly CheckBox memoriser = new() { Content = "Mémoriser le mot de passe sur cet ordinateur", IsChecked = true, Margin = new Thickness(0, 10, 0, 0) };
    private readonly TextBlock erreur = new() { TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(0xC0, 0x00, 0x00)) };
    private readonly StackPanel zoneErreur = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0), Visibility = Visibility.Collapsed };
    private readonly Button ok = new() { Content = "OK", IsDefault = true };

    public ISource? SourceChoisie { get; private set; }

    public FenetreConnexion(Reglages reglages)
    {
        this.reglages = reglages;
        Title = "Connexion à ImageShack Admin";
        Icon = Ui.Icone("Ico.Cle");
        Width = 480;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;
        AfficherAgrandir = false;
        ShowInTaskbar = true;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var contenu = new Grid();
        contenu.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
        contenu.ColumnDefinitions.Add(new ColumnDefinition());
        contenu.Children.Add(new Image { Source = Ui.Icone("Ico.Cle"), Width = 32, Height = 32, VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Left });
        var pile = new StackPanel();
        Grid.SetColumn(pile, 1);
        pile.Children.Add(Dialogue.Instruction("Connexion aux statistiques ImageShack"));
        pile.Children.Add(new TextBlock
        {
            Text = "Les statistiques sont gardées dans la base Supabase d'ImageShack. Saisissez le mot de passe administrateur défini dans la base (prive.reglages).",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 12),
        });
        pile.Children.Add(new Label { Content = "_Mot de passe administrateur :", Target = cle, Padding = new Thickness(0, 0, 0, 3) });
        pile.Children.Add(cle);
        pile.Children.Add(memoriser);
        zoneErreur.Children.Add(new Image { Source = Ui.Icone("Ico.Erreur"), Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 6, 0) });
        zoneErreur.Children.Add(erreur);
        erreur.MaxWidth = 360;
        pile.Children.Add(zoneErreur);
        contenu.Children.Add(pile);

        var demo = new Button { Style = (Style)Application.Current.FindResource("Lien"), Content = "Essayer avec des données de démonstration", VerticalAlignment = VerticalAlignment.Center };
        demo.Click += (_, _) => { SourceChoisie = new SourceDemo(); DialogResult = true; };
        var annuler = new Button { Content = "Annuler", IsCancel = true };
        ok.Click += async (_, _) => await Valider();
        Content = Dialogue.Corps(contenu, demo, ok, annuler);
        Loaded += (_, _) => cle.Focus();
    }

    private async Task Valider()
    {
        if (cle.Password.Length < 16)
        {
            Erreur("Le mot de passe administrateur fait au moins 16 caractères.");
            return;
        }
        ok.IsEnabled = false;
        Cursor = System.Windows.Input.Cursors.Wait;
        try
        {
            var source = new SourceSupabase(cle.Password);
            await source.Statistiques(7);
            reglages.MemoriserCle(memoriser.IsChecked == true ? cle.Password : null);
            reglages.Sauver();
            SourceChoisie = source;
            DialogResult = true;
        }
        catch (ErreurSource e)
        {
            Erreur(e.Message);
        }
        finally
        {
            ok.IsEnabled = true;
            Cursor = null;
        }
    }

    private void Erreur(string message)
    {
        erreur.Text = message;
        zoneErreur.Visibility = Visibility.Visible;
    }
}

public sealed class FenetreAPropos : FenetreAero
{
    public FenetreAPropos()
    {
        Title = "À propos d'ImageShack Admin";
        Icon = Ui.Icone("Ico.Aide");
        Width = 430;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;
        AfficherAgrandir = false;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var pile = new StackPanel();
        var entete = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
        entete.Children.Add(new Image { Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/Images/papillon-48.png")), Width = 48, Height = 48, Margin = new Thickness(0, 0, 12, 0) });
        var titre = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        titre.Children.Add(new TextBlock { Text = "ImageShack Admin", FontSize = 20, Foreground = Ui.Pinceau("Texte.Bleu") });
        titre.Children.Add(Ui.Gris($"Version {typeof(FenetreAPropos).Assembly.GetName().Version?.ToString(3)}"));
        entete.Children.Add(titre);
        pile.Children.Add(entete);
        pile.Children.Add(new Separator { Margin = new Thickness(0, 0, 0, 10) });
        pile.Children.Add(new TextBlock { Text = "Tableau de bord des envois d'ImageShack : fichiers hébergés, vues, répartitions et état des envois.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) });
        pile.Children.Add(new TextBlock { Text = "© 2026 ImageShack. An Antoine Adam Production.", Margin = new Thickness(0, 0, 0, 2) });
        pile.Children.Add(Ui.Gris("Logiciel libre sous licence GNU GPL v3 ou ultérieure."));
        var lien = new Button { Style = (Style)Application.Current.FindResource("Lien"), Content = "github.com/antquu/Imageshack", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 0) };
        lien.Click += (_, _) => MainWindow.Ouvrir("https://github.com/antquu/Imageshack");
        pile.Children.Add(lien);
        var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true };
        ok.Click += (_, _) => Close();
        Content = Dialogue.Corps(pile, null, ok);
    }
}
