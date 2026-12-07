// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ImageShackAdmin.Donnees;

namespace ImageShackAdmin.Vues;

// Activity: every daily series of the period, then time of day and weekday
public sealed class VueActivite : UserControl, IVue
{
    private readonly MainWindow fenetre;
    public VueActivite(MainWindow fenetre) { this.fenetre = fenetre; Construire(); }
    private Statistiques S => fenetre.Stats!;

    public string SousTitre => $"Évolution jour par jour sur les {S.Jours} derniers jours";
    public string Resume => $"Meilleur jour : {MeilleurJour()}";
    public void Rafraichir() => Construire();

    private string MeilleurJour()
    {
        var j = S.ParJour.MaxBy(x => x.Envois);
        return j == null || j.Envois == 0 ? "aucun envoi" : $"{DateTime.ParseExact(j.Date, "yyyy-MM-dd", null).ToString("dddd d MMMM", Format.Fr)} ({Format.Nombre(j.Envois)} envois)";
    }

    private static string Jour(string d) => DateTime.ParseExact(d, "yyyy-MM-dd", null).ToString("dddd d MMMM", Format.Fr);
    private static string Court(string d) => DateTime.ParseExact(d, "yyyy-MM-dd", null).ToString("d/MM", Format.Fr);

    private void Construire()
    {
        var (defilement, corps) = Ui.Page();
        int pas = Math.Max(1, S.ParJour.Count / 10);

        corps.Children.Add(Ui.Entete($"Envois par jour · {Format.Nombre(S.Totaux.Periode)} au total"));
        var envois = new GraphiqueMoniteur { Height = 150, Margin = new Thickness(2, 0, 2, 0) };
        envois.Definir(S.ParJour.Select(j => new Point2(j.Date, j.Envois, $"{Jour(j.Date)}\n{Format.Nombre(j.Envois)} envois")).ToList());
        corps.Children.Add(envois);

        corps.Children.Add(Ui.Entete($"Volume envoyé par jour · {Format.Octets(S.Totaux.OctetsPeriode)} au total"));
        var volume = new GraphiqueBarres { Height = 140, PasEtiquettes = pas };
        volume.Definir(S.ParJour.Select(j => new Point2(Court(j.Date), j.Octets / 1048576.0, $"{Jour(j.Date)}\n{Format.Octets(j.Octets)}")).ToList());
        corps.Children.Add(volume);
        corps.Children.Add(new TextBlock { Text = "en Mo", Foreground = Ui.Pinceau("Texte.Gris"), FontSize = 10.5, Margin = new Thickness(2, 0, 0, 0) });

        corps.Children.Add(Ui.Entete($"Vues des pages par jour · {Format.Nombre(S.Totaux.VuesPeriode)} au total"));
        var vues = new GraphiqueMoniteur { Height = 150, Margin = new Thickness(2, 0, 2, 0) };
        vues.Definir(S.ParJour.Select(j => new Point2(j.Date, j.Vues, $"{Jour(j.Date)}\n{Format.Nombre(j.Vues)} vues")).ToList());
        corps.Children.Add(vues);

        int totalErreurs = S.ParJour.Sum(j => j.Erreurs + j.Echecs);
        corps.Children.Add(Ui.Entete($"Erreurs par jour · {Format.Nombre(totalErreurs)} sur la période"));
        var erreurs = new GraphiqueBarres { Height = 110, PasEtiquettes = pas, Alerte = true };
        erreurs.Definir(S.ParJour.Select(j => new Point2(Court(j.Date), j.Erreurs + j.Echecs,
            $"{Jour(j.Date)}\n{j.Erreurs} erreur(s) de Catbox\n{j.Echecs} envoi(s) raté(s) sur le site")).ToList());
        corps.Children.Add(erreurs);

        var duo = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        var heures = new StackPanel();
        heures.Children.Add(Ui.Entete("Heure de la journée"));
        var gh = new GraphiqueBarres { Height = 140, PasEtiquettes = 3 };
        gh.Definir(S.ParHeure.Select((n, h) => new Point2($"{h} h", n, $"De {h} h à {h + 1} h\n{Format.Nombre(n)} envois")).ToList());
        heures.Children.Add(gh);
        duo.Children.Add(heures);
        var semaine = new StackPanel();
        Grid.SetColumn(semaine, 2);
        semaine.Children.Add(Ui.Entete("Jour de la semaine"));
        var gs = new GraphiqueBarres { Height = 140 };
        string[] jours = { "lun.", "mar.", "mer.", "jeu.", "ven.", "sam.", "dim." };
        gs.Definir(S.ParSemaine.Select((n, i) => new Point2(jours[i], n, $"{Format.Nombre(n)} envois le {jours[i]}")).ToList());
        semaine.Children.Add(gs);
        duo.Children.Add(semaine);
        corps.Children.Add(duo);

        Content = defilement;
    }
}

