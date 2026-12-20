// node server.mjs [--wifi] [--open]   Serves the app and keeps your boxes in data/boxes.json.
// --wifi also lets other devices on this network look things up. They can read, never change.
import { createServer } from "node:http";
import { readFile, writeFile, rename, mkdir, copyFile } from "node:fs/promises";
import { networkInterfaces } from "node:os";
import { exec } from "node:child_process";
import { extname, join } from "node:path";
import { checkData, newBox, MIN_BOXES } from "./public/planner.js";

const PORT = process.env.PORT || 4780, WIFI = process.argv.includes("--wifi"), ROOT = import.meta.dirname;
const DIR = process.env.DATA_DIR || join(ROOT, "data"), FILE = join(DIR, "boxes.json");
const TYPES = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".svg": "image/svg+xml", ".csv": "text/csv" };
const FILES = ["index.html", "app.js", "planner.js", "capacity.js", "catalog.js", "icons.js", "style.css"];

let data;
try { data = JSON.parse(await readFile(FILE, "utf8")); }
catch (e) {
  if (e.code !== "ENOENT") { console.error(`Could not read ${FILE}: ${e.message}\nNothing was changed. Fix the file, or put yesterday's copy from the data folder in its place.`); process.exit(1); }
  data = { rev: 0, boxes: Array.from({ length: MIN_BOXES }, (_, i) => newBox(i + 1)) };
}

let saving = Promise.resolve();
async function save(next) {
  await mkdir(DIR, { recursive: true });
  await copyFile(FILE, join(DIR, `backup-${new Date().toISOString().slice(0, 10)}.json`), 1).catch(() => {});   // the day's first copy; 1 = never overwrite
  await writeFile(FILE + ".tmp", JSON.stringify(next, null, 1));
  await rename(FILE + ".tmp", FILE);
}

const server = createServer(async (req, res) => {
  const send = (status, body, type = "application/json") => { res.writeHead(status, { "Content-Type": type + "; charset=utf-8", "Cache-Control": "no-store", "X-Content-Type-Options": "nosniff", "Content-Security-Policy": "default-src 'self'; img-src 'self' data:; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'" }); res.end(body); };
  const local = ["127.0.0.1", "::1", "::ffff:127.0.0.1"].includes(req.socket.remoteAddress), host = (req.headers.host ?? "").replace(/:\d+$/, "");
  // only plain addresses, so another website cannot reach this server through its own domain name
  if (!(host === "localhost" || /^\d+(\.\d+){3}$/.test(host))) return send(403, '{"error":"Open this with its address, like localhost."}');
  const canEdit = local && (host === "localhost" || host === "127.0.0.1"), path = new URL(req.url, "http://x").pathname;
  if (path === "/api/boxes" && req.method === "GET") return send(200, JSON.stringify({ ...data, canEdit }));
  if (path === "/api/boxes" && req.method === "PUT") {
    if (!canEdit || req.headers["content-type"] !== "application/json" || (req.headers.origin && req.headers.origin !== `http://${req.headers.host}`)) return send(403, '{"error":"Changes are only allowed on the computer that runs the app."}');
    let body = "";
    try { for await (const part of req.setEncoding("utf8")) if ((body += part).length > 5e6) return send(413, '{"error":"Too much data."}'); } catch { return; }
    let next;
    try { next = JSON.parse(body); } catch { return send(400, '{"error":"Not valid data."}'); }
    const wrong = checkData(next);
    if (wrong) return send(400, JSON.stringify({ error: wrong }));
    saving = saving.then(async () => {   // one at a time, so two tabs cannot undo each other
      if (next.rev !== data.rev) return send(409, JSON.stringify({ error: "Changed in another window." }));
      const fresh = { rev: data.rev + 1, boxes: next.boxes };
      try { await save(fresh); } catch (e) { return send(500, JSON.stringify({ error: "Could not save: " + e.message })); }
      data = fresh;
      send(200, JSON.stringify({ rev: data.rev }));
    });
    return;
  }
  const name = path === "/" ? "index.html" : path.slice(1);
  if (req.method !== "GET" || !FILES.includes(name)) return send(404, "Not found", "text/plain");
  send(200, await readFile(join(ROOT, "public", name)), TYPES[extname(name)]);
});

const open = () => process.argv.includes("--open") && process.platform === "win32" && exec(`start "" http://localhost:${PORT}`);
server.on("error", e => {
  if (e.code !== "EADDRINUSE") throw e;
  console.log(`Already running (or port ${PORT} is taken). Close the other window first to switch modes.`);
  open();
});
server.listen(PORT, WIFI ? "0.0.0.0" : "127.0.0.1", () => {
  console.log(`DeWalt Finder is running. Keep this window open.\n  On this computer:  http://localhost:${PORT}`);
  if (WIFI) for (const a of Object.values(networkInterfaces()).flat()) if (a.family === "IPv4" && !a.internal) console.log(`  On your phone:     http://${a.address}:${PORT}   (look only)`);
  open();
});
