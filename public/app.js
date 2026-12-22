import { BEARINGS, COLLARS, SPACERS } from "./catalog.js";
import { MIN_BOXES, MAX_BOXES, CELLS, KINDS, THREAD_NAMES, slotName, whereInBox, labelOf, capacityOf, parseList, recognize, makeBins, placeBins, placesFor, newBox, newId, freeCells, findParts, boxCode, checkData, sideOf, inches, groupOf, familyOf, countGroups, GROUP_NAMES, LAYOUTS, isSame, topUp, merge, moveBin, faceHandle, titleOf, contentsOf } from "./planner.js";
import { icon } from "./icons.js";

const $ = (s, el = document) => el.querySelector(s), view = $("#view"), q = $("#q");
const esc = s => String(s ?? "").replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
const options = (pairs, now) => pairs.map(([v, name]) => `<option value="${esc(v)}" ${String(v) === String(now) ? "selected" : ""}>${esc(name)}</option>`).join("");
const named = table => Object.entries(table).map(([k, v]) => [k, v.name]);
const plural = (n, word) => `${n} ${word}${n === 1 ? "" : /(x|ch)$/.test(word) ? "es" : "s"}`;

let data = { rev: 0, boxes: [], canEdit: false };
let picked = null;   // id of the bin open on the box page
let held = null;     // id of the bin picked up on the "Move bins" page
let draft = null;    // the list being imported: { mode: "import" or "buy", items, options }

// ---- loading and saving
async function load() {
  const r = await fetch("/api/boxes"), body = await r.json();
  if (!r.ok) throw new Error(body.error);
  data = body;
  document.body.classList.toggle("readonly", !data.canEdit);
}
let queue = Promise.resolve();
const tabs = new BroadcastChannel("dewalt-finder");
/** Save the boxes, one save after the other. change: the new boxes, or a function that makes them from the latest data (null: nothing to do).
 *  If another tab or device saved first, both changes are kept. */
function save(change, message, undo = true) {
  const base = data.boxes;
  return queue = queue.then(() => send(change, base, message, undo)).catch(e => { console.error(e); toast("Not saved. Reload this page and try again."); return false; });
}
async function send(change, base, message, undo) {
  for (let tries = 0; tries < 4; tries++) {
    const before = data.boxes, boxes = typeof change === "function" ? change() : before === base ? change : merge(base, change, before);
    if (!boxes) return false;
    const wrong = checkData({ boxes });
    if (wrong) { toast(wrong); return false; }
    let r, body;
    try {
      r = await fetch("/api/boxes", { method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ rev: data.rev, boxes }) });
      body = await r.json();
    } catch { toast("Not saved: no answer from the app. Check that it is still running and that you are online, then retry."); return false; }
    if (r.status === 409) { await load(); continue; }
    if (!r.ok) { toast("Not saved. " + body.error); return false; }
    data = { ...data, rev: body.rev, boxes };
    tabs.postMessage(body.rev);
    toast(message, undo && (() => save(() => merge(boxes, before, data.boxes), "Undone", false).then(render)));   // takes back this change only
    return true;
  }
  toast("Not saved: someone else keeps changing the boxes. Try again in a moment.");
  return false;
}
/** Show what another tab or device saved. */
async function refresh() {
  const rev = data.rev;
  try { await queue; await load(); } catch { return; }
  if (data.rev !== rev) render();
}
tabs.onmessage = refresh;
let toastTimer;
function toast(text, undo) {
  const t = $("#toast");
  t.textContent = text;
  if (undo) { const b = document.createElement("button"); b.textContent = "Undo"; b.onclick = () => { t.textContent = ""; undo(); }; t.append(b); }
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => t.textContent = "", 12000);
}
const copyBoxes = () => structuredClone(data.boxes);
const boxBy = (n, boxes = data.boxes) => boxes.find(b => b.n === +n);
/** Change one bin in a copy of the boxes and save it. */
async function changeBin(id, fn, message = "Saved") {
  const boxes = copyBoxes(), bin = boxes.flatMap(b => b.bins).find(b => b.id === id);
  if (bin && fn(bin) !== false) await save(boxes, message);
  render();
}