// Breakdowns, drawn like the drives of the "Computer" window: icon, name,
// capacity bar and "n files (x %)" underneath
public sealed class VueRepartitions : UserControl, IVue
{
    private readonly MainWindow fenetre;
    public VueRepartitions(MainWindow fenetre) { this.fenetre = fenetre; Construire(); }
    private Statistiques S => fenetre.Stats!;

    public string SousTitre => $"D'où viennent les {Format.Nombre(S.Totaux.Periode)} fichiers des {S.Jours} derniers jours";
    public string Resume => $"{S.Repartitions.Pays.Count(p => p.Nom != "inconnu")} pays, {S.Repartitions.Format.Count} formats de fichier";
    public void Rafraichir() => Construire();

    private void Construire()
    {
        var (defilement, corps) = Ui.Page();
        var r = S.Repartitions;
        Section(corps, "Type de fichier", r.Type, Format.Type, n => n switch { "video" => "Ico.Video", "gif" => "Ico.Gif", _ => "Ico.Image" });
        Section(corps, "Hébergeur", r.Hebergeur, Format.Hebergeur, _ => "Ico.Disque");
        Section(corps, "Envoyé par", r.Source, Format.Source, n => n == "api" ? "Ico.Serveur" : n == "url" ? "Ico.Globe" : "Ico.Bibliotheque");
        Section(corps, "Page d'envoi", r.Page, Format.Page, _ => "Ico.Globe");
        Section(corps, "Format", r.Format, n => n, n => n is "MP4" or "WEBM" or "MOV" or "MKV" or "AVI" ? "Ico.Video" : n == "GIF" ? "Ico.Gif" : "Ico.Image", 12);
        Section(corps, "Pays des visiteurs", r.Pays, Format.Pays, _ => "Ico.Globe", 12);
        Section(corps, "Langue du site", r.Langue, Format.Langue, _ => "Ico.Globe");
        Section(corps, "Taille des fichiers", r.Taille, n => n, _ => "Ico.Disque", 0, garderVides: true);
        Content = defilement;
    }

    private void Section(StackPanel corps, string titre, List<Part> parts, Func<string, string> nom, Func<string, string> icone, int max = 0, bool garderVides = false)
    {
        int total = parts.Sum(p => p.N);
        corps.Children.Add(Ui.Entete($"{titre} ({(garderVides ? parts.Count(p => p.N > 0) : parts.Count)})"));
        var liste = Ui.ListeTuiles();
        var affichees = max > 0 && parts.Count > max
            ? parts.Take(max - 1).Append(new Part { Nom = "autres", N = parts.Skip(max - 1).Sum(p => p.N) })
            : parts;
        foreach (var p in affichees)
        {
            if (!garderVides && p.N == 0) continue;
            double part = total == 0 ? 0 : p.N / (double)total;
            var g = new Grid { Width = 252 };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42) });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.Children.Add(new Image { Source = Ui.Icone(p.Nom == "autres" ? "Ico.Bibliotheque" : icone(p.Nom)), Width = 32, Height = 32, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 0, 0) });
            var droite = new StackPanel();
            Grid.SetColumn(droite, 1);
            droite.Children.Add(Ui.Texte(p.Nom == "autres" ? "Autres" : nom(p.Nom)));
            droite.Children.Add(new ProgressBar { Style = (Style)FindResource("BarreDisque"), Value = part, Margin = new Thickness(0, 3, 0, 3) });
            droite.Children.Add(Ui.Gris($"{Format.Nombre(p.N)} fichier{(p.N > 1 ? "s" : "")} ({Ui.Pourcent(part)})", 11));
            g.Children.Add(droite);
            liste.Items.Add(new ListBoxItem { Content = g, Style = (Style)FindResource("ElementListe"), Padding = new Thickness(5, 4, 5, 4) });
        }
        corps.Children.Add(liste);
    }
}

// Health of the uploads and of the statistics database, presented like the Windows 7 Action Center
public sealed class VueServeur : UserControl, IVue
{
    private readonly MainWindow fenetre;
    public VueServeur(MainWindow fenetre) { this.fenetre = fenetre; Construire(); }
    private Statistiques S => fenetre.Stats!;

