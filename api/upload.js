/*
 * ImageShack by antquu (github.com/antquu)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

// POST /api/upload: uploads a file (or the file at a URL) and answers with every
// ImageShack link at once, like the home page does after an upload.
//
//   curl -F file=@photo.png https://imageshack.vercel.app/api/upload
//   curl -F url=https://example.com/cat.gif https://imageshack.vercel.app/api/upload
//   curl -F file=@photo.png "https://imageshack.vercel.app/api/upload?format=text"
//
// Same route as the site: Catbox first, through the relay on the home VM (Catbox
// refuses uploads coming from Vercel), then NoelShack for images of 4 MB or less.
import { EXT_VIDEO, liens, erreur, repondre, origineDe, CORS } from './_liens.js';

const RELAIS_CATBOX = process.env.CATBOX_RELAY_URL || 'https://googlant.tail33e15b.ts.net/catbox-relay';
// The relay only answers to the site's own origin (vm/catbox-relay.mjs)
const ORIGINE_RELAIS = process.env.CATBOX_RELAY_ORIGIN || 'https://imageshack.vercel.app';
const NOELSHACK_ENVOI = 'https://www.noelshack.com/envoi.json';
const NOELSHACK_URL = 'https://www.noelshack.com/telecharger.json?url=';
const AGENT = 'Mozilla/5.0 (compatible; ImageShack API)';

const MO = 1024 * 1024;
const MAX_CATBOX = 200 * MO;
const MAX_GIF = 20 * MO;
const MAX_NOELSHACK = 4 * MO;
const TYPES_IMAGE = /(\.|\/)(gif|jpe?g|jpe|png|svg|svg\+xml|bmp|tif|tiff|psd|webp)$/i;
const TYPES_NOELSHACK = /(\.|\/)(gif|jpe?g|jpe|png|svg|svg\+xml|bmp|tif|tiff|psd)$/i;
const TYPES_VIDEO = /(\.|\/)(mp4|webm|mov|quicktime|m4v|mkv|x-matroska|avi|x-msvideo|ogv|ogg)$/i;

class ErreurApi extends Error {
  constructor(message, status = 502) {
    super(message);
    this.status = status;
  }
}

const delai = (s) => AbortSignal.timeout(s * 1000);

// ---------- Catbox (through the relay) ----------
function lireCatbox(texte) {
  const r = String(texte || '').trim();
  if (/^https:\/\/files\.catbox\.moe\/[a-z0-9]+\.[a-z0-9]+$/i.test(r)) return r;
  throw new ErreurApi('Catbox: ' + (r.slice(0, 160) || 'empty response'));
}

async function posterCatbox(fd) {
  const r = await fetch(RELAIS_CATBOX, {
    method: 'POST',
    headers: { origin: ORIGINE_RELAIS, 'user-agent': AGENT },
    body: fd,
    signal: delai(50),
  });
  const corps = await r.text();
  if (r.status === 429) throw new ErreurApi('Too many uploads, try again in a minute.', 429);
  if (!r.ok) throw new ErreurApi(`Catbox relay error (${r.status}): ${corps.slice(0, 160)}`);
  return lireCatbox(corps);
}

function catboxFichier(fichier, nom) {
  const fd = new FormData();
  fd.append('reqtype', 'fileupload');
  fd.append('userhash', '');
  fd.append('fileToUpload', fichier, nom);
  return posterCatbox(fd);
}

function catboxUrl(url) {
  const fd = new FormData();
  fd.append('reqtype', 'urlupload');
  fd.append('userhash', '');
  fd.append('url', url);
  return posterCatbox(fd);
}

// ---------- NoelShack (fallback, images only) ----------
async function lireNoelShack(r) {
  let j;
  try { j = JSON.parse(await r.text()); } catch { throw new ErreurApi(`NoelShack: unreadable response (${r.status}).`); }
  if (j.erreurs && j.erreurs !== 'null') {
    throw new ErreurApi('NoelShack: ' + (Array.isArray(j.erreurs) ? j.erreurs.join(' ') : String(j.erreurs)), 422);
  }
  if (!j.url) throw new ErreurApi('NoelShack did not return a link.');
  return { hebergeur: 'noelshack', nom: j.nom, url: j.url, mini: j.mini, type: 'image' };
}

async function noelshackFichier(fichier, nom) {
  const fd = new FormData();
  fd.append('fichier[]', fichier, nom);
  return lireNoelShack(await fetch(NOELSHACK_ENVOI, {
    method: 'POST', headers: { 'user-agent': AGENT }, body: fd, signal: delai(40),
  }));
}

async function noelshackUrl(url) {
  return lireNoelShack(await fetch(NOELSHACK_URL + encodeURIComponent(url), {
    headers: { 'user-agent': AGENT }, signal: delai(40),
  }));
}

// ---------- Request ----------
async function lireRequete(request) {
  const query = new URL(request.url).searchParams.get('url');
  const type = request.headers.get('content-type') || '';
  let fichier = null;
  let url = query;

  if (type.startsWith('multipart/form-data') || type.startsWith('application/x-www-form-urlencoded')) {
    let fd;
    try { fd = await request.formData(); } catch { throw new ErreurApi('Unreadable form data.', 400); }
    for (const champ of ['file', 'fileToUpload', 'image', 'video', 'fichier']) {
      const v = fd.get(champ);
      if (v && typeof v === 'object') { fichier = v; break; }
    }
    url = url || fd.get('url');
  } else if (type.startsWith('application/json')) {
    try { url = url || (await request.json()).url; } catch { throw new ErreurApi('Unreadable JSON body.', 400); }
  } else if (/^(image|video)\//.test(type)) {
    // Raw body: curl --data-binary @photo.png -H "content-type: image/png" .../api/upload?name=photo.png
    const nom = new URL(request.url).searchParams.get('name') || 'file.' + type.split('/')[1].split(/[+;]/)[0].replace('jpeg', 'jpg');
    fichier = new File([await request.arrayBuffer()], nom, { type });
  }
  return { fichier, url: typeof url === 'string' ? url.trim() : null };
}

function verifier(f) {
  const nom = f.name || '';
  const video = TYPES_VIDEO.test(f.type) || TYPES_VIDEO.test(nom);
  const image = TYPES_IMAGE.test(f.type) || TYPES_IMAGE.test(nom);
  if (!image && !video) return 'This file type is not allowed (images and videos only).';
  if (f.size < 1) return 'Empty file.';
  if ((/(\.|\/)gif$/i.test(f.type) || /\.gif$/i.test(nom)) && f.size > MAX_GIF) return 'GIF too large (20 MB max).';
  if (f.size > MAX_CATBOX) return 'File too large (200 MB max).';
  return null;
}

async function envoyerFichier(f) {
  const video = TYPES_VIDEO.test(f.type) || TYPES_VIDEO.test(f.name || '');
  const nom = f.name || 'file';
  try {
    const url = await catboxFichier(f, nom);
    return { hebergeur: 'catbox', nom, url, type: video ? 'video' : 'image' };
  } catch (e) {
    const noelshackPossible = !video && f.size <= MAX_NOELSHACK && (TYPES_NOELSHACK.test(f.type) || TYPES_NOELSHACK.test(nom));
    if (!noelshackPossible) throw e;
    return noelshackFichier(f, nom);
  }
}

async function envoyerUrl(url) {
  try {
    const lien = await catboxUrl(url);
    const nom = decodeURIComponent(url.split(/[?#]/)[0].split('/').pop() || '') || lien.split('/').pop();
    return { hebergeur: 'catbox', nom, url: lien, type: EXT_VIDEO.test(lien) ? 'video' : 'image' };
  } catch {
    return noelshackUrl(url);
  }
}

// Upload statistics for the admin app, same Supabase function as the site (commun.js)
const STATS = 'https://hwseqppvbkbiiwdakskh.supabase.co/rest/v1/rpc/enregistrer_envoi';
const STATS_CLE = 'sb_publishable_gaHcUArp0TEVVQxpPL9lWw_ijWgqoSk';

async function statistique(resultat, fichier) {
  try {
    await fetch(STATS, {
      method: 'POST',
      headers: { apikey: STATS_CLE, 'content-type': 'application/json' },
      body: JSON.stringify({
        p_url: resultat.url, p_nom: resultat.nom, p_type: resultat.type, p_mini: resultat.mini,
        p_source: 'api', p_page: 'api', ...(fichier ? { p_taille: fichier.size, p_mime: fichier.type } : {}),
      }),
      signal: delai(3),
    });
  } catch { /* statistics never fail an upload */ }
}

export function OPTIONS() {
  return new Response(null, { status: 204, headers: CORS });
}

export function GET() {
  return erreur('Use POST with a "file" (multipart/form-data) or a "url". GET /api/links?url=... gives the links of a file already online.', 405);
}

export async function POST(request) {
  try {
    const { fichier, url } = await lireRequete(request);
    let resultat;
    if (fichier) {
      const pb = verifier(fichier);
      if (pb) return erreur(pb, 400);
      resultat = await envoyerFichier(fichier);
    } else if (url) {
      if (!/^https?:\/\/.+/i.test(url)) return erreur('The url must start with http:// or https://', 400);
      resultat = await envoyerUrl(url);
    } else {
      return erreur('Send a "file" field (multipart/form-data) or a "url".', 400);
    }
    const reponse = liens(resultat, origineDe(request));
    if (!reponse) return erreur('The host returned an unexpected link.', 502);
    await statistique(resultat, fichier);
    return repondre(reponse, request);
  } catch (e) {
    if (e.name === 'TimeoutError') return erreur('The host took too long to answer.', 504);
    return erreur(e.message || 'Upload failed.', e.status || 502);
  }
}
