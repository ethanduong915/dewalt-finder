// How many parts a bin holds, and whether the part fits at all. Same math as the FeatureScripts, in mm.
// Every function returns { count } or { count: 0, why }.
import { CUPS, BEARINGS, COLLARS, THREADS, SPACERS } from "./catalog.js";

const IN = 25.4, K = 2 - Math.SQRT2, COS45 = Math.SQRT1_2;
const LIP = 1.2, FOOT = 2, STACK_GAP = 0.15, STACK_EASE = 0.2, WALL = 1.6, FLOOR = 2, TEXT_MARGIN = 2, MIN_CHANNEL = 14;
export const SPLIT = 24.2;   // height of the bottom half of a thin pair

/** Cup outline for a size (SMALL, LARGE) and height (FULL, BOTTOM, TOP). */
export function cupShape(size, height = "FULL", split = SPLIT) {
  const c = CUPS[size];
  const band = (c.cupWidth - c.bandWidth) / 2, body = (c.cupWidth - c.bodyTopWidth) / 2, base = (c.cupWidth - c.bodyBaseWidth) / 2;
  const insetAt = z => base + (body - base) * (z / (c.cupHeight - c.stepDepth));
  const cup = { length: c.cupLength, width: c.cupWidth, baseInset: base, baseCorner: c.bodyCorner, topInset: band, height: c.cupHeight, full: c.cupHeight };
  if (height === "BOTTOM") return { ...cup, height: split, topInset: insetAt(split) + LIP };
  if (height === "TOP") return { ...cup, height: c.cupHeight - split - STACK_EASE, baseInset: insetAt(split + STACK_EASE) + LIP + STACK_GAP, baseCorner: c.bodyCorner - K * (LIP + STACK_GAP) };
  return cup;
}

/** Inside of a hollow cup: len along the shelf, dep front to back, corner leg, and free height. */
export function cavity(size, height, side = "LONG") {
  const cup = cupShape(size, height), inset = 2 * (cup.baseInset + WALL), long = side === "LONG";
  return { len: (long ? cup.length : cup.width) - inset, dep: (long ? cup.width : cup.length) - inset, corner: cup.baseCorner - K * WALL, high: cup.height - FLOOR };
}

// ---- bearings and collars: standing in troughs
function troughs(alongRim, acrossRim, cup, D, strip, width) {
  const web = 0.125 * IN, side = 1.6, end = 1.6;
  const L = alongRim - 2 * cup.baseInset, W = acrossRim - 2 * cup.baseInset, pitch = D + web;
  const avail = W - side - strip + web, n = Math.max(0, Math.floor(avail / pitch));
  const corner = cup.baseCorner + end * Math.SQRT2;
  const front = side + Math.max(0, Math.min(avail - n * pitch, corner - end - side));
  let count = 0;
  for (let i = 0; i < n; i++) {
    const y = front + i * pitch, x = Math.max(end, corner - Math.min(y, W - y - D));
    count += Math.max(0, Math.floor((L - 2 * x - 0.5) / width));
  }
  return count;
}
function troughBin({ flange, bore, width, post }, size, height) {
  const cup = cupShape(size, height), D = flange + 0.005 * IN, P = flange + 0.04 * IN, p = bore - 0.015 * IN;
  let strip = 0.5 * IN;
  if (post) strip = Math.max(strip, (11 + p / 2) * COS45 + 1.6, (11 + P / 2) * COS45 + 1.2 - (cup.baseInset - cup.topInset));
  if (cup.height < D + FLOOR) return { count: 0, why: "too big for this bin height" };
  const count = Math.max(troughs(cup.length, cup.width, cup, D, strip, width), troughs(cup.width, cup.length, cup, D, strip, width));
  return count ? { count } : { count: 0, why: "no trough fits" };
}

