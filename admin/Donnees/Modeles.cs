// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

// Same shapes as the JSON of the Supabase functions statistiques and fichiers
namespace ImageShackAdmin.Donnees;

public sealed class Statistiques
{
    public long Genere { get; set; }
    public string Fuseau { get; set; } = "Europe/Paris";
    public int Jours { get; set; }
    public Totaux Totaux { get; set; } = new();
    public List<Jour> ParJour { get; set; } = new();
    public int[] ParHeure { get; set; } = new int[24];
    public int[] ParSemaine { get; set; } = new int[7];
    public Repartitions Repartitions { get; set; } = new();
    public List<Fichier> Recents { get; set; } = new();
    public List<Fichier> PlusVus { get; set; } = new();
    public List<Fichier> PlusGros { get; set; } = new();
    public Sante Sante { get; set; } = new();
}

public sealed class Totaux
{
    public int Fichiers { get; set; }
    public int Images { get; set; }
    public int Gifs { get; set; }
    public int Videos { get; set; }
    public long Octets { get; set; }
    public long Vues { get; set; }
    public int Aujourdhui { get; set; }
    public int Hier { get; set; }
    public int Semaine { get; set; }
    public int Periode { get; set; }
    public long OctetsPeriode { get; set; }
    public long VuesPeriode { get; set; }
    public int Catbox { get; set; }
    public int Noelshack { get; set; }
    public long? Premier { get; set; }
}

public sealed class Jour
{
    [System.Text.Json.Serialization.JsonPropertyName("jour")]
    public string Date { get; set; } = "";
    public int Envois { get; set; }
    public long Octets { get; set; }
    public long Vues { get; set; }
    public int Erreurs { get; set; }
    public int Echecs { get; set; }
}

public sealed class Part
{
    public string Nom { get; set; } = "";
    public int N { get; set; }
}

public sealed class Repartitions
{
    public List<Part> Type { get; set; } = new();
    public List<Part> Hebergeur { get; set; } = new();
    public List<Part> Source { get; set; } = new();
    public List<Part> Page { get; set; } = new();
    public List<Part> Format { get; set; } = new();
    public List<Part> Pays { get; set; } = new();
    public List<Part> Langue { get; set; } = new();
    public List<Part> Taille { get; set; } = new();
}

public sealed class Fichier
{
    public string Id { get; set; } = "";
    public long T { get; set; }
    public string Url { get; set; } = "";
    public string Hebergeur { get; set; } = "";
    public string Type { get; set; } = "image";
    public string Nom { get; set; } = "";
    public long? Taille { get; set; }
    public string? Mime { get; set; }
    public string? Source { get; set; }
    public string? Page { get; set; }
    public string? Langue { get; set; }
    public string? Pays { get; set; }
    public string? Mini { get; set; }
    public long Vues { get; set; }
    public long? DerniereVue { get; set; }
}

public sealed class PageFichiers
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int Pages { get; set; }
    public int Par { get; set; }
    public List<Fichier> Items { get; set; } = new();
}

public sealed class Sante
{
    public long Demarre { get; set; }
    public int ErreursCatboxAujourdhui { get; set; }
    public int EchecsAujourdhui { get; set; }
    public int Enregistrements { get; set; }
    public long TailleFichier { get; set; }
    public long Memoire { get; set; }
    public string Node { get; set; } = "";
}
