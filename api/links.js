/*
 * ImageShack by antquu (github.com/antquu)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

// GET /api/links?url=...: every ImageShack link for a file that is already online.
// Accepts a Catbox or NoelShack address, or any ImageShack link (/c/, /i/, /m/, /v/).
// Nothing is uploaded and nothing is checked at the host: the links are rebuilt
// from the address, exactly like the viewer page does.
//
//   curl "https://imageshack.vercel.app/api/links?url=https://files.catbox.moe/4jvgxe.png"
import { depuisLien, liens, erreur, repondre, origineDe, CORS } from './_liens.js';

export function OPTIONS() {
  return new Response(null, { status: 204, headers: CORS });
}

export function GET(request) {
  const url = new URL(request.url).searchParams.get('url');
  if (!url) return erreur('Add ?url= with a Catbox, NoelShack or ImageShack link.', 400);
  const fichier = depuisLien(url);
  if (!fichier) return erreur('Not a Catbox, NoelShack or ImageShack file link.', 400);
  return repondre(liens(fichier, origineDe(request)), request);
}

export const POST = GET;
