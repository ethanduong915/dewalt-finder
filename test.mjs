// node test.mjs   Checks the capacity math against counts Onshape reported, then the list import and the layout.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { holds } from "./public/capacity.js";
import { parseList, recognize, makeBins, placeBins, newBox, findParts, cellsOf, slotName, CELLS, boxCode, canPlace, capacityOf, labelOf, checkData, moveBin, titleOf, categorize, topUp, groupOf, merge } from "./public/planner.js";

const bolt = (thread, inches, head = "SOCKET") => ({ thread, length: inches * 25.4, head });
for (const [kind, spec, size, height, count, side, options = { notch: true }] of [   // the older spacer counts were taken with the notch
  ["bearing", { bearing: "HEX_0500_OD1125" }, "SMALL", "FULL", 16], ["bearing", { bearing: "HEX_0500_OD1125" }, "LARGE", "FULL", 46],
  ["bearing", { bearing: "HEX_0500_OD1125" }, "SMALL", "BOTTOM", 0],
  ["bearing", { bearing: "ROUND_0250_OD0625" }, "SMALL", "BOTTOM", 54], ["bearing", { bearing: "ROUND_0250_OD0625" }, "LARGE", "BOTTOM", 117],
  ["collar", { collar: "REV_21_1912" }, "SMALL", "FULL", 8], ["collar", { collar: "REV_21_1912" }, "LARGE", "FULL", 20],
  ["collar", { collar: "WCP_0795" }, "SMALL", "BOTTOM", 42], ["collar", { collar: "WCP_0795" }, "LARGE", "BOTTOM", 91],
  ["bolt", bolt("N10_32", 1), "LARGE", "FULL", 215, "LONG", { layout: "FIT" }], ["bolt", bolt("Q_20", 1.5, "BUTTON"), "LARGE", "FULL", 62, "LONG", { layout: "DIVIDERS" }],
  ["bolt", bolt("N10_32", .75), "SMALL", "FULL", 126, "SHORT", {}], ["bolt", bolt("Q_20", 1, "FLAT"), "SMALL", "FULL", 19, "LONG", { layout: "DIVIDERS" }],
  ["bolt", bolt("N10_32", 1), "SMALL", "FULL", 96, "SHORT", { notch: true }], ["bolt", bolt("M5", 1), "SMALL", "BOTTOM", 31, "LONG", {}],
  ["spacer", { spacer: "HEX12_1_4" }, "SMALL", "FULL", 75, "SHORT", {}], ["bearing", { bearing: "ROUND_0250_OD0625" }, "SMALL", "FULL", 55],
  ["spacer", { spacer: "HEX12_1_32" }, "SMALL", "BOTTOM", 222], ["spacer", { spacer: "HEX12_1_16" }, "LARGE", "BOTTOM", 265], ["spacer", { spacer: "HEX12_1_8" }, "SMALL", "BOTTOM", 54],
  ["spacer", { spacer: "HEX12_1_4" }, "LARGE", "BOTTOM", 63], ["spacer", { spacer: "HEX12_1_2" }, "SMALL", "BOTTOM", 11], ["spacer", { spacer: "HEX12_1" }, "LARGE", "BOTTOM", 14],
  ["spacer", { spacer: "HEX12_2" }, "SMALL", "BOTTOM", 1], ["spacer", { spacer: "HEX38_1_32" }, "LARGE", "BOTTOM", 853], ["spacer", { spacer: "HEX38_1_16" }, "SMALL", "BOTTOM", 157],
  ["spacer", { spacer: "HEX38_1_8" }, "LARGE", "BOTTOM", 186], ["spacer", { spacer: "HEX38_1_4" }, "SMALL", "BOTTOM", 38], ["spacer", { spacer: "HEX38_2" }, "LARGE", "BOTTOM", 9],
]) {
  const got = holds(kind, spec, size, height, side, options).count;
  if (got !== count) console.log("MISMATCH", kind, JSON.stringify(spec), size, height, "got", got, "Onshape", count);
  process.exitCode ||= got === count ? 0 : 1;
}
console.log("capacity checked");