// ---- bolts and spacers: neat layers in a hollow bin with a label shelf at the back
const clears = (s, x, y, w, h) => Math.min(s.xOff + x, s.len - s.xOff - x - w) + Math.min(y, s.dep - y - h) >= s.corner - 0.01;
function cells(s, x, y, w, h, nx, ny) {
  let n = nx * ny;
  for (let i = 0; i < nx; i++) {
    const xc = s.xOff + x + i * w;
    if (Math.min(xc, s.len - xc - w) >= s.corner) continue;
    for (let j = 0; j < ny; j++) if (!clears(s, x + i * w, y + j * h, w, h)) n--;
  }
  return n;
}
/** Neat layers. axis: undefined = mixed directions, "X" or "Y" = all that way, "SAME" = whichever one way holds more. */
function lying(s, d, len, axis) {
  if (axis === "SAME") return Math.max(lying(s, d, len, "X"), lying(s, d, len, "Y"));
  let count = 0;
  for (let z = FLOOR; z + d <= s.fill; z += d) {
    const top = z + d, low = s.top - s.drop, ridge = s.top - s.leg;
    const D = s.dep - (top <= low ? 0 : top >= ridge ? s.shelf : s.shelf - (ridge - top));
    let best = 0;
    const a = { nx: Math.floor(s.lin / len), ny: Math.floor(D / d) };
    if (axis !== "Y" && a.nx > 0 && a.ny > 0)
      best = cells(s, 0, 0, len, d, a.nx, a.ny) + (axis ? 0 : cells(s, a.nx * len, 0, d, len, Math.floor((s.lin - a.nx * len) / d), Math.floor(D / len)));
    const b = { nx: Math.floor(s.lin / d), ny: Math.floor(D / len) };
    if (axis !== "X" && b.nx > 0 && b.ny > 0)
      best = Math.max(best, cells(s, 0, 0, d, len, b.nx, b.ny) + (axis ? 0 : cells(s, 0, b.ny * len, len, d, Math.floor(s.lin / len), Math.floor((D - b.ny * len) / d))));
    if (best <= 0) break;
    count += best;
  }
  return count;
}
function standing(s, d, t) {
  const cols = Math.floor(s.lin / d);
  let count = 0;
  for (let k = 0; cols > 0 && (k + 1) * d <= s.dep; k++) {
    const gap = s.dep - (k + 1) * d, ceil = gap < s.shelf ? Math.min(s.fill, s.top - s.drop + gap) : s.fill;
    count += cells(s, 0, k * d, d, d, cols, 1) * Math.max(Math.floor((ceil - FLOOR) / t), 0);
  }
  return count;
}
function hollowBin(o, size, height, side, { layout = "OPEN", notch = false }) {
  const cup = cupShape(size, height), cav = cavity(size, height, side), H = cup.height;
  const headPocket = o.headD + 0.005 * IN, leg = 0.35 * IN * COS45, frac = Math.min(o.grooveFrac ?? 0.5, 0.5);
  const groove = frac * headPocket, cut = frac >= 0.5 ? headPocket : 2 * Math.sqrt(headPocket * groove - groove * groove);
  const headL = o.headH + 0.03 * IN;
  let shankL = o.length + 0.03 * IN;
  if (o.flat) shankL = Math.max(shankL - o.headH, 2);
  const band = o.insert ? Math.max(cut, o.insert + 4) : cut;
  const shelf = Math.max(leg + 2 * TEXT_MARGIN + band, 13);
  let endSlot = 2, endIns = 2;
  if (height === "BOTTOM") {
    endSlot = Math.max(2, cav.corner - TEXT_MARGIN - (band - cut) / 2);
    endIns = Math.max(2, cav.corner - TEXT_MARGIN - 4);
  }
  const need = 2 * endSlot + headL + shankL + (o.insert ? o.insert + 6 + endIns - endSlot : 0);
  if (need > cav.len) return o.insert ? hollowBin({ ...o, insert: 0 }, size, height, side, { layout, notch }) : { count: 0, why: "too long for the sample shelf" };   // Onshape leaves the insert hole out then
  if (shelf > cav.dep - 15) return { count: 0, why: "shelf too wide" };
  const off = height === "BOTTOM" ? Math.max(0.5, headPocket - groove + 0.2) : 0.5;
  if (H < off + Math.max(leg + 3, groove + 1) + FLOOR) return { count: 0, why: "too thick for this bin height" };
  const s = { ...cav, lin: cav.len, xOff: 0, fill: H, top: H - off, leg, shelf, drop: shelf + leg };
  const len = o.flat ? o.length : o.length + o.headH;
  const pack = q => o.stand ? Math.max(lying(q, o.headD, len), standing(q, o.headD, len)) : lying(q, o.headD, len, layout === "FIT" ? "X" : "SAME");
  const whole = pack(s), rail = 0.8 + 1.2;
  if (!whole) return { count: 0, why: "too big for this bin" };
  if (layout === "DIVIDERS") {   // channels front to back, narrower than a bolt is long
    const n = Math.max(1, Math.min(Math.ceil((s.lin + WALL) / (Math.max(MIN_CHANNEL, 0.85 * len) + WALL)), Math.floor((s.lin + WALL) / (MIN_CHANNEL + WALL))));
    const w = (s.lin - (n - 1) * WALL) / n;
    let count = 0;
    for (let i = 0; i < n; i++) count += lying({ ...s, lin: w, xOff: i * (w + WALL) }, o.headD, len, "Y");
    return count ? { count } : { count: 0, why: "too long or too thick for channels" };
  }
  if (!notch || layout === "FIT") return { count: whole };
  const half = { ...s, lin: s.lin / 2 - rail }, near = pack(half);   // the divider notch at the halfway point
  return { count: near ? near + pack({ ...half, xOff: s.lin / 2 + rail }) : whole };
}

/** Sizes of a bolt from the thread table; length in mm. */
export function boltSizes(spec) {
  const t = THREADS[spec.thread], u = t.metric ? 1 : IN, h = { BUTTON: "button", FLAT: "flat" }[spec.head] ?? "socket";
  return { headD: t[h + "D"] * u, headH: t[h + "H"] * u, insert: t.insertHole * u, length: spec.length, flat: h === "flat" };
}

/** kind: bolt, spacer, bearing, collar. spec: what the part is. side: which side a hollow bin's shelf runs along.
 * options: { layout: OPEN, FIT or DIVIDERS for bolts, notch: true with the halfway divider notch }. */
export function holds(kind, spec, size, height = "FULL", side = "LONG", options = {}) {
  if (kind === "bearing") {
    const b = BEARINGS[spec.bearing];
    return troughBin({ flange: b.flange * IN, bore: b.bore * IN, width: b.width * IN, post: true }, size, height);
  }
  if (kind === "collar") {
    const c = COLLARS[spec.collar];
    return troughBin({ flange: c.trough * IN, bore: c.bore * IN, width: c.width * IN, post: c.post }, size, height);
  }
  if (kind === "bolt") return hollowBin(boltSizes(spec), size, height, side, options);
  if (kind === "spacer") {
    const s = SPACERS[spec.spacer], od = (s.half ? 0.768 : 0.625) * IN, g = od + 0.005 * IN, leg = 0.35 * IN * COS45;
    const wMax = CUPS[size].cupHeight - 10 - 2 * leg - 4 - 0.2;
    const grooveFrac = wMax < g ? (wMax > 2 ? (g - Math.sqrt(g * g - wMax * wMax)) / 2 / g : 0.05) : 0.5;
    return hollowBin({ headD: od, headH: 0, length: s.len * IN, grooveFrac, stand: true }, size, height, side, { notch: options.notch });
  }
  throw new Error("No capacity rule for " + kind);
}