// ---- the picture of a box
function rect(slot, size) {   // percent of the 400 x 300 mm inside
  if (slot[0] === "C") return [slot === "C1" ? 0 : 72.5, 73.4, 27.5, 26.6];
  return [(slot[1] - 1) * 20, slot[0] === "A" ? 0 : 36.7, size === "LARGE" ? 40 : 20, 36.7];
}
/** A box from above, bins coloured by category. hits: bin ids to highlight. gray: no colours, so the hits stand out. With edit, every place is a button; with move, the buttons move bins. */
function map(box, { edit = false, move = false, hits = [], gray = false } = {}) {
  const cell = (slot, size, height, cls, inner, attrs) => {
    let [x, y, w, h] = rect(slot, size);
    if (height !== "FULL") { h /= 2; if (height === "BOTTOM") y += h; }
    const tag = edit || move ? "button" : "div";
    return `<${tag} class="cell ${cls}" style="left:${x + .6}%;top:${y + .8}%;width:${w - 1.2}%;height:${h - 1.6}%" ${edit ? attrs : move ? `data-act="grab" data-slot="${slot}"${attrs}` : ""}>${gray ? "" : inner}</${tag}>`;
  };
  const bins = box.bins.map(b => cell(b.slot, b.size, b.height, `full ${familyOf(groupOf(b))} ${b.height === "FULL" ? "" : "thin"} ${b.slot[0] === "C" ? "pocket" : ""} ${hits.includes(b.id) ? "hit" : ""}`,
    `${icon(groupOf(b))}${edit ? `<b>${slotName(b)}</b>` : ""}<span>${esc(labelOf(b))}</span>${level(b)}`,
    (move ? ` aria-label="${esc(`${labelOf(b)}, ${titleOf(box, data.boxes)} ${slotName(b)}`)}" title="${esc(labelOf(b))}"` : `data-act="pick"`) + ` data-id="${b.id}" aria-pressed="${hits.includes(b.id)}"`));
  const free = freeCells(box).map(c => cell(c, "SMALL", "FULL", "", edit ? `<b>${c}</b><span>${data.canEdit ? "+ Add" : ""}</span>` : move ? `<span>${c}</span>` : "",
    move ? ` aria-label="${esc(`Empty place ${c}, ${titleOf(box, data.boxes)}`)}"` : `data-act="add" data-slot="${c}" ${data.canEdit ? "" : "disabled"}`));
  return `<div class="map ${edit ? "" : "mini"} ${move ? "move" : ""} ${gray ? "gray" : ""}" ${gray ? 'aria-hidden="true"' : ""}>${bins.join("")}${free.join("")}<div class="handle" aria-hidden="true">${edit ? "Handle" : ""}</div></div>`;
}
/** How full a bin is, as a thin bar. */
function level(b) {
  const cap = capacityOf(b)?.count, have = b.items.reduce((s, i) => s + (i.qty ?? 0), 0);
  return cap && have ? `<i class="level" title="${have} of about ${cap}"><i style="width:${Math.min(100, have / cap * 100)}%"></i></i>` : "";
}
const chips = (bins, link) => [...countGroups(bins)].map(([g, n]) => `<${link ? `a href="#find/${encodeURIComponent(g)}"` : "span"} class="chip ${familyOf(g)}">${icon(g)}${esc(g)} <b>${n}</b></${link ? "a" : "span"}>`).join("");
const title = b => esc(titleOf(b, data.boxes));
const boxInfo = b => [b.name ? "" : contentsOf(b), b.place].filter(Boolean).map(esc).join(" · ");

// ---- pages
function pageBoxes() {
  const all = data.boxes.flatMap(b => b.bins), parts = all.flatMap(b => b.items).length;
  view.innerHTML = `
    <h1>${plural(data.boxes.length, "box")}</h1>
    <p class="soft">${parts ? `${plural(parts, "part")} in ${plural(all.length, "bin")}. Type in the search bar to find one, or pick a category.` : "Nothing stored yet."}${parts || !data.canEdit ? "" : ` <a href="#import">Import your parts list</a> and the app picks bins and places for everything, or open a box and add bins yourself.`}</p>
    ${parts ? `<div class="chips">${chips(all, true)}</div>` : ""}
    <div class="boxes big">${data.boxes.map(b => `<a class="tile" href="#box/${b.n}"><div class="row"><b>${title(b)}</b><span class="soft">${esc(b.place)}</span><small class="soft" style="margin-left:auto">${b.bins.length ? `${freeCells(b).length} of 12 free` : "Empty"}</small></div>${map(b)}<div class="chips">${chips(b.bins)}</div></a>`).join("")}</div>
    <div class="row edit" style="margin-top:22px">
      <button data-act="addbox" ${data.boxes.length >= MAX_BOXES ? "disabled" : ""}>Add a box</button>
      <button data-act="backup">Save a backup file</button>
      <input type="file" id="restore" accept=".json" hidden><button data-act="restore">Open a backup file</button>
      ${all.length || data.boxes.length > MIN_BOXES ? '<button class="danger" data-act="wipe">Delete all boxes</button>' : ""}
      <small class="soft">Holds ${MIN_BOXES} to ${MAX_BOXES} boxes.</small>
    </div>`;
}

/** Every box on one page, to drag bins between them. */
function pageArrange() {
  if (held && !data.boxes.some(b => b.bins.some(x => x.id === held))) held = null;
  view.innerHTML = `
    <h1>Move bins</h1>
    <p class="soft">Drag a bin to any place in any box. If something is there, the two swap. You can also click a bin, then click where it goes. Stacked thin bins move together.</p>
    <div class="boxes arrange">${data.boxes.map(b => `<section class="tile"><div class="row"><input class="name" data-name="${b.n}" value="${esc(b.name)}" maxlength="100" placeholder="Box ${b.n}" aria-label="Name of box ${b.n}"><a class="soft" href="#box/${b.n}">Open</a></div>
      <div data-n="${b.n}">${map(b, { move: true, hits: [held] })}</div><div class="soft"><small>${esc(contentsOf(b)) || "Empty"}</small></div></section>`).join("")}</div>`;
}

function pageFind(text) {
  const hits = findParts(data.boxes, text), boxes = new Set(hits.map(h => h.box.n));
  view.innerHTML = `
    <h1>${hits.length ? `${plural(hits.length, "match")} in ${boxes.size === 1 ? title(hits[0].box) : plural(boxes.size, "box")}` : "No match"}</h1>
    ${hits.length ? "" : `<p class="soft">Nothing called “${esc(text)}” is in the boxes. Try fewer words, or just the size.</p>`}
    <ul class="hits">${hits.slice(0, 60).map(({ box, bin, item }) => `<li><a href="#box/${box.n}/${bin.id}">${map(box, { hits: [bin.id], gray: true })}<div>
      <div class="spot">${title(box)}, ${slotName(bin)}</div>
      <div><b>${esc(item.name)}</b>${item.qty ? ` · ${item.qty} pcs` : ""}${item.pn ? ` · ${esc(item.pn)}` : ""}</div>
      <div class="soft">${[esc(box.place), whereInBox(bin), groupOf(bin), bin.made ? "" : "bin not printed yet"].filter(Boolean).join(" · ")}</div></div></a></li>`).join("")}</ul>
    ${hits.length > 60 ? `<p class="soft">Showing the best 60. Add a word to narrow it down.</p>` : ""}`;
}