// ---- reading lists
const kinds = text => parseList(text).map(i => { const r = recognize(i); return [i.qty, r.kind, Object.values(r.spec).join(" ")].join("|"); });
assert.deepEqual(kinds('#10-32 x 1/2" SHCS, 200\n1/4-20 x 1-1/4 button head,50\nM4x0.7 x 12mm flat,30\n#8-32 nut,90'),
  ["200|bolt|N10_32 12.7 SOCKET", "50|bolt|Q_20 31.75 BUTTON", "30|bolt|M4 12 FLAT", "90|plain|0"]);
assert.deepEqual(kinds("25x CAN connectors\nZip ties x 200\nRivets qty: 40"), ["25|plain|0", "200|plain|0", "40|plain|0"]);
assert.deepEqual(kinds('1/2" 10-32 SHCS,10\n10-32x0.5,5\nM3-0.5 x 10mm,7\n1/2 round collar 1.0 OD,3'), ["10|bolt|N10_32 12.7 SOCKET", "5|bolt|N10_32 12.7 SOCKET", "7|bolt|M3 10 SOCKET", "3|collar|WCP_0798"]);
for (const [name, want, given] of [["#10-32 nylock nut", "Nuts"], ["1/4-20 heat set insert", "Threaded inserts"], ["3/16 Blind Rivet", "Rivets"], ["1/4-20 rivet nut", "Threaded inserts"], ["10-32 x 1 PHCS", "Pan head bolts", "Bolts"], ["Flat head screwdriver", "Tools"], ["REV Spark Max motor controller", "Electronics"], ["NEO 550", "Motors & servos"], ["NEO motor", "Motors & servos"], ["CANcoder", "Sensors"],
  ["CAN wire connectors", "Connectors & wire"], ["Zip ties 8 in", "Tape, glue & ties"], ["18T 20DP pinion gear", "Gears"], ["#25 chain master link", "Sprockets & chain"], ["1/2 hex shaft", "Shafts & collars"], ["#8 x 1-1/4 wood screw", "Other bolts"],
  ["Widget", "Sensors", "sensors"], ["Widget", "", "Hardware"], ["Widget", "Swerve", "Swerve"], ["Blue thing", ""], ["air tank", "Pneumatics"], ["Limit switch", "Wheels", "Wheels"]])
  assert.equal(categorize(name, given), want, name);
assert.equal(recognize({ name: "Blue thing" }).kind, "unsorted");
assert.deepEqual(parseList("Item,Qty\nElectrical:,\nWidget,4\nGears,\nThing,2\nZip ties,5").map(i => [i.name, i.category]), [["Widget", "Electrical"], ["Thing", "Gears"], ["Zip ties", "Gears"]]);
assert.deepEqual(kinds("Name\tQty\nFR6ZZ bearing\t12\n3/8 rounded hex bearing 0.875 OD\t8\nWCP-0958\t60\n3/8 hex spacer 1/2\t5"),
  ["12|bearing|ROUND_0375_OD0875", "8|bearing|ROUNDED_HEX_0403_OD0875", "60|spacer|HEX38_1_4", "5|spacer|HEX38_1_2"]);
assert.equal(recognize({ name: "bearing 1/2 hex" }).spec.bearing, "HEX_0500_OD1125");
assert.match(recognize({ name: "1/2 bearing" }).note, /^Could be \d+ different bearings/);
assert.match(recognize({ name: "#10-32 SHCS" }).note, /length not found/);
// names as a shop writes them
assert.deepEqual(parseList('#10-32 x 1.000" L SHCS (Steel, Black Oxide) (50-Pack)\t4\nStock Bundle* Qty: 2 is Backordered\t2').map(i => [i.name, i.qty, i.note]),
  [['#10-32 x 1.000" L SHCS (Steel, Black Oxide) (50-Pack)', 200, "4 packs of 50"], ["Stock Bundle", 2, "was back-ordered"]]);
