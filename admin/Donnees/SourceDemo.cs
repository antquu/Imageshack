// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

namespace ImageShackAdmin.Donnees;

// Made-up uploads, to try the app without Supabase. The statistics are computed the
// same way as the statistiques function of the database does.
public sealed class SourceDemo : ISource
{
    private readonly List<Fichier> fichiers = new();
    private readonly Dictionary<string, long> vuesParJour = new();
    private readonly long demarre = DateTimeOffset.UtcNow.AddDays(-3).AddHours(-5).ToUnixTimeMilliseconds();

    public string Nom => "démonstration";

    public SourceDemo()
    {
        var r = new Random(7);
        string[] noms = { "vacances", "capture", "chat", "meme", "setup", "paysage", "IMG_2041", "clip", "screenshot", "fond-ecran", "soiree", "minecraft", "gta6", "tram" };
        (string ext, string mime, int poids)[] formats =
        {
            ("png", "image/png", 30), ("jpg", "image/jpeg", 34), ("gif", "image/gif", 10), ("webp", "image/webp", 6),
            ("mp4", "video/mp4", 14), ("webm", "video/webm", 3), ("mov", "video/quicktime", 3),
        };
        string[] pays = { "FR", "FR", "FR", "FR", "FR", "BE", "CH", "CA", "US", "US", "DE", "GB", "MA" };
        string[] sources = { "fichier", "fichier", "glisser", "glisser", "coller", "url", "api" };
        string[] pages = { "/", "/", "/", "/upload-photo", "/upload-gif", "/upload-video", "/upload-screenshot", "/bulk-upload" };
        int[] heures = { 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 20, 21, 21, 21, 22, 22, 23, 0, 1 };
        const string lettres = "abcdefghijklmnopqrstuvwxyz0123456789";
        var maintenant = DateTimeOffset.Now;

        for (int jour = 120; jour >= 0; jour--)
        {
            int combien = (int)(6 + r.Next(16) + (120 - jour) * 0.22 + (jour % 7 is 0 or 6 ? 8 : 0));
            for (int i = 0; i < combien; i++)
            {
                var date = new DateTimeOffset(maintenant.Date).AddDays(-jour).AddHours(heures[r.Next(heures.Length)]).AddMinutes(r.Next(60)).AddSeconds(r.Next(60));
                if (date > maintenant) continue;
                int x = r.Next(100);
                var f = formats[0];
                foreach (var e in formats) { if ((x -= e.poids) < 0) { f = e; break; } }
                bool video = f.mime.StartsWith("video");
                bool noelshack = !video && r.NextDouble() < 0.12;
                string nom = $"{noms[r.Next(noms.Length)]}{(r.Next(3) == 0 ? "-" + r.Next(99) : "")}.{f.ext}";
                string url = noelshack
                    ? $"https://image.noelshack.com/fichiers/2026/{40 + r.Next(9)}/{1 + r.Next(7)}/{1790000000 + r.Next(9000000)}-{nom}"
                    : $"https://files.catbox.moe/{new string(Enumerable.Range(0, 6).Select(_ => lettres[r.Next(lettres.Length)]).ToArray())}.{f.ext}";
                string source = sources[r.Next(sources.Length)];
                long t = date.ToUnixTimeMilliseconds();
                long vues = r.Next(4) == 0 ? r.Next(600) : r.Next(15);
                for (long v = 0; v < vues; v++)
                {
                    long tv = t + (long)(r.NextDouble() * (maintenant.ToUnixTimeMilliseconds() - t));
                    string j = Format.Jour(tv);
                    vuesParJour[j] = vuesParJour.GetValueOrDefault(j) + 1;
                }
                fichiers.Add(new Fichier
                {
                    Id = r.Next().ToString("x"),
                    T = t,
                    Url = url,
                    Hebergeur = noelshack ? "noelshack" : "catbox",
                    Type = f.ext == "gif" ? "gif" : video ? "video" : "image",
                    Nom = nom,
                    Taille = video ? 2_000_000 + r.Next(120_000_000) : f.ext == "gif" ? 200_000 + r.Next(9_000_000) : 40_000 + r.Next(5_000_000),
                    Mime = f.mime,
                    Source = source,
                    Page = source == "api" ? "api" : pages[r.Next(pages.Length)],
                    Langue = r.NextDouble() < 0.78 ? "fr" : "en",
                    Pays = pays[r.Next(pays.Length)],
                    Vues = vues,
                    DerniereVue = vues > 0 ? maintenant.AddMinutes(-r.Next(60 * 24 * 5)).ToUnixTimeMilliseconds() : null,
                });
            }
        }
    }

    private static List<Part> Repartition(IEnumerable<Fichier> l, Func<Fichier, string?> cle)
        => l.GroupBy(f => cle(f) ?? "inconnu").Select(g => new Part { Nom = g.Key, N = g.Count() }).OrderByDescending(p => p.N).ToList();