/** Type and size pickers, shared by the bin editor and the import table. */
function specFields(kind, spec, label, category) {
  const s = (f, list, now) => `<select data-f="${f}" aria-label="${label} ${f}">${options(list, now)}</select>`;
  const kinds = s("kind", Object.entries({ bolt: "Bolt", spacer: "Hex spacer", bearing: "Bearing", collar: "Shaft collar", plain: "Other (plain bin)", unsorted: "Not sorted (red bin)" }), kind);
  if (kind === "unsorted") return kinds;
  if (kind === "plain") return kinds + s("category", [...new Set([...GROUP_NAMES, category || "Other parts"])].map(g => [g, g]), category || "Other parts");
  if (kind !== "bolt") return kinds + s(kind, named({ bearing: BEARINGS, collar: COLLARS, spacer: SPACERS }[kind]), spec[kind]);
  const metric = spec.thread[0] === "M";
  return kinds + s("thread", Object.entries(THREAD_NAMES), spec.thread)
    + `<input type="number" data-f="length" aria-label="${label} length" min="0" step="any" value="${metric ? Math.round(spec.length * 100) / 100 : inches(spec.length)}"><small>${metric ? "mm" : "in"} long</small>`
    + s("head", [["SOCKET", "Socket head"], ["BUTTON", "Button head"], ["FLAT", "Flat head"]], spec.head);
}
const START = { bolt: { thread: "N10_32", length: 12.7, head: "SOCKET" }, bearing: { bearing: "HEX_0500_OD1125" }, collar: { collar: "WCP_0799" }, spacer: { spacer: "HEX12_1_4" }, plain: {}, unsorted: {} };
/** Apply one picker's change to something with { kind, spec }. Returns false when the value makes no sense. */
function setSpec(target, field, value) {
  if (field === "kind") Object.assign(target, { kind: value, spec: { ...START[value] }, layout: undefined });
  else if (field === "category") for (const t of target.items ?? [target]) t.category = value;
  else if (field === "length") {
    const mm = +value * (target.spec.thread[0] === "M" ? 1 : 25.4);
    if (!(mm >= 2 && mm <= 150)) { toast("The length must be between 2 and 150 mm."); return false; }
    target.spec = { ...target.spec, length: mm };
  } else target.spec = { ...target.spec, [field]: value };
}

function pageBox(n, id) {
  const box = boxBy(n);
  if (!box) { view.innerHTML = `<h1>That box does not exist</h1><p><a href="#boxes">See all boxes</a></p>`; return; }
  const bin = box.bins.find(b => b.id === id), fewest = data.boxes.length <= MIN_BOXES;
  picked = bin?.id ?? null;
  view.innerHTML = `
    <div class="row end"><h1 style="margin-right:8px">${title(box)}</h1>
      ${data.canEdit ? `<label class="field">Name<input data-box="name" value="${esc(box.name)}" maxlength="100" placeholder="Box ${box.n}"></label>
      <label class="field">Where it is kept<input data-box="place" value="${esc(box.place)}" maxlength="100" placeholder="Shelf 2"></label>
      <button data-act="delbox" ${fewest ? "disabled" : ""}>Remove this box</button>
      ${fewest ? `<small class="soft">Keep at least ${MIN_BOXES} boxes.</small>` : ""}` : `<span class="soft">${boxInfo(box)}</span>`}</div>
    <div class="detail"><div>${map(box, { edit: true, hits: [picked] })}
      <p class="soft" style="margin-top:8px"><small>Seen from the handle side with the lid open. A is the back row by the hinge, B the row nearest you, and C1 and C2 sit beside the handle.</small></p></div>
      <section class="panel" aria-label="Bin">${bin ? (data.canEdit ? binEditor(box, bin) : binInfo(bin)) : `<b>Pick a place in the box</b><p class="soft" style="margin:4px 0 0">${data.canEdit ? "Click a bin to see or change it, or an empty place to add one." : "Tap a bin to see what is in it."}</p>`}</section></div>`;
}
const binInfo = bin => `<h1>${slotName(bin)}</h1><p class="soft">${whereInBox(bin)}</p>${bin.items.map(i => `<p><b>${esc(i.name)}</b><br>${[i.qty && `${i.qty} pcs`, i.pn, i.category, i.note].filter(Boolean).map(esc).join(" · ")}</p>`).join("")}`;
function binEditor(box, bin) {
  const cap = capacityOf(bin), have = bin.items.reduce((s, i) => s + (i.qty ?? 0), 0);
  const fits = change => placesFor(box, { ...bin, ...change }).includes(bin.slot);
  const sizes = [["SMALL", "Small"], ["LARGE", "Large (two places)"]].filter(([size]) => size === bin.size || fits({ size }));
  const heights = [["FULL", "Full height"], ["BOTTOM", "Thin, bottom half"], ["TOP", "Thin, top half"]].filter(([height]) => height === bin.height || fits({ height }));
  const alone = !box.bins.some(b => b.slot === bin.slot && b.id !== bin.id), half = bin.height === "BOTTOM" ? "TOP" : "BOTTOM";
  return `<h1>${slotName(bin)}</h1><p class="soft">${whereInBox(bin)}</p>
    <div class="row">${specFields(bin.kind, bin.spec, "Bin", groupOf(bin))}</div>
    <div class="row" style="margin-top:8px"><select data-f="size" aria-label="Bin size">${options(sizes, bin.size)}</select><select data-f="height" aria-label="Bin height">${options(heights, bin.height)}</select>
      ${bin.height !== "FULL" && alone ? `<button data-act="addhalf" data-half="${half}">Add the bin ${half === "TOP" ? "on top" : "underneath"}</button>` : ""}</div>
    ${cap ? `<div class="row" style="margin-top:8px">${bin.kind === "bolt" ? `<select data-f="layout" aria-label="Bolt layout">${options(Object.entries(LAYOUTS), bin.layout ?? "OPEN")}</select>` : ""}
      ${(bin.layout ?? "OPEN") === "OPEN" ? `<label class="tick"><input type="checkbox" data-f="notch" ${bin.notch ? "checked" : ""}> Notch for a thin divider</label>` : ""}</div>` : ""}
    ${bin.kind === "unsorted" ? '<p class="bad" style="margin-top:10px">Not sorted yet, so this prints as a blank red bin. Pick a type above to give it a proper one.</p>' : ""}
    ${cap ? `<p style="margin-top:10px">${cap.count ? `Holds about <b>${cap.count}</b>${have ? `, you have ${have}.` : "."}${have > cap.count ? ' Keep the rest in its packs, or pick a bigger bin.' : ""}` : `<span class="bad">This part does not fit this bin: ${cap.why}.</span>`}</p>` : ""}
    <div class="parts">${bin.items.map((it, i) => `<div class="part" data-i="${i}">
      <input data-item="name" value="${esc(it.name)}" maxlength="300" aria-label="Part name" placeholder="Part name"><input type="number" min="0" data-item="qty" value="${it.qty ?? ""}" aria-label="Quantity" placeholder="Qty"><button data-act="delitem" data-i="${i}" aria-label="Remove ${esc(it.name) || "part"}">✕</button>
      <div class="more"><input data-item="pn" value="${esc(it.pn)}" maxlength="300" aria-label="Part number" placeholder="Part number"><input data-item="note" value="${esc(it.note)}" maxlength="300" aria-label="Note" placeholder="Note">${bin.kind === "plain" && bin.size === "SMALL" ? `<select data-item="quarters" aria-label="Share of the bin">${options([[4, "Whole bin"], [3, "¾ of the bin"], [2, "½ of the bin"], [1, "¼ of the bin"]], it.quarters ?? 4)}</select>` : ""}</div></div>`).join("")}
      <div><button data-act="additem">Add a part</button></div></div>
    <div class="row end"><label class="field">Move to box<select data-f="box">${options(data.boxes.map(b => [b.n, titleOf(b, data.boxes)]), box.n)}</select></label>
      <label class="field">Place<select data-f="slot">${options(placesFor(box, bin).map(slot => [slot, slotName({ ...bin, slot })]), bin.slot)}</select></label></div>
    <div class="row" style="margin-top:14px"><label class="tick"><input type="checkbox" data-f="made" ${bin.made ? "checked" : ""}> Printed, or a cup I already have</label><button data-act="delbin" style="margin-left:auto">Remove bin</button></div>`;
}