for (const [name, want] of [['#10-32 x 1.000" L SHCS (Steel, Black Oxide) (50-Pack)', "bolt N10_32 25.4 SOCKET"], ['#10-32 x .500" L PHCS Heavy Duty (10-Pack)', "Pan head bolts"], ['0.625" OD Cam Follower (#10-32) (2-Pack)', "Bearings"],
  ['13.75mm (1/2" Rounded Hex) ID x 1.125" OD x 0.313" WD (Flanged Bearing)', "bearing ROUNDED_HEX_0541_OD1125"], ['0.500" ID x 0.875" OD x 0.281" WD (Radial Bearing)', "bearing ROUND_0500_OD0875"], ['.505" OD x .159" ID Rounded Hex Stock (Oversized 1/2" Hex, 6")', "Shafts & collars"],
  ['.062" WD x #10 ID x .35" OD Battery Locking Washer (20-Pack)', "Washers"], ['2.5" OD x 2.375" ID x 0.0625" Aluminum Round Tube Stock (47")', "Brackets & plates"], ['1/2" Hex Clamping Shaft Collar', "Shafts & collars"], ["Vibra-TITE ThreadLocker VC-3", "Tape, glue & ties"]]) {
  const r = recognize({ name }); assert.equal(r.kind === "plain" ? r.category : [r.kind, ...Object.values(r.spec)].join(" "), want, name);
}
assert.deepEqual(recognize({ name: '.062" WD x #10 ID x .35" OD Battery Locking Washer' }).size.map(Math.round), [9, 9, 2]);
assert.match(makeBins([{ name: "tube", qty: 2, ...recognize({ name: '2.5" OD Aluminum Round Tube Stock (47")' }) }]).problems[0], /too long/);
assert.deepEqual(parseList('Part,Qty\n"Bolt, long",1"\n1/2" hex shaft,"1,200"').map(r => [r.name, r.qty]), [["Bolt, long", 1], ['1/2" hex shaft', 1200]]);

// ---- layout: nothing overlaps, the spare room and the empty places are kept, everything lands somewhere
const items = parseList(readFileSync(new URL("sample-list.csv", import.meta.url), "utf8")).map(i => ({ ...i, ...recognize(i) }));
assert.equal(items.length, 16);
assert.deepEqual(items.filter(i => i.kind === "plain").map(i => i.name), ["#10-32 nylock nut", "Anderson PP45 contacts", "CAN wire connectors", "Zip ties 8 in", "Limit switches", "CANcoder"]);
for (const thin of [false, true]) for (const reserve of [0, 2, 5]) for (const copies of [1, 6]) {
  const list = Array.from({ length: copies }, () => items).flat();
  const { bins, problems } = makeBins(list, { spare: 30, thin });
  assert.equal(problems.length, copies, "only the 200 mm zip ties do not fit");
  const known = bins.flat().filter(b => b.kind !== "plain");
  assert.equal(new Set(known.map(b => labelOf(b))).size, known.length, "one bin per part, also when a list names it twice");
  for (const b of known) assert.ok(capacityOf(b).count > 0, labelOf(b));
  // thin: every bin that can be is, but for short bolts with many pieces and one odd bin per size without a partner
  const canThin = b => !(b.kind === "bolt" && b.spec.length < 25.5) && ["BOTTOM", "TOP"].every(h => holds(b.kind, b.spec, "LARGE", h).count);
  const whole = known.filter(b => b.height === "FULL" && canThin(b)).map(b => b.size);
  if (thin) assert.equal(new Set(whole).size, whole.length, whole.join()); else assert.ok(known.every(b => b.height === "FULL"));
  const { boxes, unplaced } = placeBins([1, 2, 3, 4, 5].map(newBox), bins, { reserve });
  assert.equal(unplaced.length, 0);
  assert.equal(boxes.flatMap(b => b.bins).length, bins.flat().length);
  assert.equal(checkData({ boxes }), "");
  for (const box of boxes) {
    const full = box.bins.filter(b => b.height !== "TOP").flatMap(cellsOf);
    assert.equal(new Set(full).size, full.length, "two bins in one place");
    assert.ok(full.every(c => CELLS.includes(c)) && full.length <= 12 - reserve);
    for (const t of box.bins.filter(b => b.height === "TOP")) assert.ok(box.bins.some(b => b.height === "BOTTOM" && b.slot === t.slot && b.size === t.size));
    for (const b of box.bins) if (b.kind === "plain") assert.ok(b.items.reduce((s, i) => s + i.quarters, 0) <= (b.size === "LARGE" ? 8 : 4));
    JSON.parse(boxCode(box));
  }
}
// grouped by type, not length, and C1 and C2 are used before the last places in the rows
{
  const list = [.25, .5, .75, 1, 1.5].flatMap(l => ["SHCS", "BHCS"].map(h => ({ name: `#10-32 x ${l} ${h}`, qty: 20 }))).concat({ name: "Rivet A", qty: 900, size: [12, 5, 5] }, { name: "Rivet B", qty: 900, size: [12, 5, 5] }).map(i => ({ ...i, ...recognize(i) }));
  const { boxes } = placeBins([1, 2, 3, 4, 5].map(newBox), makeBins(list).bins), types = boxes.flatMap(b => b.bins).map(b => groupOf(b));
  assert.deepEqual([...new Set(types)], ["Socket head bolts", "Button head bolts", "Rivets"]);
  assert.equal(types.join().match(/Socket head bolts(?!,Socket)/g).length, 1, "each type in one run");
  for (const b of boxes) if (b.bins.filter(x => x.size === "SMALL").length > 1) assert.deepEqual(b.bins.filter(x => x.slot[0] === "C").map(x => x.slot), ["C1", "C2"]);
  assert.ok(boxes.flatMap(b => b.bins).every(b => b.kind !== "bolt" || b.side === (b.slot[0] === "C" ? "LONG" : "SHORT")), "labels face the handle");
  assert.ok(boxes.every(b => b.name === ""));
}
// every part is kept, to the last piece
const total = list => list.reduce((s, i) => s + i.qty, 0), kept = makeBins(items).bins.flat().flatMap(b => b.items);
assert.equal(total(kept), total(items) - 200);
// a list too big for 30 boxes is reported, not dropped
const huge = makeBins(Array.from({ length: 500 }, (_, i) => ({ name: "CANcoder " + i, qty: 6, kind: "plain", spec: { quarters: 4 } }))).bins;
const most = placeBins([newBox(1)], huge, { reserve: 0 });
assert.equal(most.boxes.length, 30);
assert.equal(most.unplaced.length, 500 - 360);

