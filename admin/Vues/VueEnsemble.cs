// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ImageShackAdmin.Donnees;

namespace ImageShackAdmin.Vues;

// Overview: key figures, uploads per day, time of day, latest uploads, most viewed
public sealed class VueEnsemble : UserControl, IVue
{
    private readonly MainWindow fenetre;
    private string mesure = "envois";

    public VueEnsemble(MainWindow fenetre)
    {
        this.fenetre = fenetre;
        Construire();
    }

    private Statistiques S => fenetre.Stats!;

    public string SousTitre => $"Activité des {S.Jours} derniers jours · {Format.Nombre(S.Totaux.Fichiers)} fichiers hébergés depuis le {(S.Totaux.Premier is long p ? Format.Date(p).ToString("d MMMM yyyy", Format.Fr) : "début")}";

    public string Resume => $"{Format.Nombre(S.Totaux.Periode)} envois sur la période, {Format.Octets(S.Totaux.OctetsPeriode)}, {Format.Nombre(S.Totaux.VuesPeriode)} vues";

    public void Rafraichir() => Construire();

    private void Construire()
    {
        var (defilement, corps) = Ui.Page();
        var t = S.Totaux;

        // ----- Key figures -----
        corps.Children.Add(Ui.Entete("Aperçu"));
        var tuiles = Ui.ListeTuiles();
        double repli = t.Periode == 0 ? 0 : S.Repartitions.Hebergeur.FirstOrDefault(p => p.Nom == "noelshack")?.N / (double)t.Periode ?? 0;
        int erreurs = S.Sante.ErreursCatboxAujourdhui + S.Sante.EchecsAujourdhui;
        tuiles.Items.Add(Ui.Tuile("Ico.Bibliotheque", Format.Nombre(t.Fichiers), "Fichiers hébergés", $"{Format.Nombre(t.Images)} images, {Format.Nombre(t.Gifs)} GIF, {Format.Nombre(t.Videos)} vidéos"));
        tuiles.Items.Add(Ui.Tuile("Ico.Horloge", Format.Nombre(t.Aujourdhui), "Envoyés aujourd'hui", Ui.Variation(t.Aujourdhui, t.Hier)));
        tuiles.Items.Add(Ui.Tuile("Ico.Graphique", Format.Nombre(t.Semaine), "Sur 7 jours", $"{(t.Semaine / 7.0).ToString("0.#", Format.Fr)} par jour en moyenne"));
        tuiles.Items.Add(Ui.Tuile("Ico.Disque", Format.Octets(t.Octets), "Espace utilisé", $"{Format.Octets(t.OctetsPeriode)} sur la période"));
        tuiles.Items.Add(Ui.Tuile("Ico.Oeil", Format.Nombre(t.VuesPeriode), "Vues sur la période", $"{Format.Nombre(t.Vues)} depuis le début"));
        tuiles.Items.Add(Ui.Tuile("Ico.Image", Format.Nombre(t.Periode), "Envois sur la période", $"{(t.Periode / (double)Math.Max(1, S.Jours)).ToString("0.#", Format.Fr)} par jour"));
        tuiles.Items.Add(Ui.Tuile("Ico.Globe", Ui.Pourcent(repli), "Repli sur NoelShack", "Envois quand Catbox ne répondait pas"));
        tuiles.Items.Add(Ui.Tuile(erreurs == 0 ? "Ico.Ok" : "Ico.Attention", Format.Nombre(erreurs), "Erreurs aujourd'hui",
            $"{S.Sante.ErreursCatboxAujourdhui} côté Catbox, {S.Sante.EchecsAujourdhui} envois ratés"));
        tuiles.SelectionChanged += (_, _) =>
        {
            int i = tuiles.SelectedIndex;
            tuiles.SelectedIndex = -1;
            string? cible = i switch { 0 => "tous", 1 or 2 or 5 => "recents", 3 => "gros", 4 => "vus", 6 or 7 => "serveur", _ => null };
            if (cible != null) fenetre.Naviguer(cible);
        };
        corps.Children.Add(tuiles);

        // ----- Per day -----
        var choix = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 0, 0, 6) };
        var graphe = new GraphiqueMoniteur { Height = 170, Margin = new Thickness(2, 0, 2, 0) };
        void Mesure(string m)
        {
            mesure = m;
            graphe.EtiquetteMax = m == "octets" ? v => Format.Octets((long)v) : null;
            graphe.Definir(S.ParJour.Select(j =>
            {
                var date = DateTime.ParseExact(j.Date, "yyyy-MM-dd", null);
                string jour = date.ToString("dddd d MMMM", Format.Fr);
                return m switch
                {
                    "octets" => new Point2(j.Date, j.Octets, $"{jour}\n{Format.Octets(j.Octets)} envoyés"),
                    "vues" => new Point2(j.Date, j.Vues, $"{jour}\n{Format.Nombre(j.Vues)} vues"),
                    _ => new Point2(j.Date, j.Envois, $"{jour}\n{Format.Nombre(j.Envois)} envois"),
                };
            }).ToList());
            foreach (Button b in choix.Children.OfType<Button>()) b.FontWeight = (string)b.Tag == m ? FontWeights.Bold : FontWeights.Normal;
        }
        foreach (var (cle, texte) in new[] { ("envois", "Envois"), ("octets", "Volume"), ("vues", "Vues") })
        {
            var b = new Button { Style = (Style)FindResource("Lien"), Content = texte, Tag = cle, Margin = new Thickness(0, 0, 14, 0) };
            b.Click += (_, _) => Mesure(cle);
            choix.Children.Add(b);
        }
        corps.Children.Add(Ui.Entete("Par jour"));
        corps.Children.Add(choix);
        corps.Children.Add(graphe);
        var bornes = new DockPanel { Margin = new Thickness(2, 3, 2, 0) };
        var fin = Ui.Gris("Aujourd'hui", 11);
        DockPanel.SetDock(fin, Dock.Right);
        bornes.Children.Add(fin);
        bornes.Children.Add(Ui.Gris(DateTime.ParseExact(S.ParJour[0].Date, "yyyy-MM-dd", null).ToString("d MMMM", Format.Fr), 11));
        corps.Children.Add(bornes);
        Mesure(mesure);

        // ----- Time of day and day of week -----
        var duo = new Grid { Margin = new Thickness(0, 4, 0, 0) };
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        duo.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        var heures = new StackPanel();
        heures.Children.Add(Ui.Entete("Heure de la journée"));
        var gh = new GraphiqueBarres { Height = 130, PasEtiquettes = 3 };
        gh.Definir(S.ParHeure.Select((n, h) => new Point2($"{h} h", n, $"De {h} h à {h + 1} h\n{Format.Nombre(n)} envois")).ToList());
        heures.Children.Add(gh);
        duo.Children.Add(heures);
        var semaine = new StackPanel();
        Grid.SetColumn(semaine, 2);
        semaine.Children.Add(Ui.Entete("Jour de la semaine"));
        var gs = new GraphiqueBarres { Height = 130 };
        string[] jours = { "lun.", "mar.", "mer.", "jeu.", "ven.", "sam.", "dim." };
        string[] joursLongs = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
        gs.Definir(S.ParSemaine.Select((n, i) => new Point2(jours[i], n, $"{joursLongs[i]}\n{Format.Nombre(n)} envois")).ToList());
        semaine.Children.Add(gs);
        duo.Children.Add(semaine);
        corps.Children.Add(duo);

        // ----- Latest uploads -----
        corps.Children.Add(Ui.Entete("Derniers envois"));
        var recents = Ui.ListeTuiles();
        bool demo = fenetre.Source is SourceDemo;
        foreach (var f in S.Recents.Take(14))
        {
            var cadre = new Border { Style = (Style)FindResource("CadreMiniature"), Width = 82, Height = 82, HorizontalAlignment = HorizontalAlignment.Center };
            cadre.Child = Miniatures.Creer(f, 78, demo);
            var pile = new StackPanel { Width = 92 };
            pile.Children.Add(cadre);
            pile.Children.Add(new TextBlock { Text = f.Nom, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 5, 0, 0) });
            pile.Children.Add(new TextBlock { Text = Format.Il(f.T), TextAlignment = TextAlignment.Center, Foreground = Ui.Pinceau("Texte.Gris"), FontSize = 11 });
            var item = new ListBoxItem { Content = pile, Tag = f, Style = (Style)FindResource("ElementListe"), Padding = new Thickness(4, 5, 4, 3), ToolTip = $"{f.Nom}\n{Format.TypeFichier(f)} · {Format.Octets(f.Taille)}\nDouble-clic : ouvrir la page" };
            item.MouseDoubleClick += (_, _) => MainWindow.Ouvrir(Format.PageImageShack(f));
            recents.Items.Add(item);
        }
        recents.SelectionChanged += (_, _) => fenetre.AfficherDetails((recents.SelectedItem as ListBoxItem)?.Tag as Fichier);
        corps.Children.Add(recents);
        var tout = new Button { Style = (Style)FindResource("Lien"), Content = "Voir tous les derniers envois", Margin = new Thickness(4, 4, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
        tout.Click += (_, _) => fenetre.Naviguer("recents");
        corps.Children.Add(tout);

        // ----- Most viewed -----
        if (S.PlusVus.Count > 0)
        {
            corps.Children.Add(Ui.Entete("Les plus vus"));
            var liste = Ui.ListeTuiles();
            long max = S.PlusVus.Max(f => f.Vues);
            foreach (var f in S.PlusVus.Take(6))
            {
                var g = new Grid { Width = 300 };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                var cadre = new Border { Style = (Style)FindResource("CadreMiniature"), Width = 36, Height = 36, HorizontalAlignment = HorizontalAlignment.Left };
                cadre.Child = Miniatures.Creer(f, 32, demo);
                g.Children.Add(cadre);
                var droite = new StackPanel();
                Grid.SetColumn(droite, 1);
                droite.Children.Add(Ui.Texte(f.Nom));
                droite.Children.Add(new ProgressBar { Style = (Style)FindResource("BarreDisque"), Value = f.Vues / (double)max, Margin = new Thickness(0, 2, 0, 2) });
                droite.Children.Add(Ui.Gris($"{Format.Nombre(f.Vues)} vues · envoyé {Format.Il(f.T)}", 11));
                g.Children.Add(droite);
                var item = new ListBoxItem { Content = g, Tag = f, Style = (Style)FindResource("ElementListe"), Padding = new Thickness(4) };
                item.MouseDoubleClick += (_, _) => MainWindow.Ouvrir(Format.PageImageShack(f));
                liste.Items.Add(item);
            }
            liste.SelectionChanged += (_, _) => fenetre.AfficherDetails((liste.SelectedItem as ListBoxItem)?.Tag as Fichier);
            corps.Children.Add(liste);
        }

        Content = defilement;
    }
}