// ---- importing a list
/** Where a list item already is, as "Box 2, A3". */
const stored = it => { for (const b of data.boxes) for (const x of b.bins) if (x.items.some(s => isSame(it, x, s))) return `${titleOf(b, data.boxes)}, ${slotName(x)}`; };
function draftPlan() {
  if (draft.mode === "import") for (const it of draft.items) {   // also when another tab stored it after this list was read
    const at = !it.found && stored(it);
    if (at) Object.assign(it, { found: true, use: false, why: `Already in ${at}, so it is not added again. Use Add purchases if this is new stock.` });
  }
  const items = draft.items.filter(i => i.use), top = draft.mode === "buy" ? topUp(data.boxes, items) : { boxes: data.boxes, added: [], left: items };
  const { bins, problems } = makeBins(top.left, draft.options);
  return { ...placeBins(top.boxes, bins, draft.options), bins: bins.flat(), problems, added: top.added };
}
function pageImport(mode) {
  if (draft && draft.mode !== mode) draft = null;
  const buy = mode === "buy";
  if (!draft) {
    view.innerHTML = `<h1>${buy ? "Add new purchases" : "Import a parts list"}</h1>
      ${buy ? `<p>Paste what you bought. Parts you already have are added to their bins. Anything new, or too much for its bin, gets a new bin.</p>` : ""}
      <p class="soft">Paste rows from Google Sheets or Excel, or open a CSV file. A name and a quantity are enough. Part number, category, size (like 20 x 10 x 5 mm) and notes are used too if your columns are called that. Parts the app can't name go in red bins for you to sort.</p>
      <div class="drop"><textarea id="paste" aria-label="Parts list" placeholder="Item, Qty&#10;#10-32 x 1/2&quot; SHCS, 400&#10;WCP-0783 bearing, 24&#10;Limit switches, 10"></textarea>
      <div class="row" style="margin-top:10px"><button class="main" data-act="read">Read the list</button><input type="file" id="listfile" accept=".csv,.tsv,.txt" hidden><button data-act="openlist">Open a CSV file</button><small class="soft">or drop the file here</small></div></div>`;
    return;
  }
  const plan = draftPlan(), o = draft.options, look = draft.items.filter(i => i.why).length, red = draft.items.filter(i => i.use && i.kind === "unsorted").length, changed = plan.boxes.filter(b => b.bins.some(x => x.isNew)), extra = plan.boxes.length - data.boxes.length;
  const total = b => b.items.reduce((s, i) => s + (i.qty ?? 0), 0), over = [...plan.bins, ...new Set(plan.added.map(a => a.bin))].filter(b => capacityOf(b) && total(b) > capacityOf(b).count);
  view.innerHTML = `<h1>Check the list</h1>
    <p class="soft">${plural(draft.items.length, "part")} read.${look ? ` ${look} ${look === 1 ? "is" : "are"} worth a look, at the top of the table.` : ""}${red ? ` <b class="bad">${red} not sorted, so ${red === 1 ? "it gets a red bin" : "they get red bins"}.</b>` : ""}</p>
    <div class="panel row end">
      <label class="field">Extra room for more parts<select data-o="spare">${options([[0, "None"], [10, "10%"], [25, "25%"], [50, "50%"], [100, "Double"]], o.spare)}</select></label>
      <label class="field">Places left empty in each box<select data-o="reserve">${options([0, 1, 2, 3, 4, 5, 6].map(n => [n, n]), o.reserve)}</select></label>
      <label class="tick"><input type="checkbox" data-o="thin" ${o.thin ? "checked" : ""}> Thin bins, two stacked in one place (bolts, spacers, and small bearings and collars)</label>
      <label class="tick"><input type="checkbox" data-o="together" ${o.together ? "checked" : ""}> Start each kind of part in its own box</label>
    </div>
    ${plan.added.length ? `<h2>Added to bins you have</h2><ul class="adds">${plan.added.map(a => `<li><b>+${a.qty}</b> ${esc(a.name)} <span class="soft">${title(boxBy(a.box))}, ${slotName(a.bin)}${capacityOf(a.bin) ? "" : ". Check that it still fits"}</span></li>`).join("")}</ul>` : ""}
    <h2>${plural(plan.bins.length, "new bin")} in ${plural(changed.length, "box")}${extra ? `, ${extra} of them new` : ""}</h2>
    ${plan.unplaced.length ? `<p class="bad">${plural(plan.unplaced.length, "bin")} did not fit in ${MAX_BOXES} boxes. Leave fewer empty places, use thin bins, or untick some parts.</p>` : ""}
    ${over.length ? `<details><summary>${plural(over.length, "part")} ${over.length === 1 ? "is" : "are"} more than one bin holds. Each still gets one bin, and the rest stays in its packs.</summary><ul class="adds">${over.map(b => `<li>${esc(labelOf(b))} <span class="soft">holds about ${capacityOf(b).count}, you have ${total(b)}</span></li>`).join("")}</ul></details>` : ""}
    ${plan.problems.map(p => `<p class="bad">${esc(p)}</p>`).join("")}
    <div class="row"><button class="main" data-act="place" ${(plan.bins.length || plan.added.length) && !plan.unplaced.length ? "" : "disabled"}>Put them in the boxes</button><button data-act="cancelimport">Cancel</button></div>
    <div class="boxes">${changed.map(b => `<div class="tile"><b>${title(b)}</b><div class="soft">${esc(contentsOf(b))}</div>${map(b, { hits: b.bins.filter(x => x.isNew).map(x => x.id) })}</div>`).join("")}</div>
    <h2>Parts</h2><div class="scroll"><table><thead><tr><th>Use</th><th>Part</th><th>Qty</th><th>Type</th></tr></thead><tbody>
    ${draft.items.map((it, i) => `<tr data-i="${i}" class="${it.kind === "unsorted" ? "red" : ""}"><td><input type="checkbox" data-f="use" aria-label="Use ${esc(it.name)}" ${it.use ? "checked" : ""}></td><td>${esc(it.name)}${it.pn || it.note ? `<br><small class="soft">${esc([it.pn, it.note].filter(Boolean).join(" · "))}</small>` : ""}${it.why ? `<br><small class="bad">${esc(it.why)}</small>` : ""}</td>
      <td><input type="number" min="0" data-f="qty" aria-label="Quantity of ${esc(it.name)}" value="${it.qty ?? ""}"></td><td><div class="row">${specFields(it.kind, it.spec, esc(it.name), it.category)}${it.kind === "plain" ? `<select data-f="quarters" aria-label="Space for ${esc(it.name)}">${options([[0, "Work out the space"], [1, "¼ small bin"], [2, "½ small bin"], [4, "1 small bin"], [8, "1 large bin"]], it.spec.quarters ?? 0)}</select>` : ""}</div></td></tr>`).join("")}</tbody></table></div>`;
}
function readList(text) {
  if (/^PK\x03\x04|\x00/.test(text)) return toast("That is an Excel file. Save it as CSV, or copy the cells and paste them here.");
  const items = parseList(text);
  if (!items.length) return toast("No parts found in that. It needs one part per row.");
  if (items.length > 1000) return toast(`That list has ${items.length} parts. Import at most 1000 at a time.`);
  const mode = location.hash === "#buy" ? "buy" : "import";
  const cut = s => (s ?? "").slice(0, 300);
  draft = { mode, options: { spare: 25, reserve: 2, thin: false, together: false }, items: items.map(i => {
    const r = recognize(i), at = mode === "buy" && stored({ ...i, ...r });
    return { ...i, name: cut(i.name), note: cut(i.note), pn: cut(i.pn), category: cut(r.category ?? i.category), kind: r.kind, spec: r.spec, size: r.size ?? i.size, use: true,
      why: at ? (i.qty == null ? "No quantity, so it adds one." : "") : r.note || (i.qty == null ? "No quantity, so it gets room for one." : "") };
  }) };
  draftPlan();   // marks what is stored already
  draft.items.sort((a, b) => (b.kind === "unsorted") - (a.kind === "unsorted") || !!b.why - !!a.why);
  pageImport(mode);
  scrollTo(0, 0);
}