// ---- finding
const { boxes } = placeBins([1, 2, 3, 4, 5].map(newBox), makeBins(items).bins);
const first = q => findParts(boxes, q)[0]?.item.name;
assert.equal(first("10-32 1/2"), '#10-32 x 1/2" socket head');
assert.equal(first("10-32 0.5"), '#10-32 x 1/2" socket head');
assert.equal(first("1/4-20"), '1/4-20 x 3/4" SHCS');
assert.equal(first("WCP-0783"), '1/2" hex bearing 1.125" OD');
assert.equal(first("cancodr"), "CANcoder");
assert.equal(first("nylock"), "#10-32 nylock nut");
assert.equal(first("banana"), undefined);
assert.ok(findParts(boxes, "screw").length >= 6);
assert.equal(slotName({ slot: "A1", size: "LARGE", height: "TOP" }), "A1–A2 top");
const bin = (slot, size = "SMALL", height = "FULL") => ({ id: slot + height, kind: "plain", spec: {}, size, height, side: "LONG", made: false, slot, items: [] });
for (const [slot, ok] of [["A5", false], ["C1", false], ["B4", true]]) assert.equal(canPlace(newBox(1), bin(slot, "LARGE")), ok);
const one = { ...newBox(1), bins: [bin("A2", "SMALL", "BOTTOM")] };
assert.ok(canPlace(one, bin("A2", "SMALL", "TOP")) && !canPlace(one, bin("A2")) && !canPlace(one, bin("A1", "LARGE", "TOP")));
for (const bad of [null, {}, { boxes: [] }, { boxes: [newBox(1), newBox(1)] }, { boxes: [{ ...newBox(1), bins: [bin("A1", "LARGE"), bin("A2")] }] }, { boxes: [{ ...newBox(1), bins: [{ ...bin("A1"), kind: "toString" }] }] }])
  assert.notEqual(checkData(bad), "");

