// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using ImageShackAdmin.Donnees;

namespace ImageShackAdmin.Vues;

// One row of the file list, with the texts Explorer would show
public sealed class LigneFichier
{
    public Fichier F { get; }
    private readonly bool demo;
    private FrameworkElement? vignette;

    public LigneFichier(Fichier f, bool demo)
    {
        F = f;
        this.demo = demo;
        Icone = Ui.Icone(f.Type switch { "video" => "Ico.Video", "gif" => "Ico.Gif", _ => "Ico.Image" });
    }

    public string Nom => F.Nom;
    public string Date => Format.DateHeure(F.T);
    public string Type => Format.TypeFichier(F);
    public string Taille => Format.Octets(F.Taille);
    public string Vues => Format.Nombre(F.Vues);
    public string Hebergeur => Format.Hebergeur(F.Hebergeur);
    public string Source => Format.Source(F.Source);
    public string Pays => Format.Pays(F.Pays);
    public ImageSource Icone { get; }
    public string Infobulle => $"{F.Nom}\nType : {Type}\nTaille : {Taille}\nEnvoyé le : {Date}\nVues : {Vues}";

    // Large icon, built when first shown
    public FrameworkElement Vignette => vignette ??= Creer();

    private FrameworkElement Creer()
    {
        var cadre = new Border { Style = (Style)Application.Current.FindResource("CadreMiniature"), Width = 100, Height = 100, HorizontalAlignment = HorizontalAlignment.Center };
        cadre.Child = Miniatures.Creer(F, 96, demo);
        return cadre;
    }
}

public sealed class VueFichiers : UserControl, IVue
{
    private const int ParPage = 100;
    private readonly MainWindow fenetre;
    private readonly string type;
    private readonly string recherche;
    private readonly ObservableCollection<LigneFichier> lignes = new();
    private readonly Grid racine = new();
    private readonly Button plus;
    private ListView? details;
    private ListBox? icones;
    private int page;
    private int total;
    private bool enCours;

    public string Tri { get; private set; }

    public VueFichiers(MainWindow fenetre, string type, string tri, string recherche = "", bool icones = false)
    {
        this.fenetre = fenetre;
        this.type = type;
        this.recherche = recherche;
        Tri = tri;
        racine.RowDefinitions.Add(new RowDefinition());
        racine.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        plus = new Button { Content = "Afficher les 100 suivants", Height = 23, Padding = new Thickness(12, 0, 12, 0), Margin = new Thickness(0, 6, 0, 8), HorizontalAlignment = HorizontalAlignment.Center, Visibility = Visibility.Collapsed };
        plus.Click += async (_, _) => await Charger(page + 1);
        Grid.SetRow(plus, 1);
        racine.Children.Add(plus);
        Content = racine;
        ChangerAffichage(icones || fenetre.Affichage == "icones");
        _ = Charger(1);
    }

    public string SousTitre => recherche != ""
        ? "Recherche dans les noms et les adresses des fichiers"
        : type switch { "image" => "Photos, captures et images fixes", "gif" => "Images GIF", "video" => "Vidéos (MP4, WEBM, MOV, MKV...)", _ => "Tous les fichiers envoyés sur ImageShack" };

    public string Resume => total == 0 && !enCours ? "Aucun fichier" : $"{Format.Nombre(total)} élément{(total > 1 ? "s" : "")}";

    public void Rafraichir() => _ = Charger(1, conserver: true);

    public void Trier(string tri)
    {
        Tri = tri;
        if (details != null) ChangerAffichage(false); // redraws the sort chevron
        _ = Charger(1);
    }