    public Task<Statistiques> Statistiques(int jours)
    {
        var maintenant = DateTimeOffset.Now;
        long ms = maintenant.ToUnixTimeMilliseconds();
        var listeJours = Enumerable.Range(0, jours).Select(i => Format.Jour(ms - (long)(jours - 1 - i) * 86_400_000)).ToList();
        string debut = listeJours[0], aujourdhui = Format.Jour(ms), hier = Format.Jour(ms - 86_400_000);
        var periode = fichiers.Where(f => string.CompareOrdinal(Format.Jour(f.T), debut) >= 0).ToList();
        var parJour = listeJours.ToDictionary(j => j, j => new Jour { Date = j });
        var s = new Statistiques { Genere = ms, Jours = jours };
        foreach (var f in periode)
        {
            var j = parJour[Format.Jour(f.T)];
            j.Envois++;
            j.Octets += f.Taille ?? 0;
            var d = DateTimeOffset.FromUnixTimeMilliseconds(f.T).ToLocalTime();
            s.ParHeure[d.Hour]++;
            s.ParSemaine[((int)d.DayOfWeek + 6) % 7]++;
        }
        var r = new Random(listeJours.Count);
        foreach (var j in parJour.Values)
        {
            j.Vues = vuesParJour.GetValueOrDefault(j.Date);
            j.Erreurs = r.Next(10) == 0 ? r.Next(1, 6) : 0;
            j.Echecs = r.Next(14) == 0 ? 1 : 0;
        }
        s.ParJour = listeJours.Select(j => parJour[j]).ToList();
        s.Totaux = new Totaux
        {
            Fichiers = fichiers.Count,
            Images = fichiers.Count(f => f.Type == "image"),
            Gifs = fichiers.Count(f => f.Type == "gif"),
            Videos = fichiers.Count(f => f.Type == "video"),
            Octets = fichiers.Sum(f => f.Taille ?? 0),
            Vues = fichiers.Sum(f => f.Vues),
            Aujourdhui = fichiers.Count(f => Format.Jour(f.T) == aujourdhui),
            Hier = fichiers.Count(f => Format.Jour(f.T) == hier),
            Semaine = fichiers.Count(f => string.CompareOrdinal(Format.Jour(f.T), Format.Jour(ms - 6 * 86_400_000L)) >= 0),
            Periode = periode.Count,
            OctetsPeriode = periode.Sum(f => f.Taille ?? 0),
            VuesPeriode = s.ParJour.Sum(j => j.Vues),
            Catbox = fichiers.Count(f => f.Hebergeur == "catbox"),
            Noelshack = fichiers.Count(f => f.Hebergeur == "noelshack"),
            Premier = fichiers.Min(f => f.T),
        };
        (string nom, long max)[] tranches =
        {
            ("< 100 Ko", 100L << 10), ("100 Ko - 1 Mo", 1L << 20), ("1 - 5 Mo", 5L << 20),
            ("5 - 20 Mo", 20L << 20), ("20 - 100 Mo", 100L << 20), ("> 100 Mo", long.MaxValue),
        };
        s.Repartitions = new Repartitions
        {
            Type = Repartition(periode, f => f.Type),
            Hebergeur = Repartition(periode, f => f.Hebergeur),
            Source = Repartition(periode, f => f.Source),
            Page = Repartition(periode, f => f.Page),
            Format = Repartition(periode, f => f.Url.Split('.').Last().ToUpperInvariant()),
            Pays = Repartition(periode, f => f.Pays),
            Langue = Repartition(periode, f => f.Langue),
            Taille = tranches.Select(t => new Part { Nom = t.nom, N = 0 }).ToList(),
        };
        foreach (var f in periode)
            if (f.Taille is long taille) s.Repartitions.Taille[Array.FindIndex(tranches, t => taille < t.max)].N++;
        var recents = fichiers.OrderByDescending(f => f.T).ToList();
        s.Recents = recents.Take(40).ToList();
        s.PlusVus = fichiers.Where(f => f.Vues > 0).OrderByDescending(f => f.Vues).Take(10).ToList();
        s.PlusGros = fichiers.OrderByDescending(f => f.Taille).Take(10).ToList();
        s.Sante = new Sante
        {
            Demarre = demarre,
            ErreursCatboxAujourdhui = s.ParJour[^1].Erreurs,
            EchecsAujourdhui = s.ParJour[^1].Echecs,
            Enregistrements = fichiers.Count,
            TailleFichier = fichiers.Count * 410L + 49_152,
            Memoire = 11_800_000,
            Node = "17.6",
        };
        return Task.Delay(250).ContinueWith(_ => s);
    }

    public Task<PageFichiers> Fichiers(int page, int par, string q, string type, string hebergeur, string tri)
    {
        IEnumerable<Fichier> l = fichiers.Where(f => (type == "" || f.Type == type) && (hebergeur == "" || f.Hebergeur == hebergeur)
            && (q == "" || f.Nom.Contains(q, StringComparison.OrdinalIgnoreCase) || f.Url.Contains(q, StringComparison.OrdinalIgnoreCase)));
        l = tri switch
        {
            "ancien" => l.OrderBy(f => f.T),
            "vues" => l.OrderByDescending(f => f.Vues),
            "taille" => l.OrderByDescending(f => f.Taille),
            "nom" => l.OrderBy(f => f.Nom, StringComparer.CurrentCultureIgnoreCase),
            _ => l.OrderByDescending(f => f.T),
        };
        var liste = l.ToList();
        int pages = Math.Max(1, (int)Math.Ceiling(liste.Count / (double)par));
        page = Math.Clamp(page, 1, pages);
        return Task.FromResult(new PageFichiers { Total = liste.Count, Page = page, Pages = pages, Par = par, Items = liste.Skip((page - 1) * par).Take(par).ToList() });
    }

    public Task<bool> Supprimer(string url) => Task.FromResult(fichiers.RemoveAll(f => f.Url == url) > 0);
}
