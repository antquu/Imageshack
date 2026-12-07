// ImageShack by antquu (github.com/antquu)
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace ImageShackAdmin.Donnees;

public interface ISource
{
    string Nom { get; }
    Task<Statistiques> Statistiques(int jours);
    Task<PageFichiers> Fichiers(int page, int par, string q, string type, string hebergeur, string tri);
    Task<bool> Supprimer(string url);
}

public sealed class ErreurSource : Exception
{
    public int Code { get; }
    public ErreurSource(string message, int code = 0) : base(message) => Code = code;
}

// The statistics kept in the ImageShack Supabase project. The site writes them with
// enregistrer_envoi, compter_vue and compter_incident (commun.js, api/upload.js);
// the app reads them with statistiques, fichiers and supprimer_envoi, which check the
// admin password inside the database. The publishable key alone reads nothing.
public sealed class SourceSupabase : ISource
{
    public const string Projet = "https://hwseqppvbkbiiwdakskh.supabase.co";
    private const string ClePublique = "sb_publishable_gaHcUArp0TEVVQxpPL9lWw_ijWgqoSk";

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient http;
    private readonly string cle;

    public SourceSupabase(string cle)
    {
        this.cle = cle;
        http = new HttpClient { BaseAddress = new Uri(Projet + "/rest/v1/rpc/"), Timeout = TimeSpan.FromSeconds(20) };
        http.DefaultRequestHeaders.Add("apikey", ClePublique);
        http.DefaultRequestHeaders.UserAgent.ParseAdd("ImageShackAdmin/1.0");
    }

    public string Nom => "Supabase (" + new Uri(Projet).Host + ")";

    // Calls a database function. The functions answer { "ok": false, "error": "..." }
    // when the password is wrong or after too many attempts.
    private async Task<T> Appeler<T>(string fonction, object parametres)
    {
        HttpResponseMessage r;
        try { r = await http.PostAsJsonAsync(fonction, parametres); }
        catch (TaskCanceledException) { throw new ErreurSource("Supabase ne répond pas (délai dépassé). Vérifiez la connexion Internet."); }
        catch (HttpRequestException e) { throw new ErreurSource("Impossible de joindre Supabase : " + e.Message); }

        if (!r.IsSuccessStatusCode)
        {
            string message = (int)r.StatusCode switch
            {
                401 or 403 => "Supabase a refusé la clé publique de l'application.",
                404 => $"La fonction {fonction} n'existe pas dans la base Supabase.",
                429 => "Trop de requêtes. Réessayez dans une minute.",
                >= 500 => $"Supabase a répondu {(int)r.StatusCode}. Le projet est peut-être en pause.",
                _ => $"Supabase a répondu {(int)r.StatusCode} ({r.ReasonPhrase}).",
            };
            throw new ErreurSource(message, (int)r.StatusCode);
        }

        JsonElement json;
        try { json = await r.Content.ReadFromJsonAsync<JsonElement>(Json); }
        catch (JsonException) { throw new ErreurSource("Réponse illisible de Supabase."); }
        if (json.ValueKind != JsonValueKind.Object) throw new ErreurSource("Réponse vide de Supabase.");
        if (json.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.False)
        {
            string erreur = json.TryGetProperty("error", out var e) ? e.GetString() ?? "" : "";
            int code = erreur.Contains("incorrect") ? 401 : erreur.Contains("tentatives") ? 429 : 0;
            throw new ErreurSource(erreur.Length > 0 ? erreur : "Supabase a refusé la demande.", code);
        }
        return json.Deserialize<T>(Json) ?? throw new ErreurSource("Réponse vide de Supabase.");
    }

    public Task<Statistiques> Statistiques(int jours)
        => Appeler<Statistiques>("statistiques", new { p_cle = cle, p_jours = jours });

    public Task<PageFichiers> Fichiers(int page, int par, string q, string type, string hebergeur, string tri)
        => Appeler<PageFichiers>("fichiers", new { p_cle = cle, p_page = page, p_par = par, p_q = q, p_type = type, p_hebergeur = hebergeur, p_tri = tri });

    public async Task<bool> Supprimer(string url)
    {
        var r = await Appeler<JsonElement>("supprimer_envoi", new { p_cle = cle, p_url = url });
        return r.TryGetProperty("ok", out var ok) && ok.GetBoolean();
    }
}