    private async Task Charger(int numero, bool conserver = false)
    {
        if (fenetre.Source == null || enCours) return;
        enCours = true;
        try
        {
            var p = await fenetre.Source.Fichiers(numero, conserver ? Math.Max(ParPage, lignes.Count) : ParPage, recherche, type, "", Tri);
            bool demo = fenetre.Source is SourceDemo;
            var selection = (details?.SelectedItem ?? icones?.SelectedItem) as LigneFichier;
            if (numero == 1) lignes.Clear();
            if (vide != null) { racine.Children.Remove(vide); vide = null; }
            foreach (var f in p.Items) lignes.Add(new LigneFichier(f, demo));
            if (selection != null)
            {
                var memeFichier = lignes.FirstOrDefault(l => l.F.Url == selection.F.Url);
                if (details != null) details.SelectedItem = memeFichier;
                if (icones != null) icones.SelectedItem = memeFichier;
            }
            page = conserver ? Math.Max(1, (int)Math.Ceiling(lignes.Count / (double)ParPage)) : p.Page;
            total = p.Total;
            plus.Visibility = lignes.Count < total ? Visibility.Visible : Visibility.Collapsed;
            plus.Content = $"Afficher les {Math.Min(ParPage, total - lignes.Count)} suivants ({Format.Nombre(lignes.Count)} sur {Format.Nombre(total)})";
            if (selection == null) fenetre.AfficherDetails(null);
            if (lignes.Count == 0) AfficherVide();
        }
        catch (ErreurSource e)
        {
            fenetre.AfficherDetails(null, e.Message);
        }
        finally { enCours = false; }
    }

    private TextBlock? vide;

    private void AfficherVide()
    {
        vide = new TextBlock
        {
            Text = recherche != "" ? "Aucun élément ne correspond à votre recherche." : "Ce dossier est vide.",
            Foreground = Ui.Pinceau("Texte.Gris"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 24, 0, 0),
            IsHitTestVisible = false,
        };
        racine.Children.Add(vide);
    }