    public string SousTitre => "Envois vers Catbox et base de statistiques Supabase";
    public string Resume => $"Base démarrée il y a {Format.Duree(S.Sante.Demarre)}";
    public void Rafraichir() => Construire();

    private void Construire()
    {
        var (defilement, corps) = Ui.Page();
        var s = S.Sante;
        int erreurs = s.ErreursCatboxAujourdhui, echecs = s.EchecsAujourdhui;
        var (icone, titre, texte, fond, bord) = erreurs + echecs == 0
            ? ("Ico.Ok", "Les envois fonctionnent normalement", "Aucune erreur aujourd'hui. Les envois passent par Catbox depuis la connexion de la maison.", "#F2FAEE", "#9BCB86")
            : erreurs + echecs < 10
                ? ("Ico.Attention", "Quelques envois ont échoué aujourd'hui", $"{erreurs} erreur(s) renvoyée(s) par Catbox et {echecs} envoi(s) raté(s) sur le site. Les petites images basculent sur NoelShack.", "#FFFBE8", "#E6C860")
                : ("Ico.Erreur", "Beaucoup d'envois échouent aujourd'hui", $"{erreurs} erreurs de Catbox et {echecs} envois ratés. Vérifiez que Catbox répond et que la VM est en ligne.", "#FDF0EE", "#E0968C");

        corps.Children.Add(Ui.Entete("État"));
        var bandeau = new Border
        {
            Background = (Brush)new BrushConverter().ConvertFromString(fond)!,
            BorderBrush = (Brush)new BrushConverter().ConvertFromString(bord)!,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(3),
            Padding = new Thickness(12, 10, 12, 10),
            Margin = new Thickness(2, 0, 2, 0),
        };
        var ligne = new DockPanel();
        var img = new Image { Source = Ui.Icone(icone), Width = 32, Height = 32, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 12, 0) };
        DockPanel.SetDock(img, Dock.Left);
        ligne.Children.Add(img);
        var pile = new StackPanel();
        pile.Children.Add(Ui.Texte(titre, 14.5, Ui.Pinceau("Texte.Groupe")));
        pile.Children.Add(new TextBlock { Text = texte, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
        ligne.Children.Add(pile);
        bandeau.Child = ligne;
        corps.Children.Add(bandeau);

        corps.Children.Add(Ui.Entete("Détails"));
        var grille = new Grid { Margin = new Thickness(6, 0, 0, 0) };
        grille.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
        grille.ColumnDefinitions.Add(new ColumnDefinition());
        (string, string)[] lignes =
        {
            ("Source des statistiques", fenetre.Source?.Nom ?? ""),
            ("Base démarrée il y a", Format.Duree(s.Demarre)),
            ("Fichiers enregistrés", Format.Nombre(s.Enregistrements)),
            ("Taille de la table des envois", Format.Octets(s.TailleFichier)),
            ("Taille de la base de données", Format.Octets(s.Memoire)),
            ("Version de PostgreSQL", s.Node),
            ("Fuseau horaire des statistiques", S.Fuseau),
            ("Erreurs de Catbox aujourd'hui", Format.Nombre(erreurs)),
            ("Envois ratés aujourd'hui (site)", Format.Nombre(echecs)),
            ("Dernière mise à jour", Format.Date(S.Genere).ToString("dddd d MMMM yyyy à HH:mm:ss", Format.Fr)),
        };
        for (int i = 0; i < lignes.Length; i++)
        {
            grille.RowDefinitions.Add(new RowDefinition { Height = new GridLength(21) });
            var a = Ui.Gris(lignes[i].Item1 + " :");
            var b = Ui.Texte(lignes[i].Item2);
            Grid.SetRow(a, i);
            Grid.SetRow(b, i);
            Grid.SetColumn(b, 1);
            grille.Children.Add(a);
            grille.Children.Add(b);
        }
        corps.Children.Add(grille);

        corps.Children.Add(Ui.Entete("Erreurs des 14 derniers jours"));
        var g = new GraphiqueBarres { Height = 120, Alerte = true, PasEtiquettes = 2 };
        g.Definir(S.ParJour.TakeLast(14).Select(j => new Point2(DateTime.ParseExact(j.Date, "yyyy-MM-dd", null).ToString("d/MM", Format.Fr), j.Erreurs + j.Echecs,
            $"{DateTime.ParseExact(j.Date, "yyyy-MM-dd", null).ToString("dddd d MMMM", Format.Fr)}\n{j.Erreurs} erreur(s) de Catbox, {j.Echecs} envoi(s) raté(s)")).ToList());
        corps.Children.Add(g);

        Content = defilement;
    }
}