// ---- bins to print
const FEATURE = { bolt: "DeWalt Fastener Bin", spacer: "DeWalt Spacer Bin", bearing: "DeWalt Bearing Bin", collar: "DeWalt Shaft Collar Bin", plain: "DeWalt Plain Bin", unsorted: "DeWalt Plain Bin" };
const settingsOf = b => [b.size === "LARGE" ? "Large" : "Small", { FULL: "full height", BOTTOM: "thin bottom", TOP: "thin top" }[b.height],
  b.kind === "unsorted" ? "red, no label strip" : b.kind === "plain" ? plural(b.items.length, "compartment") : b.kind === "bolt" ? labelOf(b) : { bearing: BEARINGS, collar: COLLARS, spacer: SPACERS }[b.kind][b.spec[b.kind]].name,
  sideOf(b) === "SHORT" ? "shelf along the short side" : "", b.layout && b.layout !== "OPEN" ? LAYOUTS[b.layout].toLowerCase() : "", b.notch ? "divider notch" : ""].filter(Boolean).join(", ");
function pagePrint() {
  const todo = data.boxes.filter(b => b.bins.some(x => !x.made)), left = todo.flatMap(b => b.bins).filter(b => !b.made).length;
  view.innerHTML = `<h1>${left ? `${plural(left, "bin")} to print` : "Nothing to print"}</h1>
    ${left ? `<p class="soft">To make a box's bins, copy its code. Then in Onshape add the <b>DeWalt Box From App</b> feature to a Part Studio and paste the code. It builds every bin listed below in its place, in gray, with unsorted parts in red. Tick “Show the parts in the bins” there to see them filled. Tick bins off as you print them.</p><button data-act="paper">Print this list</button>` : `<p class="soft">Every bin in your boxes is ticked off as printed.</p>`}
    ${todo.map(b => `<section class="panel" style="margin-top:16px"><div class="row"><b>${title(b)}</b><span class="soft">${b.name ? `Box ${b.n} in Onshape` : esc(contentsOf(b))}</span><button data-act="code" data-n="${b.n}" style="margin-left:auto">Copy Onshape code</button></div>
      <div class="scroll"><table><thead><tr><th>Place</th><th>Label</th><th>Onshape feature</th><th>Settings</th><th>Printed</th></tr></thead><tbody>${b.bins.filter(x => !x.made).sort((x, y) => x.slot.localeCompare(y.slot)).map(x => `<tr><td>${slotName(x)}</td><td>${esc(labelOf(x))}</td><td>${FEATURE[x.kind]}</td><td>${esc(settingsOf(x))}</td><td><input type="checkbox" data-made="${x.id}" aria-label="${slotName(x)} printed"></td></tr>`).join("")}</tbody></table></div></section>`).join("")}`;
}

// ---- which page to show
const asked = () => { try { return decodeURIComponent(location.hash.slice(6)); } catch { return ""; } };
let shown;   // the address of the page on screen
/** Draw the page. A field you are in keeps the cursor and what you typed. */
function render() {
  const el = document.activeElement, part = el.closest(".part"), f = ["item", "f", "box", "name"].find(k => el.dataset[k]);
  const mark = location.hash === shown && view.contains(el) && (el.id ? "#" + el.id : f && !el.closest("tr") && `${part ? `.part[data-i="${part.dataset.i}"] ` : ""}[data-${f}="${el.dataset[f]}"]`);
  const typed = mark && /^(text|number|textarea)$/.test(el.type) && el.value !== el.defaultValue ? el.value : null;
  draw();
  shown = location.hash;
  const now = mark && $(mark);
  if (!now) return;
  now.focus({ preventScroll: true });
  if (typed != null) { now.value = typed; now.dataset.kept = 1; }
}
document.addEventListener("focusout", e => { if (e.target.dataset?.kept && e.target.isConnected) e.target.dispatchEvent(new Event("change", { bubbles: true })); });   // the browser does not report text that we put back
function draw() {
  const [page, a, b] = location.hash.slice(1).split("/");
  document.querySelectorAll("nav a").forEach(l => l.hash === "#" + (page || "boxes") ? l.setAttribute("aria-current", "page") : l.removeAttribute("aria-current"));
  if (page === "find") pageFind(asked());
  else if (page === "box") pageBox(a, b);
  else if ((page === "import" || page === "buy") && data.canEdit) pageImport(page);
  else if (page === "print" && data.canEdit) pagePrint();
  else if (page === "arrange" && data.canEdit) pageArrange();
  else pageBoxes();
}
addEventListener("hashchange", () => { q.value = location.hash.startsWith("#find/") ? asked() : ""; render(); });
q.addEventListener("input", () => {
  const text = q.value.trim();
  history[location.hash.startsWith("#find/") ? "replaceState" : "pushState"](null, "", text ? "#find/" + encodeURIComponent(text) : "#boxes");
  render();
});
q.addEventListener("keydown", e => { if (e.key === "Enter") $(".hits a")?.focus(); });
addEventListener("keydown", e => { if (e.key === "/" && !/INPUT|TEXTAREA|SELECT/.test(e.target.tagName)) { e.preventDefault(); q.focus(); } });
addEventListener("focus", refresh);

// ---- buttons
function download(name, text) {
  const a = document.createElement("a");
  a.href = URL.createObjectURL(new Blob([text], { type: "application/json" })); a.download = name; a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 1000);
}
const here = () => +location.hash.split("/")[1];
async function addBin(props) {
  const boxes = copyBoxes(), bin = { id: newId(), kind: "plain", spec: {}, size: "SMALL", height: "FULL", side: "LONG", made: false, items: [{ name: "", qty: null }], ...props };
  boxBy(here(), boxes).bins.push(bin);
  if (!await save(boxes, `Bin added at ${slotName(bin)}`)) return;
  history.pushState(null, "", `#box/${here()}/${bin.id}`);
  render();
  $('[data-item="name"]').focus();
}

