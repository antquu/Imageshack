// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ImageShackAdmin.Aero;
using ImageShackAdmin.Donnees;
using ImageShackAdmin.Vues;

namespace ImageShackAdmin;

public sealed class ElementNav
{
    public string Titre { get; init; } = "";
    public ImageSource? Icone { get; init; }
    public string Cle { get; init; } = "";
    public string Section { get; init; } = "";
    public Thickness Retrait { get; init; }
    public bool Groupe { get; init; }
}

// What every page of the window provides
public interface IVue
{
    string SousTitre { get; }
    string Resume { get; }
    void Rafraichir();
}

public partial class MainWindow : FenetreAero
{
    public const string Site = "https://imageshack.vercel.app";

    private readonly Reglages reglages = Reglages.Charger();
    private readonly List<ElementNav> elements = new();
    private readonly List<string> historique = new();
    private int position = -1;
    private bool navigationInterne;
    private readonly DispatcherTimer minuterie = new() { Interval = TimeSpan.FromSeconds(60) };
    private string pageCourante = "ensemble";
    private string triFichiers = "recent";
    private IVue? vue;

    public ISource? Source { get; private set; }
    public Statistiques? Stats { get; private set; }
    public int Jours => reglages.Jours;
    public string Affichage { get => reglages.Affichage; set { reglages.Affichage = value; reglages.Sauver(); } }

