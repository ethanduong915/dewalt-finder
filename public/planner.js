// Reads a parts list, works out what each part is, picks bins for it and places them in boxes. No page code in here.
import { BEARINGS, COLLARS, THREADS, SPACERS } from "./catalog.js";
import { holds, cavity } from "./capacity.js";

export const MIN_BOXES = 5, MAX_BOXES = 30;
/** The 12 places in a box: two rows of five, plus a pocket on each side of the handle. A large bin takes two neighbours in a row. */
export const CELLS = ["A1", "A2", "A3", "A4", "A5", "B1", "B2", "B3", "B4", "B5", "C1", "C2"];
const PAIRS = ["A1", "A3", "B1", "B3", "A2", "A4", "B2", "B4"];   // left half of a large bin, best spots first
const next = cell => cell[0] + (+cell[1] + 1);
export const cellsOf = bin => bin.size === "LARGE" ? [bin.slot, next(bin.slot)] : [bin.slot];
export const slotName = bin => cellsOf(bin).join("–") + ({ TOP: " top", BOTTOM: " bottom" }[bin.height] ?? "");
export const whereInBox = bin => {
  const [row, col] = bin.slot, places = ["far left", "left", "middle", "right", "far right"];
  const spot = row === "C" ? `pocket ${col === "1" ? "left" : "right"} of the handle`
    : `${row === "A" ? "back row by the hinge" : "front row by the handle"}, ${bin.size === "LARGE" ? { 1: "left", 2: "left of middle", 3: "right of middle", 4: "right" }[col] : places[col - 1]}`;
  return spot + (bin.height === "TOP" ? ", upper bin" : bin.height === "BOTTOM" ? ", under the upper bin" : "");
};
export const KINDS = { bolt: "Bolts", spacer: "Spacers", bearing: "Bearings", collar: "Shaft collars", plain: "Other parts", unsorted: "Not sorted" };
export const LAYOUTS = { OPEN: "Open bin", FIT: "Fit to size (one wall)", DIVIDERS: "Dividers (channels)" };
export const THREAD_NAMES = Object.fromEntries(Object.entries(THREADS).map(([k, t]) => [k, t.label]));
const HEADS = { SOCKET: "SHCS", BUTTON: "BHCS", FLAT: "FHCS" };
export const inches = mm => String(Math.round(mm / 25.4 * 1000) / 1000);

// ---- categories
/** [name, family, words that mean it]. The first match wins, so "lock nut" is checked before "lock" and "motor controller" before "motor". */
const GROUPS = [
  ["Threaded inserts", "fastener", /\b(heat[- ]?set|threaded inserts?|inserts?|riv-?nuts?|rivet nuts?|nutserts?|helicoils?|pem)\b/],
  ["Rivets", "fastener", /\brivets?\b/],
  ["Nuts", "fastener", /\b(nuts?|nylocks?|locknuts?|wing ?nuts?)\b/],
  ["Washers", "fastener", /\b(washers?|shims?)\b/],
  ["Standoffs", "fastener", /\b(stand-?offs?|churros?)\b/],
  ["Electronics", "electrical", /\b(motor controllers?|controllers?|spark|talon|victor|robo ?rio|pd[hp]|pcm|radios?|breakers?|fuses?|relays?|regulators?|vrm|raspberry|arduino|batter(y|ies)|chargers?|leds?|resistors?|capacitors?|pcbs?|boards?|cameras?|limelights?|displays?)\b(?!.*\bair\b)/],
  ["Pneumatics", "electrical", /\b(pneumatics?|solenoids?|cylinders?|air tanks?|tubing|push[- ]?to[- ]?connect|fittings?|compressors?|air|npt)\b/],
  ["Connectors & wire", "electrical", /\b(connectors?|contacts?|wires?|cables?|crimps?|terminals?|lugs?|anderson|powerpoles?|pp\d+|wagos?|ferrules?|jst|molex|dupont|pwm|usb|ethernet|rj45|heat ?shrink|housings?|splices?|xt\d+|sb50)\b/],
  ["Sensors", "electrical", /\b(sensors?|encoders?|cancoders?|switch(es)?|gyros?|imu|navx|pigeon|beam ?breaks?|photo ?eyes?|potentiometers?|lidar|canandcoders?|canranges?)\b/],
  ["Motors & servos", "electrical", /\b(motors?|servos?|neos?|falcons?|krakens?|vortex|cims?|minicims?|bag motors?|actuators?)\b/],
  ["Brackets & plates", "supply", /\b(tube stock|extrusions?|brackets?|gussets?)\b/],
  ["Bearings", "motion", /\b(bearings?|bushings?|cam followers?)\b/],
  ["Spacers", "motion", /\bspacers?\b/],
  ["Sprockets & chain", "motion", /\b(sprockets?|chains?|master links?)\b/],
  ["Belts & pulleys", "motion", /\b(belts?|pulleys?|htd|gt2|gt3|timing)\b/],
  ["Gears", "motion", /\b(gears?|gearbox(es)?|pinions?|planetary|dp)\b/],
  ["Wheels", "motion", /\b(wheels?|casters?|rollers?|tread|hubs?)\b/],
  ["Shafts & collars", "motion", /\b(shafts?|collars?|e-?clips?|snap rings?|retaining rings?|dowels?|pins?|keys?|keystock|couplers?|axles?|hex stock|round stock)\b/],
  ["Springs & magnets", "supply", /\b(springs?|magnets?|surgical|bungees?|latex)\b/],
  ["Tape, glue & ties", "supply", /\b(tapes?|glues?|epoxy|loctite|thread ?lock(er)?|adhesives?|zip ?ties?|cable ties?|velcro|grease|lube|lubricant|super ?lube)\b/],
  ["Tools", "supply", /\b(tools?|screw ?drivers?|drills?|bits?|taps?|allen|hex keys?|wrench(es)?|drivers?|blades?|knives|knife|files?|reamers?|end ?mills?|pliers|calipers?)\b/],
  ["Brackets & plates", "supply", /\b(plates?|angles?|hinges?|clamps?|mounts?|tubes?|end ?caps?)\b/],
  ["Set screws", "fastener", /\b(set ?screws?|grub)\b/],
  ["Socket head bolts", "fastener", /\b(shcs|socket ?head|cap ?screws?)\b/],
  ["Button head bolts", "fastener", /\b(bhcs|button ?head)\b/],
  ["Flat head bolts", "fastener", /\b(fhcs|flat ?head|countersunk)\b/],
  ["Pan head bolts", "fastener", /\b(phcs|pan ?head|phillips)\b/],
  ["Hex head bolts", "fastener", /\b(hhcs|hex (head|bolts?))\b/],
  ["Other bolts", "fastener", /\b(bolts?|screws?|shcs|bhcs|fhcs|hhcs|phcs|threaded rods?|studs?)\b/],
];
/** Every type, in the order they are put in boxes. */
export const GROUP_NAMES = [...new Set(["Socket head bolts", "Button head bolts", "Flat head bolts", "Pan head bolts", "Hex head bolts", "Other bolts", "Set screws", ...GROUPS.map(g => g[0]), "Other parts"])];
const typeRank = bin => { const g = groupOf(bin), i = GROUP_NAMES.indexOf(g); return g === "Not sorted" ? 99 : i < 0 ? 98 : i; };
const VAGUE = /^(hardware|misc\w*|miscellaneous|others?|other parts|parts?|general|unsorted|not sorted|none|n\/?a|stuff|items?|-|\?)?$/i;
/** The category of a part: the one given if it is one of ours, else from the words in its name, else the given text. "" when nothing tells. */
export function categorize(name, given = "") {
  const own = (given ?? "").trim(), same = GROUP_NAMES.find(g => g.toLowerCase() === own.toLowerCase());
  if (same) return same;
  const by = text => GROUPS.find(g => g[2].test(text.toLowerCase()))?.[0];
  return by(name ?? "") ?? by(own) ?? (VAGUE.test(own) ? "" : own);
}
const HEAD_GROUP = { SOCKET: "Socket head bolts", BUTTON: "Button head bolts", FLAT: "Flat head bolts" };
const KIND_GROUP = { spacer: "Spacers", bearing: "Bearings", collar: "Shafts & collars", unsorted: "Not sorted" };
export const groupOf = bin => KIND_GROUP[bin.kind] ?? HEAD_GROUP[bin.kind === "bolt" && bin.spec.head] ?? (categorize(bin.items[0]?.name, bin.items[0]?.category) || "Other parts");
export const familyOf = group => group === "Not sorted" ? "unsorted" : GROUPS.find(g => g[0] === group)?.[1] ?? "other";

