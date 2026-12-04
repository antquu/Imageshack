/*
 * ImageShack by antquu (github.com/antquu)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

// Builds every ImageShack link for a file, server side. Same rules as IS.liens in
// commun.js, so the API gives exactly the links the site shows after an upload.
// Files starting with "_" in api/ are not routes on Vercel.

export const CHEMIN_OK = /^\d{4}\/\d{1,2}\/\d{1,2}\/[\w.\-]+$/;
export const CATBOX_OK = /^[a-z0-9]{6,12}\.[a-z0-9]{2,5}$/i;
export const EXT_VIDEO = /\.(mp4|webm|mov|m4v|mkv|avi|ogv)$/i;

const echapper = (s) => String(s).replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);

function cheminDe(url, dossier) {
  const m = new RegExp('/' + dossier + '/(.+)$').exec(url || '');
  return m && CHEMIN_OK.test(m[1]) ? m[1] : null;
}

function idCatbox(url) {
  const m = /^https:\/\/files\.catbox\.moe\/([^/?#]+)$/.exec(url || '');
  return m && CATBOX_OK.test(m[1]) ? m[1] : null;
}

// fichier: { hebergeur, nom, url, mini?, type? } as built by the upload code.
// Returns the JSON object sent by the API.
export function liens(fichier, origine) {
  const o = origine.replace(/\/+$/, '');
  const id = idCatbox(fichier.url);
  if (id) {
    const video = fichier.type === 'video' || EXT_VIDEO.test(id);
    const page = `${o}/v/c/${id}`;
    const nom = fichier.nom || id;
    return {
      ok: true,
      host: 'catbox',
      type: video ? 'video' : 'image',
      name: nom,
      links: {
        direct: `${o}/c/${id}`,
        page,
        bbcode: video ? `[url=${page}]${nom}[/url]` : `[url=${page}][img]${fichier.url}[/img][/url]`,
        html: video
          ? `<a href="${page}">${echapper(nom)}</a>`
          : `<a href="${page}"><img src="${fichier.url}" alt="${echapper(nom)}"></a>`,
        original: fichier.url,
        thumbnail: video ? null : fichier.url,
      },
    };
  }

  const chemin = cheminDe(fichier.url, 'fichiers');
  if (!chemin) return null;
  const cheminMini = cheminDe(fichier.mini, 'minis') || chemin;
  const page = `${o}/v/${chemin}`;
  const mini = `${o}/m/${cheminMini}`;
  const nom = fichier.nom || chemin.split('/').pop();
  return {
    ok: true,
    host: 'noelshack',
    type: 'image',
    name: nom,
    links: {
      direct: `${o}/i/${chemin}`,
      page,
      bbcode: `[url=${page}][img]${mini}[/img][/url]`,
      html: `<a href="${page}"><img src="${mini}" alt="${echapper(nom)}"></a>`,
      original: fichier.url,
      thumbnail: mini,
    },
  };
}

// Recognises a link to a file that is already online and turns it back into the
// host address: Catbox, NoelShack (file, thumbnail or page) or any ImageShack link.
export function depuisLien(brut) {
  let u;
  try { u = new URL(String(brut || '').trim()); } catch { return null; }
  const p = decodeURIComponent(u.pathname);
  let m;

  if (u.hostname === 'files.catbox.moe' && (m = /^\/([^/]+)$/.exec(p)) && CATBOX_OK.test(m[1])) {
    return { hebergeur: 'catbox', url: `https://files.catbox.moe/${m[1]}` };
  }
  if (u.hostname === 'image.noelshack.com' && (m = /^\/(fichiers|minis)\/(.+)$/.exec(p)) && CHEMIN_OK.test(m[2])) {
    return { hebergeur: 'noelshack', url: `https://image.noelshack.com/fichiers/${m[2]}` };
  }
  // NoelShack page: www.noelshack.com/2026-43-7-1792958618-name.png
  if (/(^|\.)noelshack\.com$/.test(u.hostname) && (m = /^\/(\d{4})-(\d{1,2})-(\d{1,2})-([\w.\-]+)$/.exec(p))) {
    const chemin = `${m[1]}/${m[2]}/${m[3]}/${m[4]}`;
    if (CHEMIN_OK.test(chemin)) return { hebergeur: 'noelshack', url: `https://image.noelshack.com/fichiers/${chemin}` };
  }
  // ImageShack links, whatever the domain: /c/<id>, /v/c/<id>, /i/<path>, /m/<path>, /v/<path>
  if ((m = /^\/(?:v\/)?c\/([^/]+)$/.exec(p)) && CATBOX_OK.test(m[1])) {
    return { hebergeur: 'catbox', url: `https://files.catbox.moe/${m[1]}` };
  }
  if ((m = /^\/(?:i|m|v)\/(.+)$/.exec(p)) && CHEMIN_OK.test(m[1])) {
    return { hebergeur: 'noelshack', url: `https://image.noelshack.com/fichiers/${m[1]}` };
  }
  return null;
}

// ---------- Responses ----------
export const CORS = {
  'access-control-allow-origin': '*',
  'access-control-allow-methods': 'GET, POST, OPTIONS',
  'access-control-allow-headers': 'content-type',
  'access-control-max-age': '86400',
};

export function json(corps, status = 200) {
  return new Response(JSON.stringify(corps, null, 2) + '\n', {
    status,
    headers: { 'content-type': 'application/json; charset=utf-8', 'cache-control': 'no-store', ...CORS },
  });
}

export const erreur = (message, status) => json({ ok: false, error: message }, status);

// ?format=text: one link per line, handy in a terminal
export function texte(resultat) {
  const l = resultat.links;
  const lignes = [l.direct, l.page, l.bbcode, l.html, l.original].filter(Boolean);
  return new Response(lignes.join('\n') + '\n', {
    headers: { 'content-type': 'text/plain; charset=utf-8', 'cache-control': 'no-store', ...CORS },
  });
}

export const repondre = (resultat, request) => (
  new URL(request.url).searchParams.get('format') === 'text' ? texte(resultat) : json(resultat)
);

export const origineDe = (request) => process.env.SITE_URL || new URL(request.url).origin;