// ---- moving bins between boxes
/** The place under a point in a box picture, or null over the handle. */
function cellAt(el, x, y) {
  const r = el.getBoundingClientRect(), px = (x - r.left) / r.width * 100, py = (y - r.top) / r.height * 100;
  if (!(px >= 0 && px < 100 && py >= 0 && py < 100)) return null;
  return py < 73.4 ? (py < 36.7 ? "A" : "B") + (Math.floor(px / 20) + 1) : px < 27.5 ? "C1" : px > 72.5 ? "C2" : null;
}
/** The move that dropping a bin on a place makes. right: a large bin was picked up by its right half. */
function moveTo(id, n, cell, right) {
  const large = data.boxes.flatMap(b => b.bins).find(b => b.id === id)?.size === "LARGE", before = cell[0] + (cell[1] - 1);
  return moveBin(data.boxes, id, n, !large ? [cell] : right ? [before, cell] : [cell, before]);
}
async function drop(id, move) {
  held = null;
  if (!move) toast("There is no room for that bin there.");
  else {
    const now = move.box.bins.find(b => b.id === id);
    await save(move.boxes, `${move.swapped.length ? `Swapped with ${move.swapped.length === 1 ? labelOf(move.swapped[0]) : plural(move.swapped.length, "bin")}` : "Moved"}: ${titleOf(move.box, move.boxes)}, ${slotName(now)}`);
  }
  render();
  $(`.arrange [data-id="${id}"]`)?.focus({ preventScroll: true });
}
let drag = null, dragged = false;   // dragged: the click that ends a drag is not a click
addEventListener("pointerdown", e => {
  const el = e.target.closest?.(".move .full");
  dragged = false;
  if (!el || e.button || e.pointerType === "touch") return;   // a finger scrolls the page; tap a bin, then tap its new place
  const r = el.getBoundingClientRect(), large = r.width > 1.5 * el.parentNode.clientWidth / 5;
  drag = { id: el.dataset.id, el, x: e.clientX, y: e.clientY, dx: e.clientX - r.left, dy: e.clientY - r.top, right: large && e.clientX > r.left + r.width / 2 };
});
/** Show where the dragged bin would land. */
function aim() {
  const { x, y, ghost, mark } = drag;
  ghost.style.translate = `${x - drag.dx}px ${y - drag.dy}px`;
  const map = document.elementFromPoint(x, y)?.closest(".move"), n = +map?.parentNode.dataset.n, cell = map && cellAt(map, x, y), key = cell && n + cell;
  if (key !== drag.key) {
    Object.assign(drag, { key, n, cell }); drag.move = cell ? moveTo(drag.id, n, cell, drag.right) : null;
    mark.remove();
    if (cell) {
      const [l, t, w, h] = rect(drag.move?.slot ?? cell, drag.move?.box.bins.find(b => b.id === drag.id).size);
      mark.className = "mark" + (drag.move ? "" : " no"); mark.style.cssText = `left:${l}%;top:${t}%;width:${w}%;height:${h}%`;
      map.append(mark);
    }
  }
}
/** Scroll while a bin is held near the top or bottom edge. */
function scrollEdge() {
  if (!drag?.ghost) return;
  const edge = 60, by = drag.y < $("header").offsetHeight + edge ? -12 : drag.y > innerHeight - edge ? 12 : 0;
  if (by) { scrollBy(0, by); aim(); }
  requestAnimationFrame(scrollEdge);
}
function dragEnd() { drag?.ghost?.remove(); drag?.mark?.remove(); drag?.el.classList.remove("lifted"); document.body.classList.remove("dragging"); drag = null; }
addEventListener("pointermove", e => {
  if (!drag) return;
  if (!e.buttons) return dragEnd();   // let go outside the window
  const far = Math.hypot(e.clientX - drag.x, e.clientY - drag.y) > 5;
  if (!drag.ghost && !far) return;
  drag.x = e.clientX; drag.y = e.clientY;
  if (drag.ghost) return aim();
  dragged = true;
  const r = drag.el.getBoundingClientRect(), g = drag.ghost = document.createElement("div"), card = g.appendChild(drag.el.cloneNode(true));
  g.className = "map move ghost"; g.style.width = drag.el.parentNode.clientWidth + "px";   // as wide as the box, because the card's sizes follow it
  card.style.cssText = `width:${r.width}px;height:${r.height}px`;
  drag.mark = document.createElement("div");
  drag.el.classList.add("lifted"); document.body.classList.add("dragging"); document.body.append(g);
  aim();
  scrollEdge();
});
addEventListener("pointerup", () => { const d = drag; dragEnd(); setTimeout(() => dragged = false); if (d?.ghost && d.cell) drop(d.id, moveTo(d.id, d.n, d.cell, d.right)); });   // worked out again: another tab may have saved
addEventListener("pointercancel", dragEnd);
addEventListener("keydown", e => { if (e.key === "Escape" && (drag || held)) { dragEnd(); held = null; render(); } });