    public MainWindow()
    {
        InitializeComponent();
        ConstruireNavigation();
        TextePeriode.Text = TextePeriodeDe(reglages.Jours);
        AfficherDetails(null);
        minuterie.Tick += async (_, _) => await Actualiser(silencieux: true);
        Loaded += async (_, _) => await Demarrer();
        PreviewKeyDown += async (_, e) =>
        {
            if (e.Key == Key.F5) { e.Handled = true; await Actualiser(); }
            else if (e.SystemKey == Key.Left && Keyboard.Modifiers == ModifierKeys.Alt) { e.Handled = true; Precedent_Click(this, e); }
            else if (e.SystemKey == Key.Right && Keyboard.Modifiers == ModifierKeys.Alt) { e.Handled = true; Suivant_Click(this, e); }
            else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control) { e.Handled = true; Recherche.Focus(); }
        };
    }

    public ImageSource Icone(string cle) => (ImageSource)FindResource(cle);

    private void ConstruireNavigation()
    {
        void Groupe(string titre, string icone, string cle, string section)
            => elements.Add(new ElementNav { Titre = titre, Icone = Icone(icone), Cle = cle, Section = section, Groupe = true });
        void Element(string titre, string icone, string cle, string section)
            => elements.Add(new ElementNav { Titre = titre, Icone = Icone(icone), Cle = cle, Section = section, Retrait = new Thickness(18, 0, 0, 0) });

        Groupe("Favoris", "Ico.Etoile", "ensemble", "Favoris");
        Element("Vue d'ensemble", "Ico.Tableau", "ensemble", "Favoris");
        Element("Derniers envois", "Ico.Horloge", "recents", "Favoris");

        Groupe("Fichiers", "Ico.Bibliotheque", "tous", "Fichiers");
        Element("Tous les fichiers", "Ico.Bibliotheque", "tous", "Fichiers");
        Element("Images", "Ico.Image", "images", "Fichiers");
        Element("GIF", "Ico.Gif", "gifs", "Fichiers");
        Element("Vidéos", "Ico.Video", "videos", "Fichiers");
        Element("Les plus vus", "Ico.Oeil", "vus", "Fichiers");
        Element("Les plus lourds", "Ico.Disque", "gros", "Fichiers");

        Groupe("Statistiques", "Ico.Graphique", "activite", "Statistiques");
        Element("Activité", "Ico.Graphique", "activite", "Statistiques");
        Element("Répartitions", "Ico.Camembert", "repartitions", "Statistiques");

        Groupe("Serveur", "Ico.Serveur", "serveur", "Serveur");
        Element("État du service", "Ico.Serveur", "serveur", "Serveur");

        Navigation.ItemsSource = elements;
        // Space above each group, like Explorer's navigation pane
        Navigation.ItemContainerGenerator.StatusChanged += (_, _) =>
        {
            foreach (var e in elements.Where(e => e.Groupe && e != elements[0]))
                if (Navigation.ItemContainerGenerator.ContainerFromItem(e) is ListBoxItem li) li.Margin = new Thickness(0, 12, 0, 0);
        };
    }

    // ---------- Start-up and connection ----------
    private async Task Demarrer()
    {
        var args = Environment.GetCommandLineArgs();
        // IMAGESHACK_ADMIN_KEY skips the sign-in dialog, for scripts and tests
        string? cleEnv = Environment.GetEnvironmentVariable("IMAGESHACK_ADMIN_KEY");
        if (args.Contains("--demo")) Source = new SourceDemo();
        else if (!string.IsNullOrEmpty(cleEnv)) Source = new SourceSupabase(cleEnv);
        else if (reglages.Cle is string cle) Source = new SourceSupabase(cle);
        else if (!DemanderConnexion()) { Close(); return; }

        // --page <key> opens another page first (used to take screenshots)
        int i = Array.IndexOf(args, "--page");
        string depart = i >= 0 && i + 1 < args.Length && Pages.ContainsKey(args[i + 1]) ? args[i + 1] : "ensemble";
        Naviguer(depart);
        await Actualiser();
        if (args.Contains("--connexion")) DemanderConnexion();
        minuterie.Start();
    }

    private bool DemanderConnexion()
    {
        var dialogue = new FenetreConnexion(reglages);
        if (IsVisible) dialogue.Owner = this;
        if (dialogue.ShowDialog() != true || dialogue.SourceChoisie == null) return false;
        Source = dialogue.SourceChoisie;
        return true;
    }

    private async void Connexion_Click(object sender, RoutedEventArgs e)
    {
        if (!DemanderConnexion()) return;
        await Actualiser();
    }

    // ---------- Loading ----------
    public async Task Actualiser(bool silencieux = false)
    {
        if (Source == null) return;
        if (!silencieux) Chargement.Visibility = Visibility.Visible;
        try
        {
            Stats = await Source.Statistiques(reglages.Jours);
            ZoneErreur.Visibility = Visibility.Collapsed;
            AfficherPage(silencieux);
        }
        catch (ErreurSource ex)
        {
            if (silencieux) return;
            Page.Content = null;
            vue = null;
            TexteErreur.Text = ex.Message;
            ZoneErreur.Visibility = Visibility.Visible;
        }
        finally
        {
            Chargement.Visibility = Visibility.Collapsed;
        }
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e) => await Actualiser();

    // ---------- Pages ----------
    private static readonly Dictionary<string, (string titre, string section)> Pages = new()
    {
        ["ensemble"] = ("Vue d'ensemble", "Favoris"),
        ["recents"] = ("Derniers envois", "Favoris"),
        ["tous"] = ("Tous les fichiers", "Fichiers"),
        ["images"] = ("Images", "Fichiers"),
        ["gifs"] = ("GIF", "Fichiers"),
        ["videos"] = ("Vidéos", "Fichiers"),
        ["vus"] = ("Les plus vus", "Fichiers"),
        ["gros"] = ("Les plus lourds", "Fichiers"),
        ["activite"] = ("Activité", "Statistiques"),
        ["repartitions"] = ("Répartitions", "Statistiques"),
        ["serveur"] = ("État du service", "Serveur"),
        ["recherche"] = ("Résultats de la recherche", "Fichiers"),
    };

    public void Naviguer(string cle, bool memoriser = true)
    {
        if (!Pages.ContainsKey(cle)) return;
        if (memoriser && (position < 0 || historique[position] != cle || cle == "recherche"))
        {
            historique.RemoveRange(position + 1, historique.Count - position - 1);
            historique.Add(cle);
            position = historique.Count - 1;
        }
        pageCourante = cle;
        Precedent.IsEnabled = position > 0;
        Suivant.IsEnabled = position < historique.Count - 1;

        navigationInterne = true;
        Navigation.SelectedItem = elements.FirstOrDefault(e => e.Cle == cle && !e.Groupe);
        navigationInterne = false;

        var (titre, section) = Pages[cle];
        TitrePage.Text = cle == "recherche" ? $"Résultats pour « {Recherche.Text.Trim()} »" : titre;
        MajFilAriane(section, cle == "recherche" ? "Recherche" : titre);
        AfficherPage();
    }

    private void AfficherPage(bool conserver = false)
    {
        var section = Pages[pageCourante].section;
        IconeAdresse.Source = Icone(PageIcone());
        bool fichiers = section == "Fichiers" || pageCourante == "recents";
        ZoneTri.Visibility = fichiers ? Visibility.Visible : Visibility.Collapsed;
        BoutonAffichage.Visibility = fichiers ? Visibility.Visible : Visibility.Collapsed;
        IconeAffichage.Source = Icone(Affichage == "icones" ? "Ico.Image" : "Ico.Bibliotheque");
        if (Stats == null || Source == null) return;

        // An automatic refresh keeps the file lists as they are (scroll, selection)
        if (conserver && vue != null)
        {
            vue.Rafraichir();
            if (vue is not VueFichiers) AfficherDetails(null);
            return;
        }

        vue = pageCourante switch
        {
            "ensemble" => new VueEnsemble(this),
            "activite" => new VueActivite(this),
            "repartitions" => new VueRepartitions(this),
            "serveur" => new VueServeur(this),
            "recherche" => new VueFichiers(this, "", triFichiers, Recherche.Text.Trim()),
            "recents" => new VueFichiers(this, "", "recent", "", icones: true),
            "images" => new VueFichiers(this, "image", triFichiers),
            "gifs" => new VueFichiers(this, "gif", triFichiers),
            "videos" => new VueFichiers(this, "video", triFichiers),
            "vus" => new VueFichiers(this, "", "vues"),
            "gros" => new VueFichiers(this, "", "taille"),
            _ => new VueFichiers(this, "", triFichiers),
        };
        Page.Content = vue;
        SousTitrePage.Text = vue.SousTitre;
        TexteTri.Text = vue is VueFichiers vf ? NomTri(vf.Tri) : "";
        AfficherDetails(null);
    }

    public void MajSousTitre(string texte) => SousTitrePage.Text = texte;

    private static string NomTri(string tri) => tri switch
    {
        "ancien" => "Date (plus ancien)",
        "vues" => "Vues",
        "taille" => "Taille",
        "nom" => "Nom",
        _ => "Date",
    };

    private void MajFilAriane(string section, string titre)
    {
        FilAriane.Children.Clear();
        void Partie(string texte, string? cle)
        {
            var chevron = new Button { Style = (Style)FindResource("BoutonAdresse"), Padding = new Thickness(3, 0, 3, 0), Content = new System.Windows.Shapes.Path { Data = Geometry.Parse("M0,0 L4,3.5 L0,7 Z"), Fill = Brushes.Black } };
            chevron.Click += (_, _) => MenuSection(chevron);
            FilAriane.Children.Add(chevron);
            var b = new Button { Style = (Style)FindResource("BoutonAdresse"), Content = texte, Padding = new Thickness(4, 0, 4, 0) };
            if (cle != null) b.Click += (_, _) => Naviguer(cle);
            FilAriane.Children.Add(b);
        }
        Partie("ImageShack", "ensemble");
        if (section != "Favoris") Partie(section, elements.First(e => e.Section == section && e.Groupe).Cle);
        if (titre != section) Partie(titre, null);
    }

    // The breadcrumb arrows open the list of pages, as in Explorer
    private void MenuSection(FrameworkElement ancre)
    {
        var menu = new ContextMenu { PlacementTarget = ancre, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        foreach (var e in elements.Where(x => !x.Groupe))
        {
            var item = new MenuItem { Header = e.Titre, Icon = new Image { Source = e.Icone, Width = 16, Height = 16 }, FontWeight = e.Cle == pageCourante ? FontWeights.Bold : FontWeights.Normal };
            item.Click += (_, _) => Naviguer(e.Cle);
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private void Navigation_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (navigationInterne || Navigation.SelectedItem is not ElementNav el) return;
        Naviguer(el.Cle);
    }

    private void Precedent_Click(object sender, RoutedEventArgs e)
    {
        if (position <= 0) return;
        position--;
        Naviguer(historique[position], memoriser: false);
    }

    private void Suivant_Click(object sender, RoutedEventArgs e)
    {
        if (position >= historique.Count - 1) return;
        position++;
        Naviguer(historique[position], memoriser: false);
    }

    private void Historique_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu { PlacementTarget = (UIElement)sender, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        for (int i = historique.Count - 1; i >= Math.Max(0, historique.Count - 12); i--)
        {
            int index = i;
            var item = new MenuItem { Header = Pages[historique[i]].titre, IsChecked = i == position };
            item.Click += (_, _) => { position = index; Naviguer(historique[index], memoriser: false); };
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    // ---------- Search ----------
    private void Recherche_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Naviguer(Recherche.Text.Trim().Length == 0 ? "tous" : "recherche");
        else if (e.Key == Key.Escape) { Recherche.Text = ""; Naviguer("tous"); }
    }

    // ---------- Command bar ----------
    private ContextMenu MenuSous(object ancre)
        => new() { PlacementTarget = (UIElement)ancre, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };

    private MenuItem Item(string texte, RoutedEventHandler action, string? icone = null, string? raccourci = null)
    {
        var m = new MenuItem { Header = texte, InputGestureText = raccourci ?? "" };
        if (icone != null) m.Icon = new Image { Source = Icone(icone), Width = 16, Height = 16 };
        m.Click += action;
        return m;
    }

    private void Organiser_Click(object sender, RoutedEventArgs e)
    {
        var menu = MenuSous(sender);
        menu.Items.Add(Item("Actualiser", Actualiser_Click, "Ico.Actualiser", "F5"));
        menu.Items.Add(Item("Exporter la liste...", Exporter_Click, "Ico.Exporter"));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Paramètres de connexion...", Connexion_Click, "Ico.Cle"));
        menu.Items.Add(Item("Se déconnecter", async (_, _) =>
        {
            reglages.MemoriserCle(null);
            reglages.Sauver();
            if (!DemanderConnexion()) { Close(); return; }
            await Actualiser();
        }));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Fermer", (_, _) => Close(), null, "Alt+F4"));
        menu.IsOpen = true;
    }

    private static string TextePeriodeDe(int jours) => jours switch
    {
        7 => "7 derniers jours",
        30 => "30 derniers jours",
        90 => "3 derniers mois",
        365 => "12 derniers mois",
        _ => $"{jours} derniers jours",
    };

    private void Periode_Click(object sender, RoutedEventArgs e)
    {
        var menu = MenuSous(sender);
        foreach (int j in new[] { 7, 30, 90, 365 })
        {
            var item = new MenuItem { Header = TextePeriodeDe(j), IsCheckable = true, IsChecked = reglages.Jours == j };
            item.Click += async (_, _) =>
            {
                reglages.Jours = j;
                reglages.Sauver();
                TextePeriode.Text = TextePeriodeDe(j);
                await Actualiser();
            };
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private void Tri_Click(object sender, RoutedEventArgs e)
    {
        if (vue is not VueFichiers vf) return;
        var menu = MenuSous(sender);
        foreach (var t in new[] { "recent", "ancien", "nom", "taille", "vues" })
        {
            var item = new MenuItem { Header = NomTri(t), IsCheckable = true, IsChecked = vf.Tri == t };
            item.Click += (_, _) => { triFichiers = t; TexteTri.Text = NomTri(t); vf.Trier(t); };
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private void Affichage_Click(object sender, RoutedEventArgs e)
    {
        var menu = MenuSous(sender);
        foreach (var (cle, texte, icone) in new[] { ("icones", "Grandes icônes", "Ico.Image"), ("details", "Détails", "Ico.Bibliotheque") })
        {
            var item = new MenuItem { Header = texte, IsCheckable = true, IsChecked = Affichage == cle, Icon = new Image { Source = Icone(icone), Width = 16, Height = 16 } };
            item.Click += (_, _) =>
            {
                Affichage = cle;
                IconeAffichage.Source = Icone(icone);
                if (vue is VueFichiers vf) vf.ChangerAffichage(cle == "icones");
            };
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private async void Exporter_Click(object sender, RoutedEventArgs e)
    {
        if (Source == null) return;
        var dialogue = new Microsoft.Win32.SaveFileDialog
        {
            Title = "Exporter la liste des fichiers",
            FileName = $"imageshack-fichiers-{DateTime.Now:yyyy-MM-dd}.csv",
            Filter = "Fichier CSV (séparateur point-virgule)|*.csv",
        };
        if (dialogue.ShowDialog(this) != true) return;
        Chargement.Visibility = Visibility.Visible;
        try
        {
            var page = await Source.Fichiers(1, 5000, "", "", "", "recent");
            var sb = new StringBuilder("Date;Nom;Type;Taille (octets);Hébergeur;Source;Page;Langue;Pays;Vues;Adresse;Page ImageShack\r\n");
            static string C(string? v) => "\"" + (v ?? "").Replace("\"", "\"\"") + "\"";
            foreach (var f in page.Items)
                sb.Append(string.Join(";", Format.DateHeure(f.T), C(f.Nom), Format.TypeFichier(f), f.Taille?.ToString() ?? "", Format.Hebergeur(f.Hebergeur),
                    Format.Source(f.Source), C(Format.Page(f.Page)), Format.Langue(f.Langue), C(Format.Pays(f.Pays)), f.Vues, f.Url, Format.PageImageShack(f))).Append("\r\n");
            await File.WriteAllTextAsync(dialogue.FileName, sb.ToString(), new UTF8Encoding(true));
            AfficherDetails(null, $"{Format.Nombre(page.Items.Count)} fichiers exportés dans {Path.GetFileName(dialogue.FileName)}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "L'exportation a échoué :\n" + ex.Message, "ImageShack Admin", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { Chargement.Visibility = Visibility.Collapsed; }
    }

    private void Site_Click(object sender, RoutedEventArgs e) => Ouvrir(Site);

    private void Aide_Click(object sender, RoutedEventArgs e) => new FenetreAPropos { Owner = this }.ShowDialog();

    public static void Ouvrir(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { /* no browser */ }
    }

    // ---------- Details pane ----------
    public void AfficherDetails(Fichier? f, string? message = null)
    {
        VoletDetails.Children.Clear();
        VoletDetails.ColumnDefinitions.Clear();
        VoletDetails.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64) });
        VoletDetails.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        if (f == null)
        {
            VoletDetails.Children.Add(new Image { Source = Icone(PageIcone()), Width = 48, Height = 48, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top });
            var texte = new StackPanel { Margin = new Thickness(4, 4, 0, 0) };
            Grid.SetColumn(texte, 1);
            texte.Children.Add(new TextBlock { Text = message ?? (Stats == null ? "Pas encore de données" : vue?.Resume ?? ""), FontSize = 12 });
            if (Stats != null && Source != null)
                texte.Children.Add(new TextBlock
                {
                    Text = $"Source : {Source.Nom}  ·  Mis à jour à {Format.Date(Stats.Genere):HH:mm:ss}  ·  Actualisation automatique toutes les minutes",
                    Foreground = (Brush)FindResource("Texte.Gris"),
                    Margin = new Thickness(0, 4, 0, 0),
                });
            VoletDetails.Children.Add(texte);
            return;
        }

        var cadre = new Border { Style = (Style)FindResource("CadreMiniature"), Width = 54, Height = 54, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        cadre.Child = Miniatures.Creer(f, 50, Source is SourceDemo);
        VoletDetails.Children.Add(cadre);

        var grille = new Grid { Margin = new Thickness(4, 0, 0, 0) };
        Grid.SetColumn(grille, 1);
        for (int i = 0; i < 7; i++) grille.ColumnDefinitions.Add(new ColumnDefinition { Width = i == 0 ? new GridLength(200) : GridLength.Auto });
        for (int i = 0; i < 3; i++) grille.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        void Ajouter(UIElement el, int ligne, int colonne)
        {
            Grid.SetRow(el, ligne);
            Grid.SetColumn(el, colonne);
            grille.Children.Add(el);
        }
        Ajouter(new TextBlock { Text = f.Nom, FontSize = 12, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 0, 12, 2) }, 0, 0);
        Ajouter(new TextBlock { Text = Format.TypeFichier(f), Foreground = (Brush)FindResource("Texte.Gris"), Margin = new Thickness(0, 0, 0, 2) }, 1, 0);
        var lien = new Button { Style = (Style)FindResource("Lien"), Content = "Ouvrir la page ImageShack", HorizontalAlignment = HorizontalAlignment.Left };
        lien.Click += (_, _) => Ouvrir(Format.PageImageShack(f));
        Ajouter(lien, 2, 0);

        (string, string)[] proprietes =
        {
            ("Envoyé le :", Format.DateHeure(f.T)), ("Taille :", Format.Octets(f.Taille) is { Length: > 0 } t ? t : "Inconnue"), ("Vues :", Format.Nombre(f.Vues)),
            ("Hébergeur :", Format.Hebergeur(f.Hebergeur)), ("Envoyé par :", Format.Source(f.Source)), ("Page :", Format.Page(f.Page)),
            ("Pays :", Format.Pays(f.Pays)), ("Langue :", Format.Langue(f.Langue)),
            ("Dernière vue :", f.DerniereVue is long dv ? Format.Il(dv) : "Jamais"),
        };
        for (int i = 0; i < proprietes.Length; i++)
        {
            int colonne = 1 + i / 3 * 2, ligne = i % 3;
            Ajouter(new TextBlock { Text = proprietes[i].Item1, Style = (Style)FindResource("EtiquetteDetails") }, ligne, colonne);
            Ajouter(new TextBlock { Text = proprietes[i].Item2, Style = (Style)FindResource("ValeurDetails") }, ligne, colonne + 1);
        }
        VoletDetails.Children.Add(grille);
    }

    private string PageIcone() => pageCourante switch
    {
        "ensemble" => "Ico.Tableau",
        "recents" => "Ico.Horloge",
        "activite" => "Ico.Graphique",
        "repartitions" => "Ico.Camembert",
        "serveur" => "Ico.Serveur",
        "images" => "Ico.Image",
        "gifs" => "Ico.Gif",
        "videos" => "Ico.Video",
        "vus" => "Ico.Oeil",
        "gros" => "Ico.Disque",
        _ => "Ico.Bibliotheque",
    };
}