    public void ChangerAffichage(bool grandesIcones)
    {
        // Thumbnails belong to one list at a time: the rows are rebuilt
        if (lignes.Count > 0)
        {
            var copie = lignes.Select(l => new LigneFichier(l.F, fenetre.Source is SourceDemo)).ToList();
            lignes.Clear();
            foreach (var l in copie) lignes.Add(l);
        }
        if (details != null) racine.Children.Remove(details);
        if (icones != null) racine.Children.Remove(icones);
        details = null;
        icones = null;
        Selector liste;
        if (grandesIcones)
        {
            icones = new ListBox
            {
                ItemsSource = lignes,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(8, 6, 8, 6),
                ItemContainerStyle = (Style)FindResource("ElementListe"),
                ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(WrapPanel))),
                ItemTemplate = Modele(@"<StackPanel Width='112' ToolTip='{Binding Infobulle}'>
                    <ContentPresenter Content='{Binding Vignette}' Height='100' Margin='0,2,0,0'/>
                    <TextBlock Text='{Binding Nom}' TextAlignment='Center' TextWrapping='Wrap' MaxHeight='32' TextTrimming='CharacterEllipsis' Margin='0,5,0,1'/>
                </StackPanel>"),
            };
            ScrollViewer.SetHorizontalScrollBarVisibility(icones, ScrollBarVisibility.Disabled);
            liste = icones;
        }
        else
        {
            var vue = new GridView { AllowsColumnReorder = true };
            void Colonne(string titre, string modele, double largeur, string tri)
            {
                // The sorted column shows a small chevron on top, like Explorer
                object contenu = titre;
                if (tri != "" && (tri == Tri || (tri == "recent" && Tri == "ancien")))
                {
                    var g = new Grid();
                    g.Children.Add(new TextBlock { Text = titre, Margin = new Thickness(0, 3, 0, 0) });
                    g.Children.Add(new System.Windows.Shapes.Path
                    {
                        Data = Geometry.Parse(Tri == "ancien" || Tri == "nom" ? "M0,3.5 L3.5,0 L7,3.5" : "M0,0 L3.5,3.5 L7,0"),
                        Stroke = new SolidColorBrush(Color.FromRgb(0x56, 0x7C, 0xA4)), StrokeThickness = 1,
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -1, 0, 0),
                    });
                    contenu = g;
                }
                var entete = new GridViewColumnHeader { Content = contenu, Tag = tri, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(6, 0, 4, 0) };
                entete.Click += (_, _) => { if (tri != "") { Trier(tri == "recent" && Tri == "recent" ? "ancien" : tri); } };
                vue.Columns.Add(new GridViewColumn { Header = entete, Width = largeur, CellTemplate = Modele(modele) });
            }
            Colonne("Nom", @"<StackPanel Orientation='Horizontal' ToolTip='{Binding Infobulle}'>
                    <Image Source='{Binding Icone}' Width='16' Height='16' Margin='0,0,6,0'/>
                    <TextBlock Text='{Binding Nom}' Foreground='Black' TextTrimming='CharacterEllipsis' VerticalAlignment='Center'/></StackPanel>", 250, "nom");
            Colonne("Date d'envoi", "<TextBlock Text='{Binding Date}' Foreground='#5A6779'/>", 120, "recent");
            Colonne("Type", "<TextBlock Text='{Binding Type}' Foreground='#5A6779'/>", 92, "");
            Colonne("Taille", "<TextBlock Text='{Binding Taille}' Foreground='#5A6779' TextAlignment='Right' Width='62'/>", 78, "taille");
            Colonne("Vues", "<TextBlock Text='{Binding Vues}' Foreground='#5A6779' TextAlignment='Right' Width='42'/>", 58, "vues");
            Colonne("Hébergeur", "<TextBlock Text='{Binding Hebergeur}' Foreground='#5A6779'/>", 82, "");
            Colonne("Envoyé par", "<TextBlock Text='{Binding Source}' Foreground='#5A6779'/>", 112, "");
            Colonne("Pays", "<TextBlock Text='{Binding Pays}' Foreground='#5A6779'/>", 100, "");
            details = new ListView
            {
                ItemsSource = lignes,
                View = vue,
                BorderThickness = new Thickness(0),
                ItemContainerStyle = (Style)FindResource("ElementDetails"),
                Padding = new Thickness(2, 0, 2, 0),
            };
            VirtualizingPanel.SetIsVirtualizing(details, true);
            liste = details;
        }
        liste.SelectionChanged += (_, _) => fenetre.AfficherDetails((liste.SelectedItem as LigneFichier)?.F);
        liste.MouseDoubleClick += (_, e) =>
        {
            if (liste.SelectedItem is LigneFichier l && e.OriginalSource is DependencyObject d && ItemsControl.ContainerFromElement(liste, d) != null)
                MainWindow.Ouvrir(Format.PageImageShack(l.F));
        };
        liste.ContextMenuOpening += (_, e) =>
        {
            if (liste.SelectedItem is not LigneFichier l) { e.Handled = true; return; }
            liste.ContextMenu = Menu(l);
        };
        liste.ContextMenu = new ContextMenu();
        Grid.SetRow(liste, 0);
        racine.Children.Insert(0, liste);
    }

    private ContextMenu Menu(LigneFichier l)
    {
        var menu = new ContextMenu();
        MenuItem Item(string texte, Action action, string? icone = null, bool gras = false)
        {
            var m = new MenuItem { Header = texte, FontWeight = gras ? FontWeights.Bold : FontWeights.Normal };
            if (icone != null) m.Icon = new Image { Source = Ui.Icone(icone), Width = 16, Height = 16 };
            m.Click += (_, _) => action();
            return m;
        }
        menu.Items.Add(Item("Ouvrir la page ImageShack", () => MainWindow.Ouvrir(Format.PageImageShack(l.F)), "Ico.Globe", gras: true));
        menu.Items.Add(Item("Ouvrir le fichier original", () => MainWindow.Ouvrir(l.F.Url)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Copier le lien direct", () => Clipboard.SetText(Format.LienDirect(l.F))));
        menu.Items.Add(Item("Copier le lien de la page", () => Clipboard.SetText(Format.PageImageShack(l.F))));
        menu.Items.Add(Item("Copier l'adresse chez l'hébergeur", () => Clipboard.SetText(l.F.Url)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Retirer des statistiques...", async () =>
        {
            var r = MessageBox.Show(Window.GetWindow(this)!,
                $"Retirer « {l.F.Nom} » des statistiques ?\n\nLe fichier reste en ligne chez {Format.Hebergeur(l.F.Hebergeur)} : seules ses statistiques sont effacées.",
                "Retirer des statistiques", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            if (r != MessageBoxResult.Yes || fenetre.Source == null) return;
            try
            {
                if (await fenetre.Source.Supprimer(l.F.Url)) { lignes.Remove(l); total--; fenetre.AfficherDetails(null); }
            }
            catch (ErreurSource e) { MessageBox.Show(Window.GetWindow(this)!, e.Message, "ImageShack Admin", MessageBoxButton.OK, MessageBoxImage.Error); }
        }));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Propriétés", () => fenetre.AfficherDetails(l.F)));
        return menu;
    }

    private static DataTemplate Modele(string xaml) => (DataTemplate)XamlReader.Parse(
        "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>" + xaml + "</DataTemplate>");
}