const actions = {
  grab(el) {
    if (dragged) return;
    const n = +el.closest("[data-n]").dataset.n, { id, slot } = el.dataset;
    if (held && held !== id) return drop(held, moveTo(held, n, slot));
    held = held || !id ? null : id;
    render();
    if (id) $(`.arrange [data-id="${id}"]`)?.focus({ preventScroll: true });
  },
  pick: el => { location.hash = `box/${here()}/${el.dataset.id}`; },
  add: el => addBin({ slot: el.dataset.slot }),
  addhalf: el => { const { slot, size } = boxBy(here()).bins.find(b => b.id === picked); addBin({ slot, size, height: el.dataset.half }); },
  async addbox() {
    const boxes = copyBoxes(); let n = 1;
    while (boxBy(n, boxes)) n++;
    boxes.push(newBox(n)); boxes.sort((a, b) => a.n - b.n);
    if (await save(boxes, `Box ${n} added`)) render();
  },
  async delbox() {
    const n = here(), box = boxBy(n);
    if (box.bins.length && !confirm(`Remove ${titleOf(box, data.boxes)} and the ${plural(box.bins.length, "bin")} in it? You can undo this right after.`)) return;
    if (await save(copyBoxes().filter(b => b.n !== n), `Box ${n} removed`)) location.hash = "boxes";
  },
  async delbin() {
    const boxes = copyBoxes(), box = boxBy(here(), boxes);
    box.bins = box.bins.filter(b => b.id !== picked);
    if (await save(boxes, "Bin removed")) location.hash = `box/${box.n}`;
  },
  additem: () => changeBin(picked, b => { b.items.push({ name: "", qty: null, quarters: 1 }); }, "Part added").then(() => [...document.querySelectorAll('[data-item="name"]')].at(-1)?.focus()),
  delitem: el => changeBin(picked, b => { b.items.splice(el.dataset.i, 1); }, "Part removed"),
  backup: () => download(`dewalt-finder-${new Date().toISOString().slice(0, 10)}.json`, JSON.stringify({ boxes: data.boxes }, null, 1)),
  async wipe() {
    if (!confirm(`Delete all ${data.boxes.length} boxes and the parts in them? You start again with ${MIN_BOXES} empty boxes. You can undo this right after.`)) return;
    if (await save(Array.from({ length: MIN_BOXES }, (_, i) => newBox(i + 1)), "All boxes deleted")) render();
  },
  restore: () => $("#restore").click(),
  read: () => readList($("#paste").value),
  openlist: () => $("#listfile").click(),
  cancelimport: () => { const { mode } = draft; draft = null; pageImport(mode); },
  async place(el) {
    el.disabled = true;
    const plan = draftPlan(), make = () => {
      const now = draftPlan();
      return (now.bins.length || now.added.length) && !now.unplaced.length ? now.boxes.map(b => ({ ...b, bins: b.bins.map(({ isNew, ...bin }) => bin) })) : null;
    };
    if (!await save(make, [plan.added.length && `${plural(plan.added.length, "bin")} topped up`, plan.bins.length && `${plural(plan.bins.length, "bin")} added`].filter(Boolean).join(", "))) return render();
    draft = null;
    location.hash = "boxes";
  },
  async code(el) {
    const text = boxCode(boxBy(el.dataset.n));
    try { await navigator.clipboard.writeText(text); toast(`Code for ${titleOf(boxBy(el.dataset.n), data.boxes)} copied. Paste it into DeWalt Box From App in Onshape.`); }
    catch { prompt("Copy this code:", text); }
  },
  paper: () => print(),
};
document.addEventListener("click", e => { const el = e.target.closest("[data-act]"); if (el) actions[el.dataset.act](el); });

