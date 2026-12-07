// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ImageShackAdmin.Donnees;

// Settings in %APPDATA%\ImageShack Admin\reglages.json. The admin password is
// encrypted with Windows (DPAPI), so only this Windows account can read it back.
public sealed class Reglages
{
    public string? CleChiffree { get; set; }
    public int Jours { get; set; } = 30;
    public string Affichage { get; set; } = "details";

    private static readonly string Dossier = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ImageShack Admin");
    private static readonly string Fichier = Path.Combine(Dossier, "reglages.json");

    public static Reglages Charger()
    {
        try { return JsonSerializer.Deserialize<Reglages>(File.ReadAllText(Fichier)) ?? new Reglages(); }
        catch { return new Reglages(); }
    }

    public void Sauver()
    {
        Directory.CreateDirectory(Dossier);
        File.WriteAllText(Fichier, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }

    [JsonIgnore]
    public string? Cle
    {
        get
        {
            if (string.IsNullOrEmpty(CleChiffree)) return null;
            try { return Encoding.UTF8.GetString(Dpapi.Dechiffrer(Convert.FromBase64String(CleChiffree))); }
            catch { return null; }
        }
    }

    public void MemoriserCle(string? cle)
        => CleChiffree = string.IsNullOrEmpty(cle) ? null : Convert.ToBase64String(Dpapi.Chiffrer(Encoding.UTF8.GetBytes(cle)));
}

internal static class Dpapi
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Blob { public int Taille; public IntPtr Donnees; }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptProtectData(ref Blob entree, string? description, IntPtr entropie, IntPtr r, IntPtr invite, int options, out Blob sortie);

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptUnprotectData(ref Blob entree, IntPtr description, IntPtr entropie, IntPtr r, IntPtr invite, int options, out Blob sortie);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr p);

    public static byte[] Chiffrer(byte[] d) => Appeler(d, true);
    public static byte[] Dechiffrer(byte[] d) => Appeler(d, false);

    private static byte[] Appeler(byte[] donnees, bool chiffrer)
    {
        var entree = new Blob { Taille = donnees.Length, Donnees = Marshal.AllocHGlobal(Math.Max(1, donnees.Length)) };
        try
        {
            Marshal.Copy(donnees, 0, entree.Donnees, donnees.Length);
            bool ok = chiffrer
                ? CryptProtectData(ref entree, "ImageShack Admin", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out var sortie)
                : CryptUnprotectData(ref entree, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out sortie);
            if (!ok) throw new InvalidOperationException("DPAPI " + Marshal.GetLastWin32Error());
            var resultat = new byte[sortie.Taille];
            Marshal.Copy(sortie.Donnees, resultat, 0, sortie.Taille);
            LocalFree(sortie.Donnees);
            return resultat;
        }
        finally { Marshal.FreeHGlobal(entree.Donnees); }
    }
}
