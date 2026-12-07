// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;

namespace ImageShackAdmin.Donnees;

// Numbers, sizes, dates and labels written the French Windows 7 way
public static class Format
{
    public static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

    public static string Jour(long ms) => DateTimeOffset.FromUnixTimeMilliseconds(ms).ToLocalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateTime Date(long ms) => DateTimeOffset.FromUnixTimeMilliseconds(ms).ToLocalTime().DateTime;

    public static string Nombre(long n) => n.ToString("N0", Fr);

    // Explorer style: "2,41 Mo", "812 Ko", "1,2 Go"
    public static string Octets(long? octets)
    {
        if (octets is not long o) return "";
        if (o < 1024) return $"{o} octets";
        string[] unites = { "Ko", "Mo", "Go", "To" };
        double v = o;
        int i = -1;
        do { v /= 1024; i++; } while (v >= 1000 && i < unites.Length - 1);
        string chiffres = v >= 100 ? v.ToString("0", Fr) : v >= 10 ? v.ToString("0.#", Fr) : v.ToString("0.##", Fr);
        return $"{chiffres} {unites[i]}";
    }

    public static string DateHeure(long ms) => Date(ms).ToString("dd/MM/yyyy HH:mm", Fr);

    public static string Il(long ms)
    {
        var d = DateTimeOffset.Now - DateTimeOffset.FromUnixTimeMilliseconds(ms);
        if (d.TotalMinutes < 1) return "à l'instant";
        if (d.TotalMinutes < 60) return $"il y a {(int)d.TotalMinutes} min";
        if (d.TotalHours < 24) return $"il y a {(int)d.TotalHours} h";
        if (d.TotalDays < 30) return $"il y a {(int)d.TotalDays} j";
        return "le " + Date(ms).ToString("d MMMM yyyy", Fr);
    }

    public static string Duree(long depuisMs)
    {
        var d = DateTimeOffset.Now - DateTimeOffset.FromUnixTimeMilliseconds(depuisMs);
        if (d.TotalHours < 1) return $"{(int)d.TotalMinutes} min";
        if (d.TotalDays < 1) return $"{(int)d.TotalHours} h {d.Minutes:00} min";
        return $"{(int)d.TotalDays} j {d.Hours} h";
    }

    public static string Extension(string url) => url.Split('?')[0].Split('.').Last().ToUpperInvariant();

    public static string TypeFichier(Fichier f) => f.Type switch
    {
        "video" => "Vidéo " + Extension(f.Url),
        "gif" => "Image GIF",
        _ => "Image " + Extension(f.Url),
    };

    public static string Type(string t) => t switch
    {
        "image" => "Images",
        "gif" => "GIF",
        "video" => "Vidéos",
        _ => "Inconnu",
    };

    public static string Hebergeur(string? h) => h switch
    {
        "catbox" => "Catbox",
        "noelshack" => "NoelShack",
        _ => "Inconnu",
    };

    public static string Source(string? s) => s switch
    {
        "fichier" => "Parcourir...",
        "glisser" => "Glisser-déposer",
        "coller" => "Ctrl+V (capture)",
        "url" => "Depuis une URL",
        "api" => "API",
        _ => "Inconnue",
    };

    public static string Page(string? p) => p switch
    {
        "/" => "Accueil",
        "/upload-photo" => "Héberger une photo",
        "/upload-gif" => "Héberger un GIF",
        "/upload-video" => "Héberger une vidéo",
        "/upload-screenshot" => "Héberger une capture",
        "/bulk-upload" => "Envoi multiple",
        "api" => "API",
        _ => "Inconnue",
    };

    public static string Langue(string? l) => l switch
    {
        "fr" => "Français",
        "en" => "Anglais",
        _ => "Inconnue",
    };

    public static string Pays(string? code)
    {
        if (string.IsNullOrEmpty(code) || code == "inconnu") return "Inconnu";
        try { return new RegionInfo(code).DisplayName; } catch { return code; }
    }

    // Public ImageShack links of a file, same rules as commun.js
    public static string PageImageShack(Fichier f)
    {
        const string site = "https://imageshack.vercel.app";
        if (f.Hebergeur == "catbox") return $"{site}/v/c/{f.Url.Split('/').Last()}";
        int i = f.Url.IndexOf("/fichiers/", StringComparison.Ordinal);
        return i < 0 ? f.Url : $"{site}/v/{f.Url[(i + 10)..]}";
    }

    public static string LienDirect(Fichier f)
    {
        const string site = "https://imageshack.vercel.app";
        if (f.Hebergeur == "catbox") return $"{site}/c/{f.Url.Split('/').Last()}";
        int i = f.Url.IndexOf("/fichiers/", StringComparison.Ordinal);
        return i < 0 ? f.Url : $"{site}/i/{f.Url[(i + 10)..]}";
    }

    // Thumbnail address: NoelShack has small ones, Catbox only the full image
    public static string? Miniature(Fichier f)
    {
        if (f.Type == "video") return null;
        if (!string.IsNullOrEmpty(f.Mini)) return f.Mini;
        if (f.Hebergeur == "noelshack") return f.Url.Replace("/fichiers/", "/minis/");
        return f.Url;
    }
}