// ---- changed fields
const whole = v => v === "" ? null : Math.max(0, Math.round(+v) || 0);
document.addEventListener("change", async e => {
  delete e.target.dataset.kept;
  const el = e.target, d = el.dataset, value = el.type === "checkbox" ? el.checked : el.value;
  if (el.type === "file") {
    const text = await el.files[0]?.text(); el.value = "";
    if (text === undefined) return;
    if (el.id === "listfile") return readList(text);
    let next; try { next = JSON.parse(text); } catch { next = null; }
    if (checkData(next)) return toast(checkData(next));
    if (await save(next.boxes, "Backup opened")) render();
  } else if (d.box) {
    const boxes = copyBoxes(); boxBy(here(), boxes)[d.box] = value.trim();
    if (await save(boxes, "Saved")) render();
  } else if (d.name) {
    const boxes = copyBoxes(); boxBy(d.name, boxes).name = value.trim();
    if (await save(boxes, "Saved")) render();
  } else if (d.made) changeBin(d.made, b => { b.made = true; }, "Ticked off as printed");
  else if (d.o) { draft.options[d.o] = el.type === "checkbox" ? value : +value; pageImport(draft.mode); $(`[data-o="${d.o}"]`).focus(); }
  else if (el.closest("tr[data-i]")) {
    const i = el.closest("tr").dataset.i, it = draft.items[i], y = scrollY;
    if (d.f === "use") it.use = value;
    else if (d.f === "qty") it.qty = whole(value);
    else if (d.f === "quarters") it.spec = { quarters: +value };
    else if (setSpec(it, d.f, value) !== false) it.why = "";
    pageImport(draft.mode); scrollTo(0, y);
    $(`tr[data-i="${i}"] [data-f="${d.f}"]`)?.focus({ preventScroll: true });   // keep the keyboard where it was
  } else if (d.item) changeBin(picked, b => { b.items[el.closest(".part").dataset.i][d.item] = d.item === "qty" ? whole(value) : d.item === "quarters" ? +value : value.trim(); });
  else if (d.f === "box") {   // the same place in the other box if it is free, else the first free one
    const boxes = copyBoxes(), from = boxBy(here(), boxes), to = boxBy(value, boxes), bin = from.bins.find(b => b.id === picked), free = placesFor(to, bin);
    if (!free.length) { toast(`${titleOf(to, boxes)} has no free place for this bin.`); return render(); }
    from.bins = from.bins.filter(b => b !== bin);
    if (!free.includes(bin.slot)) bin.slot = free[0];
    to.bins.push(Object.assign(bin, faceHandle(bin)));
    if (await save(boxes, `Moved to ${titleOf(to, boxes)}, ${slotName(bin)}`)) location.hash = `box/${value}/${bin.id}`;
  } else if (["made", "size", "height", "slot", "layout", "notch"].includes(d.f)) changeBin(picked, b => { b[d.f] = value; if (d.f === "slot") Object.assign(b, faceHandle(b)); });
  else if (d.f) changeBin(picked, b => setSpec(b, d.f, value));
});
for (const type of ["dragover", "dragleave", "drop"]) document.addEventListener(type, async e => {
  const zone = $(".drop");
  if (!zone || !e.dataTransfer.types.includes("Files")) return;
  e.preventDefault();
  zone.classList.toggle("over", type === "dragover");
  if (type === "drop") readList(await e.dataTransfer.files[0].text());
});

try { await load(); if (location.hash.startsWith("#find/")) q.value = asked(); render(); }
catch (e) { console.error(e); view.innerHTML = "<h1>Can't reach the app</h1><p>Start it again with “Start DeWalt Finder”, then reload this page.</p>"; }