/** The text on a bin, matching what the Onshape features engrave. */
export function labelOf({ kind, spec, items }) {
  if (kind === "bolt") return `${THREADS[spec.thread].label} x ${THREADS[spec.thread].metric ? Math.round(spec.length) + "mm" : inches(spec.length) + '"'} ${HEADS[spec.head]}`;
  if (kind === "bearing") return BEARINGS[spec.bearing].label;
  if (kind === "spacer") return `${SPACERS[spec.spacer].half ? "1/2" : "3/8"}" hex x ${SPACERS[spec.spacer].lenText}" spacer`;
  if (kind === "collar") return `${COLLARS[spec.collar].boreName} collar ${COLLARS[spec.collar].od}" OD`;
  return items.map(i => i.name).join(" / ") || "Empty bin";
}
/** Which side the label goes on. A small plain bin with one part turns its label to the handle. */
export const sideOf = b => b.kind !== "plain" ? b.side : b.size === "SMALL" && b.slot[0] !== "C" && b.items.length < 2 ? "SHORT" : "LONG";
/** Turn the label of a small bolt or spacer bin to the handle where it stands, if its parts still fit. Beside the handle the bin lies sideways. */
export function faceHandle(b) {
  const side = b.slot[0] === "C" ? "LONG" : "SHORT", have = b.items.reduce((s, i) => s + (i.qty ?? 0), 0);
  if (b.made || b.size === "LARGE" || b.side === side || !["bolt", "spacer"].includes(b.kind)) return b;
  const turned = { ...b, side }, now = capacityOf(b).count, then = capacityOf(turned).count;
  return then && (then >= have || then >= now) ? turned : b;
}
/** How many parts a bin holds: { count, why }, or null for a plain bin, where it depends on the part. */
export const capacityOf = b => b.kind === "plain" || b.kind === "unsorted" ? null : holds(b.kind, b.spec, b.size, b.height, b.side, { layout: b.layout, notch: b.notch });