// ---- dragging bins between boxes
{
  const S = (id, slot, more) => ({ ...bin(slot), id, ...more }), L = { size: "LARGE" }, at = m => m.boxes.map(b => b.bins.map(x => x.id + x.slot + x.height[0]).sort().join(" "));
  const rows = [..."AB"].flatMap(r => [1, 2, 3, 4, 5].map(i => r + i)), filled = (n, p) => ({ ...newBox(n), bins: [...rows, "C1", "C2"].map(c => S(p + c.toLowerCase(), c)) });
  const bs = [{ ...newBox(1), bins: [S("big", "A1", L), S("s", "A3")] }, filled(2, "f")], whole = bs.flatMap(b => b.bins).length;
  for (const [id, n, slots] of [["s", 2, ["C1"]], ["big", 2, ["B4", "B3"]], ["big", 2, ["B5", "B4"]], ["fa1", 1, ["A2"]], ["big", 1, ["B1"]], ["s", 1, ["A1"]], ["big", 1, ["A2", "A1"]]]) {
    const m = moveBin(bs, id, n, slots);
    assert.equal(checkData({ boxes: m.boxes }), "", id); assert.equal(m.boxes.flatMap(b => b.bins).length, whole, "nothing lost");
    assert.equal(m.box.bins.find(b => b.id === id).slot, m.slot);
  }
  assert.equal(at(moveBin(bs, "s", 2, ["C1"]))[0], "bigA1F fc1A3F", "a full box swaps");
  assert.equal(at(moveBin(bs, "big", 2, ["B4", "B3"]))[0], "fb4A1F fb5A2F sA3F", "two small ones for a large one");
  assert.equal(moveBin(bs, "big", 2, ["C1"]), null, "no large bin beside the handle");
  assert.equal(moveBin([filled(1, "f"), { ...newBox(2), bins: [S("big", "A1", L), ...["A3", "A4", "A5", "B1", "B2", "B3", "B4", "B5", "C1", "C2"].map(c => S("g" + c, c))] }], "fc1", 2, ["A1"]), null, "no room for the large one");
  const pair = [{ ...newBox(1), bins: [S("lo", "A1", { height: "BOTTOM" }), S("hi", "A1", { height: "TOP" })] }, newBox(2)];
  assert.equal(at(moveBin(pair, "hi", 2, ["B2"]))[1], "hiB2T loB2B", "a stack moves together");
  assert.deepEqual([{ n: 1, name: "" }, { n: 2, name: "Rivets" }, { n: 3, name: "Nuts" }, { n: 4, name: "Nuts" }].map((b, _, all) => titleOf(b, all)), ["Box 1", "Rivets", "Nuts (box 3)", "Nuts (box 4)"]);
}

// ---- unsorted parts and purchases
const pick = (text, thin) => makeBins(parseList(text).map(i => ({ ...i, ...recognize(i) })), { thin }).bins.map(u => u.map(b => `${b.size} ${b.height} ${b.items.map(i => i.qty).join("+")}`).join(" / "));
assert.deepEqual(pick('#10-32 x 2.25 BHCS (50-Pack),5\n#10-32 x .75 BHCS (50-Pack),8\n#10-32 x 3/4 button head,20'), ["SMALL FULL 400+20", "LARGE FULL 250"]);
assert.deepEqual(pick('#10-32 x 2.25 BHCS (50-Pack),5\n#10-32 x .75 BHCS (50-Pack),8\n#10-32 x 3/4 button head,20', true), ["SMALL FULL 400+20", "LARGE FULL 250"], "a bolt up to 1 inch takes one place, however many there are");
assert.deepEqual(pick("#10-32 x .5 SHCS,20\n#10-32 x .75 SHCS,20", true), ["SMALL BOTTOM 20 / SMALL TOP 20"], "a few short bolts still get thin bins");
const odd = makeBins([{ name: "Blue thing", qty: 3, ...recognize({ name: "Blue thing" }) }, { name: "Red thing", qty: 3, ...recognize({ name: "Red thing" }) }]).bins.flat();
assert.deepEqual(odd.map(b => [b.kind, b.items.length]), [["unsorted", 1], ["unsorted", 1]], "unsorted parts never share a bin");
assert.deepEqual(JSON.parse(boxCode({ ...newBox(2), bins: [{ ...odd[0], slot: "A1" }] })).bins[0], { k: "plain", c: "A1", s: "SMALL", h: "FULL", r: "LONG", n: "NOT SORTED Blue thing", i: [], x: 1 });
const buy = text => parseList(text).map(i => ({ ...i, ...recognize(i) })), sum = bs => bs.flatMap(b => b.bins).flatMap(b => b.items).reduce((s, i) => s + (i.qty ?? 0), 0);
const top = topUp(boxes, buy('10-32 x .5 SHCS, 50\nWCP-0799 collar, 100\nCANcoder, 2\nBlue thing, 9'));
assert.equal(sum(top.boxes) - sum(boxes), 50 + 100 + 2, "everything bought is counted");
assert.deepEqual(top.left.map(i => [i.name, i.qty]), [["Blue thing", 9]], "more than a bin holds does not make a second bin");
for (const bad of [{ thread: "toString", length: 25, head: "SOCKET" }, { thread: "M5", length: "25", head: "SOCKET" }, { thread: ["M5"], length: 25, head: "SOCKET" }])
  assert.match(checkData({ boxes: [{ ...newBox(1), bins: [{ id: "a", kind: "bolt", spec: bad, size: "SMALL", height: "FULL", side: "LONG", slot: "A1", items: [] }] }] }), /damaged/);
