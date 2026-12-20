// The hosted copy of server.mjs's /api/boxes: the same checks, with the boxes in a private Vercel Blob store.
import { get, put, BlobPreconditionFailedError } from "@vercel/blob";
import { checkData, newBox, MIN_BOXES } from "../public/planner.js";

const reply = (status, body) => Response.json(body, { status, headers: { "Cache-Control": "no-store" } });
/** A change must come from our own page, not from another website. */
const isOwnPage = req => req.headers.get("content-type") === "application/json" && req.headers.get("origin") === new URL(req.url).origin;

const FILE = "boxes.json", options = { access: "private", contentType: "application/json", addRandomSuffix: false };
async function read() {
  const file = await get(FILE, { access: "private", useCache: false });
  if (!file) return { data: { rev: 0, boxes: Array.from({ length: MIN_BOXES }, (_, i) => newBox(i + 1)) } };
  return { data: await new Response(file.stream).json(), etag: file.blob.etag.replace(/^W\//, "") };   // a big file comes compressed with a "weak" tag, which put() never accepts
}

export async function GET() {
  return reply(200, { ...(await read()).data, canEdit: true });
}

export async function PUT(req) {
  if (!isOwnPage(req)) return reply(403, { error: "Changes are only allowed from the app's own page." });
  const next = await req.json().catch(() => null), wrong = checkData(next);
  if (wrong) return reply(400, { error: wrong });
  const { data, etag } = await read(), changed = () => reply(409, { error: "Changed in another window." });
  if (next.rev !== data.rev) return changed();
  if (etag) await put(`backup-${new Date().toISOString().slice(0, 10)}.json`, JSON.stringify(data), { ...options, allowOverwrite: false }).catch(() => {});   // the day's first copy
  const fresh = { rev: data.rev + 1, boxes: next.boxes };
  try { await put(FILE, JSON.stringify(fresh), { ...options, ...(etag ? { ifMatch: etag } : { allowOverwrite: false }) }); }
  catch (e) { if (e instanceof BlobPreconditionFailedError || !etag) return changed(); throw e; }
  return reply(200, { rev: fresh.rev });
}