// ---- reading the list
const HEADERS = {
  name: /^(item|part|name|description|desc|part name|item name|component|material)s?$/, qty: /^(qty|quantity|count|amount|pcs|pieces|on hand|stock|total|#)$/,
  pn: /^(part ?(number|num|no|#)\.?|p\/?n|sku|mpn|vendor part.*|item (number|no|#))$/, category: /^(category|type|group|kind|section)$/,
  size: /^(size|dimensions?|dims?|each size|size \(mm\)|size \(in\))$/, note: /^(notes?|comments?|vendor|supplier|link|url)$/,
};
function splitRows(text) {
  const sample = text.slice(0, 5000), sep = sample.includes("\t") ? "\t" : (sample.match(/;/g)?.length ?? 0) > (sample.match(/,/g)?.length ?? 0) ? ";" : ",";
  const rows = [[""]];
  let quoted = false;
  for (let i = 0; i < text.length; i++) {
    const ch = text[i], row = rows.at(-1);
    if (quoted) {
      if (ch !== '"') row[row.length - 1] += ch;
      else if (text[i + 1] === '"') { row[row.length - 1] += '"'; i++; }
      else quoted = false;
    } else if (ch === '"' && !row.at(-1).trim() && closesCell(text, i, sep)) { row[row.length - 1] = ""; quoted = true; }   // an inch mark inside a cell is not a quote
    else if (ch === sep) row.push("");
    else if (ch === "\n") rows.push([""]);
    else if (ch !== "\r") row[row.length - 1] += ch;
  }
  return rows.map(r => r.map(c => c.trim())).filter(r => r.some(Boolean));
}
function closesCell(text, i, sep) {
  for (let j = i + 1; j < text.length; j++) if (text[j] === '"') {
    if (text[j + 1] === '"') j++;
    else return j + 1 === text.length || text[j + 1] === sep || /[\r\n]/.test(text[j + 1]);
  }
  return false;
}
const asQty = s => { const m = String(s ?? "").replace(/(\d),(?=\d{3}\b)/g, "$1").match(/^\s*(\d+)\s*(x|pcs?|pieces|ea)?\.?\s*$/i); return m ? +m[1] : null; };
/** "20 x 15 x 5 mm" or "1 x 0.5 x 0.25 in" as mm, longest first; null when it is not a size. */
export function asSize(text) {
  const t = String(text ?? "").replace(/["”]/g, " in ").toLowerCase(), n = t.match(/\d+[- ]\d+\/\d+|\d+\/\d+|\d*\.?\d+/g);
  if (!n || n.length > 3 || !/(mm|in|cm)\b/.test(t)) return null;
  const u = /mm/.test(t) ? 1 : /cm/.test(t) ? 10 : 25.4, v = n.map(x => number(x) * u);
  if (v.some(x => !(x > 0))) return null;
  while (v.length < 3) v.push(v.at(-1));
  return v.sort((a, b) => b - a);
}

/** Pasted text or a CSV file as [{ name, qty, pn, category, size, note }]. Without a header row the first text column is the name. */
export function parseList(text) {
  const rows = splitRows(text.replace(/^\uFEFF/, ""));
  if (!rows.length) return [];
  const cols = {};
  rows[0].forEach((h, i) => { for (const [k, re] of Object.entries(HEADERS)) if (cols[k] === undefined && re.test(h.toLowerCase())) { cols[k] = i; break; } });
  const headed = cols.name !== undefined || cols.pn !== undefined;
  const wide = rows.some(r => r.filter(Boolean).length > 1);
  let section = "";
  return (headed ? rows.slice(1) : rows).map(r => {
    // a row that is only a heading, like "Electrical:", names the category of the rows under it
    const only = r.filter(Boolean).length === 1 && r.find(Boolean), title = only && only.replace(/:$/, "").trim();
    if (only && !/\d/.test(only) && (/:$/.test(only) || (wide && (GROUP_NAMES.some(g => g.toLowerCase() === title.toLowerCase()) || /^(electrical|hardware|fasteners|mechanical|motion|misc|other|supplies)$/i.test(title))))) { section = title; return { name: "" }; }
    const item = readRow(r);
    // "(50-Pack)" with quantity 5 is 250 parts; a shop's back-order remark is not part of the name
    const late = item.name.match(/\s*\*?\s*qty:?\s*\d+\s+(?:is|are)\s+back-?ordered/i), name = late ? item.name.replace(late[0], "").trim() : item.name;
    const p = name.match(/\b(\d+)[- ]?(?:pack|pk|ct)\b|\b(?:pack|box|bag) of (\d+)\b/i), each = p ? +(p[1] ?? p[2]) : 1, packs = item.qty ?? 1;
    const note = [item.note, each > 1 && `${packs} ${packs === 1 ? "pack" : "packs"} of ${each}`, late && "was back-ordered"].filter(Boolean).join(", ");
    return { ...item, name, note, qty: each > 1 ? packs * each : item.qty, category: item.category || section };
  }).filter(r => r.name);
  function readRow(r) {
    if (headed) {
      const g = k => cols[k] === undefined ? "" : r[cols[k]] ?? "";
      return { name: g("name") || g("pn"), qty: asQty(g("qty")) ?? (parseInt(g("qty")) || null), pn: g("name") ? g("pn") : "", category: g("category"), size: asSize(g("size")), note: g("note") };
    }
    let qty = null, cells = r.slice();
    const at = cells.findIndex(c => asQty(c) !== null);
    if (at >= 0 && cells.length > 1) qty = asQty(cells.splice(at, 1)[0]);
    let name = cells.shift() ?? "";
    const lead = qty === null && (name.match(/^(\d+)\s*(?:x|pcs?)\s+(?=[^\d\s]|\d*\D)(.+)$/i) ?? name.match(/^(.+?)\s*[-–:(]?\s*(?:qty|x)\s*:?\s*(\d+)\)?$/i));
    if (lead && !/^\d+$/.test(lead[1])) { name = lead[1]; qty = +lead[2]; } else if (lead) { qty = +lead[1]; name = lead[2]; }
    const size = cells.map(asSize).find(Boolean) ?? null;
    return { name, qty, pn: "", category: "", size, note: cells.filter(c => c && !asSize(c)).join(", ") };
  }
}

// ---- working out what a part is
/** "1-1/4", "1 1/4", "3/8" or ".5" as a number. */
function number(s) {
  const m = s.trim().match(/^(?:(\d+)[- ])?(\d+)\/(\d+)$/);
  return m ? +(m[1] ?? 0) + m[2] / m[3] : parseFloat(s);
}
const NUM = String.raw`(\d+[- ]\d+\/\d+|\d+\/\d+|\d*\.?\d+)`;
const squash = s => s.toLowerCase().replace(/[^a-z0-9]/g, "");
const VENDOR = /\b(?:am-?\d{4}[a-z]?|wcp-?\d{4}|rev-?\d{2}-?\d{4}|ttb-?\d{4}|fr\d+zz|\d{3}-\d{4})\b/gi;
function byPartNumber(text) {
  const found = (text.match(VENDOR) ?? []).map(squash);
  if (!found.length) return null;
  const hit = (table, key, of) => Object.keys(table).find(k => of(table[k]).some(p => found.includes(squash(p))));
  const bearing = hit(BEARINGS, "bearing", b => b.parts.split(" / "));
  if (bearing) return { kind: "bearing", spec: { bearing } };
  const collar = hit(COLLARS, "collar", c => [c.pn]);
  if (collar) return { kind: "collar", spec: { collar } };
  const spacer = hit(SPACERS, "spacer", s => [s.pn]);
  return spacer ? { kind: "spacer", spec: { spacer } } : null;
}
/** Every number in a text, in inches. A number without a unit is mm only when the text never mentions inches. */
function inInches(low) {
  const mm = /\d\s*mm\b/.test(low) && !/\d\s*(?:"|in\b|inch)/.test(low);
  return [...low.matchAll(new RegExp(NUM + String.raw`\s*(mm\b|"|in\b|inch)?`, "g"))].map(m => number(m[1]) / (m[2] === "mm" || (!m[2] && mm) ? 25.4 : 1));
}
/** A size read from a name like '.35" OD x .062" WD' or 'tube (47")', as mm, longest first. */
function sizeInName(low) {
  const at = re => { const m = low.match(new RegExp(NUM + String.raw`\s*(mm|"|in\b)?\s*` + re)); return m && number(m[1]) * (m[2] === "mm" ? 1 : 25.4); };
  const od = at("od\\b"), long = at("\\)\\s*$"), thick = at("(?:wd|thick|wide|l|long)\\b");
  return od || long ? [od || 10, od || 10, long || thick || od].sort((a, b) => b - a) : null;
}
const near = (a, b) => Math.abs(a - b) < 0.006;

/** What a list line is: { kind, spec, category, note }. A part that needs an answer from you, or that nothing here can name, is "unsorted". */
export function recognize(item) {
  const text = `${item.name} ${item.pn ?? ""}`.replace(/[”″]/g, '"').replace(/[×]/g, "x"), low = text.toLowerCase();
  const pn = byPartNumber(text);
  if (pn) return pn;
  const category = categorize(item.name, item.category);
  const size = item.size ?? sizeInName(low);
  const plain = note => category ? { kind: "plain", spec: { quarters: 0 }, category, size, note } : { kind: "unsorted", spec: {}, category, size, note: "Not sure what this is. Pick a type, or it gets a red bin." };
  if (/\bbearings?\b/.test(low)) {
    const sizes = inInches(low);
    const shape = /round(ed)? hex|thunderhex/.test(low) ? "ROUNDED_HEX" : /\bhex\b/.test(low) ? "HEX" : /\bround\b|\bid\b/.test(low) ? "ROUND" : null;
    const nominal = b => b.shape === "ROUNDED_HEX" ? [b.bore, b.bore > 0.5 ? 0.5 : 0.375] : [b.bore];
    const fit = Object.keys(BEARINGS).filter(k => { const b = BEARINGS[k];
      return (!shape || b.shape === shape) && !/needle|groove|bushing|spline/i.test(b.label) && sizes.some(s => nominal(b).some(n => near(n, s))) && (sizes.length < 2 || sizes.some(s => near(b.od, s))); });
    if (fit.length === 1) return { kind: "bearing", spec: { bearing: fit[0] } };
    return plain(fit.length ? `Could be ${fit.length} different bearings. Pick one under Type to get its own kind of bin.` : "Not a bearing with its own bin, so it gets a plain one.");
  }
  if (/\bcollars?\b/.test(low)) {
    const sizes = inInches(low), shape = /\bhex\b/.test(low) ? "HEX" : /\bround\b/.test(low) ? "ROUND" : null;
    const fit = Object.keys(COLLARS).filter(k => { const c = COLLARS[k]; return (!shape || c.shape === shape) && sizes.some(s => near(c.bore, s)) && (sizes.length < 2 || sizes.some(s => near(c.od, s))); });
    if (fit.length === 1) return { kind: "collar", spec: { collar: fit[0] } };
    return plain(fit.length ? `Could be ${fit.length} different collars. Pick one under Type to get its own kind of bin.` : "Not a collar with its own bin, so it gets a plain one.");
  }
  if (/\bspacers?\b/.test(low) && /hex/.test(low)) {
    const n = [...low.matchAll(new RegExp(NUM, "g"))].map(m => number(m[0])), half = n.some(x => near(x, 0.5)), bore = half && n[0] !== 0.375 ? 0.5 : n.some(x => near(x, 0.375)) ? 0.375 : null;
    const rest = n.slice(); if (bore) rest.splice(rest.findIndex(x => near(x, bore)), 1);
    const hit = bore && Object.keys(SPACERS).find(k => SPACERS[k].half === (bore === 0.5) && rest.some(x => Math.abs(x - SPACERS[k].len) < 0.002));
    return hit ? { kind: "spacer", spec: { spacer: hit } } : plain("Not a spacer with its own bin, so it gets a plain one.");
  }
  const th = low.match(/(?:#|\bno\.?\s*)?\b(4-40|6-32|8-32|10-24|10-32|1\/4-20|1\/4"-20|m3|m4|m5)(?!\d|[a-wyz])(?:(?<=m[345])\s*[x-]\s*0\.[578]\b)?/);
  if (th && !/\b(nuts?|washers?|inserts?|standoffs?|taps?|drills?|rivnuts?|rivets?|threaded rods?|couplers?)\b/.test(low)) {
    const thread = { "1/4-20": "Q_20", '1/4"-20': "Q_20", m3: "M3", m4: "M4", m5: "M5" }[th[1]] ?? "N" + th[1].replace("-", "_");
    const after = low.slice(th.index + th[0].length), m = after.match(new RegExp(String.raw`(?:x|,|-|\s)\s*${NUM}\s*(mm|"|in\b|inch)?`))
      ?? low.slice(0, th.index).match(new RegExp(String.raw`${NUM}\s*(mm|"|in\b|inch)\s*(?:long)?\W*$`));   // or the length comes first
    const length = m && number(m[1]) * (m[2] === "mm" || (!m[2] && THREADS[thread].metric) ? 1 : 25.4);
    if (!(length >= 2 && length <= 150)) return plain("Bolt length not found. Pick Bolt under Type and set it.");
    if (/\b(phcs|pan|phillips|hhcs|hex (head|bolt)|low[- ]head|truss|shoulder|set ?screws?|grub|followers?)\b/.test(low)) return plain("This head type has no bin of its own, so it gets a plain one. Pick Bolt under Type to use the closest head.");
    const head = /button|bhcs/.test(low) ? "BUTTON" : /flat|countersunk|fhcs/.test(low) ? "FLAT" : "SOCKET";
    return { kind: "bolt", spec: { thread, length: Math.round(length * 1000) / 1000, head } };
  }
  return plain(size ? "" : "No size given, so it gets half a small bin.");
}

// ---- choosing bins
let seq = 0;
export const newId = () => Date.now().toString(36) + (seq++).toString(36) + Math.random().toString(36).slice(2, 6);
/** Fewest parts a small or large bin holds over these heights, and which side its label goes on. */
function best(kind, spec, size, heights, need) {
  const count = side => Math.min(...heights.map(h => holds(kind, spec, size, h, side).count));
  const long = count("LONG");
  if (size === "LARGE" || (kind !== "bolt" && kind !== "spacer")) return { side: "LONG", count: long };
  const short = count("SHORT");   // short side: the label faces the handle
  return short && (short >= need || short >= long) ? { side: "SHORT", count: short } : { side: "LONG", count: long };
}
/** Quarters of a small bin a plain part needs (8 = a large bin), or 0 when it is too long for any bin. */
export function quartersFor(size, need) {
  if (!size) return 2;
  const s = cavity("SMALL", "FULL"), l = cavity("LARGE", "FULL"), quarter = s.len / 4 * s.dep * (s.high - 12) * 0.5;   // 12 mm for the label shelf, half filled
  if (size[0] > l.len) return 0;
  const q = Math.ceil(size[0] * size[1] * size[2] * need / quarter);
  const least = size[0] > s.len ? 8 : size[0] > s.dep ? 4 : size[1] > s.len / 2 - 2 ? 4 : size[1] > s.len / 4 - 2 ? 2 : 1;
  return Math.max(q, least);
}

/** Bins for the items, not yet placed: one bin per part, never copies of it. What a bin cannot hold stays in its packs.
 *  options: { spare: extra room in %, thin: bolts, spacers, bearings and collars get half-height bins }. */
export function makeBins(items, { spare = 25, thin = false } = {}) {
  const bins = [], problems = [], plain = [], order = Object.keys(KINDS);
  const threads = Object.keys(THREADS), rank = i => [order.indexOf(i.kind), i.kind === "bolt" ? threads.indexOf(i.spec.thread) * 1000 + i.spec.length : 0];
  const bin = (item, props, parts) => ({ id: newId(), kind: item.kind, spec: item.spec, size: "SMALL", height: "FULL", side: "LONG", made: false, ...props, items: parts });
  const partOf = it => ({ name: it.name, qty: it.qty, pn: it.pn, note: it.note, category: it.category });
  const same = new Map();   // the same bolt on two lines of a list shares one bin
  for (const it of items.slice().sort((a, b) => rank(a)[0] - rank(b)[0] || rank(a)[1] - rank(b)[1])) {
    if (it.kind === "plain" || it.kind === "unsorted") {
      const q = it.spec.quarters || quartersFor(it.size, Math.ceil((it.qty || 1) * (1 + spare / 100)));
      if (!q) problems.push(`${it.name} is too long for any bin (${Math.round(it.size[0])} mm).`);
      else if (it.kind === "unsorted") bins.push(bin(it, { spec: {}, size: q > 4 ? "LARGE" : "SMALL" }, [partOf(it)]));   // a red bin of its own: nothing in it to keep two parts apart
      else plain.push({ q: q > 4 ? 8 : q, part: partOf(it) });
      continue;
    }
    const key = [it.kind, ...Object.values(it.spec).map(v => typeof v === "number" ? v.toFixed(1) : v)].join();
    if (same.has(key)) same.get(key).push(it); else same.set(key, [it]);
  }
  for (const list of same.values()) {
    const it = list[0], have = list.reduce((s, i) => s + (i.qty || 1), 0), need = Math.ceil(have * (1 + spare / 100));
    const short = it.kind === "bolt" && it.spec.length < 25.5;   // up to 1": always one place, however many there are
    const pick = heights => {   // the small bin if it holds everything, else whichever holds more
      const [s, l] = ["SMALL", "LARGE"].map(size => ({ size, ...best(it.kind, it.spec, size, heights, need) }));
      return s.count >= need || (short && s.count) ? s : l.count >= need ? l : s.count >= have || s.count >= l.count ? s : l;
    };
    let half = thin ? pick(["BOTTOM", "TOP"]) : { count: 0 };
    if (short && half.count < need) half = { count: 0 };   // a full-height small bin holds more in the same place
    const { size, side, count } = half.count ? half : pick(["FULL"]);
    if (!count) { problems.push(`${it.name} does not fit a labelled bin, so it got a plain one.`); plain.push(...list.map(i => ({ q: 8, part: partOf(i) }))); continue; }
    bins.push(bin(it, { size, side, height: half.count ? "THIN" : "FULL" }, list.map(partOf)));
  }
  // plain parts share small bins in quarter steps, the same category together
  const open = [], solo = { kind: "plain", spec: {} };
  plain.sort((a, b) => (a.part.category ?? "").localeCompare(b.part.category ?? "") || b.q - a.q);
  for (const { q, part } of plain) {
    const p = { ...part, quarters: q };
    if (q === 8) { bins.push(bin(solo, { size: "LARGE" }, [p])); continue; }
    const host = open.find(b => b.items[0].category === part.category && b.items.reduce((s, i) => s + i.quarters, 0) + q <= 4);
    if (host) host.items.push(p);
    else { const b = bin(solo, {}, [p]); bins.push(b); open.push(b); }
  }
  return { bins: pairThin(bins.sort((a, b) => typeRank(a) - typeRank(b))), problems };
}
/** Put thin bins of one size together as bottom + top. One left over becomes a full-height bin. */
function pairThin(bins) {
  const units = [];
  const waiting = {};
  for (const b of bins) {
    if (b.height !== "THIN") { units.push([b]); continue; }
    const mate = waiting[b.size];
    if (mate) { mate.push(b); delete waiting[b.size]; } else units.push(waiting[b.size] = [b]);
  }
  for (const u of units) if (u[0].height === "THIN") {
    if (u.length === 2) { u[0].height = "BOTTOM"; u[1].height = "TOP"; }
    else u[0].height = "FULL";
  }
  return units;
}

// ---- placing bins in boxes
export const freeCells = box => { const used = new Set(box.bins.flatMap(cellsOf)); return CELLS.filter(c => !used.has(c)); };
/** Slots for units in the free cells (large ones first), or null when they do not fit. */
function arrange(free, units) {
  const left = new Set(free), slots = new Map();
  for (const u of units.filter(u => u[0].size === "LARGE")) {
    const at = PAIRS.find(c => left.has(c) && left.has(next(c)));
    if (!at) return null;
    slots.set(u, at); left.delete(at); left.delete(next(at));
  }
  // two of the small bins go beside the handle, so the rows keep room for large ones
  const small = units.length - slots.size, beside = [...left].filter(c => c[0] === "C").slice(0, small), rest = [...[...left].filter(c => c[0] !== "C").slice(0, small - beside.length), ...beside];
  for (const u of units.filter(u => u[0].size !== "LARGE")) { if (!rest.length) return null; slots.set(u, rest.shift()); }
  return slots;
}
/** What a box is called: the name you gave it, else its number. Two boxes with one name show the number too. */
export const titleOf = (box, boxes) => !box.name ? `Box ${box.n}` : boxes.some(b => b !== box && b.n !== box.n && b.name === box.name) ? `${box.name} (box ${box.n})` : box.name;
export const contentsOf = box => { const kinds = [...countGroups(box.bins).keys()]; return kinds.length > 3 ? kinds.slice(0, 2).join(", ") + " and more" : kinds.join(", "); };
export const newBox = n => ({ n, name: "", place: "", bins: [] });

/** Place units in copies of the boxes. options: { reserve: places to leave empty per box, together: start each kind in a fresh box }. */
export function placeBins(boxes, units, { reserve = 2, together = false } = {}) {
  const out = boxes.map(b => ({ ...b, bins: b.bins.slice() })), added = new Map(out.map(b => [b, []])), unplaced = [];
  const fits = (box, ...us) => { const all = [...added.get(box), ...us], free = freeCells(box);
    return free.length - all.reduce((s, x) => s + (x[0].size === "LARGE" ? 2 : 1), 0) >= reserve && arrange(free, all); };
  const empty = b => !b.bins.length && !added.get(b).length;
  const home = {};
  for (const u of units) {
    const kind = groupOf(u[0]), mine = home[kind] ??= out.filter(b => b.bins.some(x => groupOf(x) === kind));   // next to its own kind
    let box = mine.find(b => fits(b, u)) ?? (together || mine.length ? null : out.find(b => fits(b, ...units.filter(x => groupOf(x[0]) === kind))))   // a box with room for all of its kind
      ?? (together || mine.length ? out.find(b => empty(b) && fits(b, u)) : out.find(b => fits(b, u)))
      ?? (together ? undefined : out.find(b => fits(b, u)));   // fill gaps before opening another box
    if (!box && out.length < MAX_BOXES) { box = newBox(out.length + 1); out.push(box); added.set(box, []); if (!fits(box, u)) box = null; }
    box ??= out.find(b => fits(b, u));
    if (!box) { unplaced.push(u); continue; }
    added.get(box).push(u);
    if (!mine.includes(box)) mine.push(box);
  }
  for (const [box, us] of added) {
    if (!us.length) continue;
    const slots = arrange(freeCells(box), us);
    for (const u of us) for (const b of u) box.bins.push({ ...faceHandle({ ...b, slot: slots.get(u) }), isNew: true });
  }
  return { boxes: out, unplaced: unplaced.flat() };
}

/** Bins per category, biggest first. */
export function countGroups(bins) {
  const n = new Map();
  for (const b of bins) n.set(groupOf(b), (n.get(groupOf(b)) ?? 0) + 1);
  return new Map([...n].sort((a, b) => b[1] - a[1]));
}

// ---- new purchases
/** Whether a list item is the part in a bin: the same catalog part, else the same part number or name. */
export function isSame(item, bin, stored) {
  const other = stored.name && recognize(stored);   // a pan head filed in a socket head bin is not a socket head
  if (item.kind === bin.kind && item.kind !== "plain" && item.kind !== "unsorted" && !(other && other.kind === "plain" && /head type/.test(other.note)))
    return Object.keys(item.spec).every(k => typeof item.spec[k] === "number" ? Math.abs(item.spec[k] - bin.spec[k]) < 0.1 : item.spec[k] === bin.spec[k]);
  return (!!item.pn && !!stored.pn && squash(item.pn) === squash(stored.pn)) || (!!squash(item.name) && squash(item.name) === squash(stored.name));
}
/** Add bought parts to the bins that already hold them. Returns { boxes, added: [{ name, qty, box, bin }], left: what still needs bins }. */
export function topUp(boxes, items) {
  const out = structuredClone(boxes), added = [], left = [];
  for (const it of items) {
    let more = it.qty ?? 1;
    const homes = out.flatMap(box => box.bins.flatMap(bin => bin.items.filter(s => isSame(it, bin, s)).map(stored => ({ box, bin, stored }))));
    for (const { box, bin, stored } of homes) {
      const room = capacityOf(bin) ? Math.max(0, capacityOf(bin).count - bin.items.reduce((s, i) => s + (i.qty ?? 0), 0)) : Infinity, take = Math.min(room, more);
      if (!take) continue;
      stored.qty = (stored.qty ?? 0) + take; more -= take;
      added.push({ name: stored.name, qty: take, box: box.n, bin });
    }
    if (!homes.length) { left.push(it); continue; }
    if (more) {   // over what the bins hold: still counted there, never a second bin of the same part
      const { box, bin, stored } = homes[0], line = added.find(a => a.bin === bin);
      stored.qty = (stored.qty ?? 0) + more;
      if (line) line.qty += more; else added.push({ name: stored.name, qty: more, box: box.n, bin });
    }
  }
  return { boxes: out, added, left };
}

/** Whether a bin fits at its slot: inside the box, and clear of the others unless it is the other half of a thin pair. */
export function canPlace(box, bin) {
  const cells = cellsOf(bin);
  if (cells.some(c => !CELLS.includes(c))) return false;
  if (bin.size === "LARGE" && bin.slot[0] === "C") return false;   // a large bin does not fit beside the handle
  return box.bins.every(b => b.id === bin.id || !cellsOf(b).some(c => cells.includes(c))
    || (b.slot === bin.slot && b.size === bin.size && [b.height, bin.height].sort().join() === "BOTTOM,TOP"));
}
/** Where this bin could go in a box. */
export const placesFor = (box, bin) => CELLS.filter(slot => canPlace(box, { ...bin, slot }));

/** Move a bin to a place in a box, with its other half if it is stacked. What stood there goes where the bin came from, or to a free place.
 *  slots: the places to try, best first. Returns { boxes, box, slot, swapped }, or null when there is no room. */
export function moveBin(boxes, id, n, slots) {
  const tries = slots.map(slot => {
    const out = structuredClone(boxes), from = out.find(b => b.bins.some(x => x.id === id)), to = out.find(b => b.n === n), bin = from?.bins.find(x => x.id === id);
    if (!bin || !to) return null;
    const old = cellsOf(bin), cells = cellsOf({ ...bin, slot }), stack = from.bins.filter(b => b.slot === bin.slot), size = bin.size;
    if (!canPlace(newBox(0), { ...bin, slot })) return null;
    const take = (box, bins) => { box.bins = box.bins.filter(b => !bins.includes(b)); };
    const put = (box, bins, at) => bins.every(b => canPlace(box, { ...b, slot: at })) && box.bins.push(...bins.map(b => faceHandle({ ...b, slot: at })));
    take(from, stack);
    const hit = to.bins.filter(b => cellsOf(b).some(c => cells.includes(c)));
    take(to, hit);
    put(to, stack, slot);
    const moved = [...new Set(hit.map(b => b.slot))].map(s => hit.filter(b => b.slot === s)).sort((a, b) => (b[0].size === "LARGE") - (a[0].size === "LARGE"));
    for (const bins of moved) {
      const i = Math.max(0, cells.indexOf(bins[0].slot)), near = [old[i], old[0], ...CELLS].filter(Boolean), left = old[0][0] + (old[0][1] - 1);
      if (!(bins[0].size === "LARGE" && size === "SMALL" ? [old[0], left, ...CELLS] : near).some(at => put(from, bins, at)) && !CELLS.some(at => put(to, bins, at))) return null;
    }
    return { boxes: out, box: to, slot, swapped: hit };
  }).filter(Boolean);
  return tries.find(t => !t.swapped.length) ?? tries[0] ?? null;
}

/** What is wrong with saved data, or "" when it is fine. Runs on the server before every save and on a restored backup. */
export function checkData(data) {
  const text = (v, max = 300) => v == null || (typeof v === "string" && v.length <= max), one = (v, list) => list.includes(v);
  const own = (list, k) => typeof k === "string" && Object.hasOwn(list, k);
  const good = { bolt: s => own(THREADS, s.thread) && own(HEADS, s.head) && typeof s.length === "number" && s.length >= 2 && s.length <= 150, spacer: s => own(SPACERS, s.spacer), bearing: s => own(BEARINGS, s.bearing), collar: s => own(COLLARS, s.collar),
    plain: s => s.quarters == null || Number.isInteger(s.quarters), unsorted: () => true };
  if (!Array.isArray(data?.boxes) || data.boxes.length < 1 || data.boxes.length > MAX_BOXES) return "This is not a DeWalt Finder file.";
  const seen = new Set();
  for (const box of data.boxes) {
    if (!Number.isInteger(box?.n) || box.n < 1 || box.n > 999 || seen.has(box.n) || !text(box.name) || !text(box.place) || !Array.isArray(box.bins)) return "A box is damaged or appears twice.";
    seen.add(box.n);
    for (const b of box.bins) {
      const ok = typeof b?.id === "string" && /^[\w-]{1,40}$/.test(b.id) && !seen.has(b.id) && Object.hasOwn(good, b.kind) && b.spec && good[b.kind](b.spec)
        && one(b.size, ["SMALL", "LARGE"]) && one(b.height, ["FULL", "BOTTOM", "TOP"]) && one(b.side, ["LONG", "SHORT"]) && (b.layout == null || own(LAYOUTS, b.layout)) && (b.notch == null || typeof b.notch === "boolean") && typeof b.slot === "string"
        && Array.isArray(b.items) && b.items.every(i => i && typeof i.name === "string" && i.name.length <= 300 && [i.pn, i.note, i.category].every(v => text(v)) && (i.qty == null || (Number.isInteger(i.qty) && i.qty >= 0)) && (i.quarters == null || one(i.quarters, [1, 2, 3, 4, 8])));
      if (!ok) return `A bin in box ${box.n} is damaged.`;
      seen.add(b.id);
      if (!canPlace(box, b)) return `Two bins overlap in box ${box.n}.`;
    }
  }
  return "";
}

// ---- two tabs or devices changing the boxes at once
/** Put my change (base -> mine) on top of what someone else saved meanwhile (base -> theirs). Both keep their work; a bin whose place was taken moves to a free one. */
export function merge(base, mine, theirs) {
  const same = (a, b) => JSON.stringify(a) === JSON.stringify(b), byId = boxes => new Map(boxes.flatMap(b => b.bins.map(x => [x.id, { ...x, box: b.n }]))), byNo = boxes => new Map(boxes.map(b => [b.n, b]));
  const both = (b, m, t) => Object.fromEntries([...new Set([...Object.keys(t), ...Object.keys(m)])].map(k => [k, same(m[k], b[k]) ? t[k] : m[k]]));   // field by field, mine wins
  const combine = (b, m, t) => [...new Set([...t.keys(), ...m.keys()])].flatMap(k => {
    if (!m.has(k)) return b.has(k) ? [] : [t.get(k)];
    if (!b.has(k)) return [t.has(k) ? { ...t.get(k), ...m.get(k) } : m.get(k)];
    return t.has(k) ? [both(b.get(k), m.get(k), t.get(k))] : same(m.get(k), b.get(k)) ? [] : [m.get(k)];
  });
  const named = boxes => new Map(boxes.map(b => [b.n, { n: b.n, name: b.name, place: b.place }]));
  const out = combine(named(base), named(mine), named(theirs)).map(b => ({ ...b, bins: [] }));
  const at = n => { let b = out.find(b => b.n === n); if (!b) out.push(b = { ...newBox(n), ...byNo(theirs).get(n), ...byNo(mine).get(n), bins: [] }); return b; };
  const put = (box, bin) => { if (canPlace(box, bin)) return box.bins.push(bin); };
  const homeless = combine(byId(base), byId(mine), byId(theirs)).filter(({ box, ...bin }) => !put(at(box), bin));
  for (const { box, ...bin } of homeless) {
    const spot = [at(box), ...out].flatMap(b => placesFor(b, bin).map(slot => [b, slot]))[0] ?? [at(Math.max(...out.map(b => b.n)) + 1), bin.slot];
    spot[0].bins.push({ ...bin, slot: spot[1] });
  }
  for (let n = 1; out.length < MIN_BOXES; n++) at(n);
  return out.sort((a, b) => a.n - b.n);
}

// ---- finding parts
const norm = s => s.toLowerCase().replace(/[”″"#,()]/g, " ").replace(/×/g, "x").replace(/(?<![\w.\/-])(\d)[- ](\d+)\/(\d+)(?!-?\d)/g, (_, a, b, c) => +a + b / c).replace(/(?<![\d/-])(\d+)\/(\d+)(?![-/\d])/g, (_, a, b) => +(a / b).toFixed(5)).replace(/\b(\d+)\.0+\b/g, "$1").replace(/(?<!\d)\.(\d)/g, "0.$1").split(/\s+|\/(?!\d+-)/).filter(w => w && w !== "x");
const words = s => [...new Set([...norm(s), ...s.toLowerCase().split(/[\s"”,()]+/)].filter(w => w && w !== "x"))];
const off1 = (a, b) => {   // one typo apart
  if (Math.abs(a.length - b.length) > 1) return false;
  let i = 0; while (i < a.length && a[i] === b[i]) i++;
  return a.slice(i + 1) === b.slice(i + 1) || a.slice(i) === b.slice(i + 1) || a.slice(i + 1) === b.slice(i);
};
const EXTRA = { bolt: "bolt screw fastener", bearing: "bearing", collar: "shaft collar", spacer: "spacer", plain: "", unsorted: "unsorted" };
const catalogText = (kind, spec) => kind === "bearing" ? BEARINGS[spec.bearing].name : kind === "collar" ? COLLARS[spec.collar].name : kind === "spacer" ? SPACERS[spec.spacer].name
  : kind === "bolt" ? { SOCKET: "socket head", BUTTON: "button head", FLAT: "flat head countersunk" }[spec.head] : "";
/** Parts matching every word, best first: [{ box, bin, item, score }]. */
export function findParts(boxes, query) {
  const want = norm(query);
  if (!want.length) return [];
  const hits = [];
  for (const box of boxes) for (const bin of box.bins) for (const item of bin.items) {
    const own = words(`${item.name} ${item.pn ?? ""}`), all = [...own, ...words(`${capacityOf(bin) ? labelOf(bin) : ""} ${item.category ?? ""} ${groupOf(bin)} ${item.note ?? ""} ${EXTRA[bin.kind] ?? ""} ${catalogText(bin.kind, bin.spec)}`)];
    let score = 0;
    for (const w of want) {
      const s = own.includes(w) ? 5 : all.includes(w) ? 4 : own.some(x => x.startsWith(w)) ? 3 : all.some(x => x.startsWith(w)) ? 2
        : w.length > 3 && all.some(x => x.includes(w)) ? 1.5 : w.length > 3 && !/\d/.test(w) && all.some(x => off1(x, w)) ? 1 : 0;
      if (!s) { score = 0; break; }
      score += s;
    }
    if (score) hits.push({ box, bin, item, score });
  }
  return hits.sort((a, b) => b.score - a.score || a.box.n - b.box.n || a.bin.slot.localeCompare(b.bin.slot));
}

// ---- for Onshape
/** The code the "DeWalt Box From App" feature reads: every bin of a box that is not printed yet. */
export function boxCode(box) {
  const bins = box.bins.filter(b => !b.made).map(b => {
    const plain = s => s.replace(/[^\x20-\x7e]/g, ""), o = { k: b.kind, c: b.slot, s: b.size, h: b.height, r: sideOf(b), n: plain(labelOf(b)).slice(0, 80) };
    if (b.kind === "bolt") Object.assign(o, { t: b.spec.thread, l: b.spec.length, e: b.spec.head }, b.layout && { f: b.layout });
    else if (b.kind === "spacer") o.p = b.spec.spacer;
    else if (b.kind === "bearing") o.p = b.spec.bearing;
    else if (b.kind === "collar") o.p = b.spec.collar;
    else if (b.kind === "unsorted") Object.assign(o, { k: "plain", x: 1, n: "NOT SORTED " + o.n, i: [] });
    else o.i = b.items.map(i => [plain(i.name).slice(0, 40), i.quarters ?? 4]);
    if (b.notch) o.d = 1;
    return o;
  });
  return JSON.stringify({ n: box.n, bins });
}