const pan = [{ ...newBox(1), bins: [{ id: "p", kind: "bolt", spec: { thread: "N10_32", length: 25.4, head: "SOCKET" }, size: "SMALL", height: "FULL", side: "LONG", slot: "A1", items: [{ name: '#10-32 x 1" PHCS', qty: 4 }] }] }];
assert.equal(topUp(pan, buy('10-32 x 1 SHCS, 5')).added.length, 0, "a pan head is not topped up with socket heads");
assert.equal(checkData({ boxes: top.boxes }), "");
for (const b of boxes.flatMap(b => b.bins)) if (b.kind === "plain") assert.equal(new Set(b.items.map(i => i.category)).size, 1, "one category per bin");
assert.ok(findParts(boxes, "Sensors").length === 2 && groupOf({ kind: "collar" }) === "Shafts & collars");
// ---- two tabs changing the same boxes
const B = (id, slot, more = {}) => ({ id, kind: "plain", spec: {}, size: "SMALL", height: "FULL", side: "LONG", slot, items: [{ name: id, qty: 1 }], ...more });
const five = bins => [1, 2, 3, 4, 5].map(n => ({ ...newBox(n), bins: bins[n] ?? [] })), where = bs => bs.flatMap(b => b.bins.map(x => `${b.n}${x.slot}${x.id}`)).sort().join(" ");
const was = five({ 1: [B("a", "A1"), B("b", "A2")] });
const join = (mine, theirs) => { const got = merge(was, five(mine), five(theirs)); assert.equal(checkData({ boxes: got }), ""); return got; };
assert.equal(where(join({ 1: [B("a", "A1"), B("b", "A2"), B("c", "A3")] }, { 1: [B("a", "A1"), B("b", "A2"), B("d", "A3")] })), "1A1a 1A2b 1A3d 1A4c", "both new bins stay, in their own places");
assert.equal(where(join({ 1: [B("b", "A2")] }, { 1: [B("a", "A1"), B("b", "B1")] })), "1B1b", "one removes, the other moves");
assert.equal(where(join({}, { 1: [B("a", "A1"), B("b", "A2"), B("d", "A3")] })), "1A3d", "delete all leaves what was added meanwhile");
const two = join({ 1: [B("a", "A1", { made: true }), B("b", "A2")] }, { 1: [B("a", "A1", { notch: true }), B("b", "A2")] })[0].bins[0];
assert.ok(two.made && two.notch, "two settings of one bin");
assert.equal(where(merge(was, five({ 1: [B("a", "A1"), B("b", "A2"), B("c", "B1", { size: "LARGE", height: "BOTTOM" }), B("e", "B1", { size: "LARGE", height: "TOP" })] }), five({ 1: [B("a", "A1"), B("b", "A2"), B("d", "B1")] }))), "1A1a 1A2b 1A3c 1A3e 1B1d", "a thin pair moves together");
const full = five({ 1: CELLS.map(c => B("f" + c, c)), 2: CELLS.map(c => B("g" + c, c)), 3: CELLS.map(c => B("h" + c, c)), 4: CELLS.map(c => B("i" + c, c)), 5: CELLS.map(c => B("j" + c, c)) });
assert.equal(merge(five({}), five({ 1: [B("new", "A1")] }), full).at(-1).bins[0].id, "new", "no room left: a new box");
console.log("import, layout, purchases, tabs and search checked");
for (const b of boxes) if (b.bins.length) console.log(b.n, b.name, "|", b.bins.map(x => `${slotName(x)} ${x.size[0]} ${labelOf(x)}${capacityOf(x) ? ` (${x.items[0].qty}/${capacityOf(x).count})` : ""}`).join("; "));
