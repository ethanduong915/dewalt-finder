FeatureScript 2656;
import(path : "onshape/std/common.fs", version : "2656.0");
import(path : "onshape/std/geometry.fs", version : "2656.0");
// Bin Common: shared label engraving, label inlay part and colour lists; exported so its colour enums
// can drive this feature's dialog.
export import(path : "c35db54e8ee9fe2ad3eb4db8", version : "f2ada9d6579d6140cea8f95e");

/**
 * DeWalt Fastener Bin
 * -------------------
 * The Gridfinity Fastener Bin with its outside swapped for a DeWalt organizer cup, so the printed bin
 * drops into the case in place of a yellow cup. Thread, insert and spacer tables are copied from
 * "Fastener Bin FeatureScript". The inside has straight walls set in from the cup's narrowest outline
 * (its base), so walls are 1.6 mm at the bottom and thicker toward the rim. It has a shelf across
 * the back that carries a sample of the fastener it holds: a half-round groove for the shank with a
 * larger pocket for the head, a heat-set insert hole for checking the thread, and the label engraved
 * on a 45-degree chamfer along the shelf's front edge so it reads from the front.
 *
 * HOW TO USE
 *   1. Add this document's custom features to your toolbar (custom features menu > Add custom
 *      features, link this document at a version) and tick DeWalt Fastener Bin.
 *   2. Pick the thread, head style and length; pick the cup size and which side the shelf runs along.
 *   3. Press a heat-set insert of the same thread into the hole on the shelf; a bolt threaded
 *      into it passes down into the bin, so any length works for the check.
 *   4. The Capacity group estimates how many bolts fit (neat stacking of head-diameter x length
 *      cylinders below the fill line, times a packing efficiency you can calibrate by counting one
 *      real bin), reports it as an info message, and when a minimum count is set says
 *      whether the large cup reaches it. "Divider for leftover space" walls off the length
 *      bolts cannot use so nuts or washers can live there; "Show the parts in the bin" adds the stacking
 *      as a separate composite part for a spot check.
 *
 * Head sizes: ASME B18.3 (socket, button, flat countersunk) and ISO 4762 / 7380 / 10642.
 * Insert holes: #10-32 is 0.25", which the WCP drawing (Web-3D Printed Inserts) recommends for all of
 * WCP-0297 (heat-set), WCP-0469 / WCP-0470 (screw-to-expand, 0.312" x 0.040" flange) and which also fits
 * the Thrifty Bot TTB-0074 (same flange). The only difference is the flange, so "Insert type" just adds
 * a counterbore. Other sizes follow McMaster's standard brass heat-set inserts; verify against your brand.
 */

/**
 * CUP SIZES (outside, mm; the numbers are in CUPS below)
 *   Large: widths, step and bead from calipers, length from a tape measure.
 *   Small: 110 x 80 rim, 78 under the bead, 75 body and 49.07 height measured; bead height, step depth,
 *   body taper and corner cuts are taken from the large cup.
 *   Corner cuts on both are estimated from photos. The length steps in by the same amounts as the width.
 *   Pick "Custom" to type your own sizes, starting from the last cup picked.
 *   The undersides of the step and bead are 45-degree ramps cut into the measured outline, so the bin
 *   prints upright without supports and is never larger than the cup. The small nubs under the cup's
 *   corners are left off.
 *   Same numbers as CUPS in "DeWalt Bearing Bin FeatureScript": change a measurement in both tabs.
 */
export enum CupSize
{
    annotation { "Name" : "Large (162 x 110 mm)" }
    LARGE,
    annotation { "Name" : "Small (110 x 80 mm)" }
    SMALL,
    annotation { "Name" : "Custom" }
    CUSTOM
}

export enum BinHeight
{
    annotation { "Name" : "Full height" }
    FULL,
    annotation { "Name" : "Thin: bottom half of a stack" }
    BOTTOM,
    annotation { "Name" : "Thin: top half of a stack" }
    TOP
}

// Thin bins: a bottom half and a top half interlock into the outline of one full cup, so a pair drops into the same slot.
// The bottom carries a lip above its contents; the top has a foot that drops inside it and seats on a 45-degree cone,
// which centres the pair, carries the weight and prints without supports.
const LIP = 1.2 * millimeter;         // lip thickness
const FOOT = 2 * millimeter;          // straight part of the foot, inside the lip
const STACK_GAP = 0.15 * millimeter;  // clearance per side between foot and lip
const STACK_EASE = 0.2 * millimeter;  // foot hangs this far above the lower bin's contents; the cone takes the load
const DIVIDER = 1.2 * millimeter;     // divider thickness
const DIVIDER_SLOT = 1.6 * millimeter;

const CUPS = {
    CupSize.LARGE : {
        "cupLength" : 161.5 * millimeter,
        "cupWidth" : 110.34 * millimeter,
        "cupHeight" : 48.6 * millimeter,
        "beadHeight" : 1.75 * millimeter,
        "bandWidth" : 107.65 * millimeter,
        "stepDepth" : 14.92 * millimeter,
        "bodyTopWidth" : 103.78 * millimeter,
        "bodyBaseWidth" : 102.91 * millimeter,
        "rimCorner" : 6.7 * millimeter,
        "bodyCorner" : 9 * millimeter
    },
    CupSize.SMALL : {
        "cupLength" : 110 * millimeter,
        "cupWidth" : 80 * millimeter,
        "cupHeight" : 49.07 * millimeter,
        "beadHeight" : 1.75 * millimeter,
        "bandWidth" : 78 * millimeter,
        "stepDepth" : 14.92 * millimeter,
        "bodyTopWidth" : 75 * millimeter,
        "bodyBaseWidth" : 74.1 * millimeter,
        "rimCorner" : 6.7 * millimeter,
        "bodyCorner" : 9 * millimeter
    }
};

/** Dialog inputs: the cup size, and its dimensions when Custom is picked. */
export predicate cupSizePredicate(definition is map)
{
    annotation { "Name" : "Cup size", "Default" : CupSize.LARGE, "UIHint" : [UIHint.SHOW_LABEL] }
    definition.cupSize is CupSize;
    if (definition.cupSize == CupSize.CUSTOM)
    {
        annotation { "Name" : "Length at the rim" }
        isLength(definition.cupLength, { (millimeter) : [60, 161.5, 400], (inch) : 6.3583 } as LengthBoundSpec);
        annotation { "Name" : "Width at the rim" }
        isLength(definition.cupWidth, { (millimeter) : [60, 110.34, 400], (inch) : 4.3441 } as LengthBoundSpec);
        annotation { "Name" : "Height" }
        isLength(definition.cupHeight, { (millimeter) : [25, 48.6, 150], (inch) : 1.9134 } as LengthBoundSpec);
        annotation { "Name" : "Rim bead height" }
        isLength(definition.beadHeight, { (millimeter) : [0.5, 1.75, 10], (inch) : 0.0689 } as LengthBoundSpec);
        annotation { "Name" : "Width under the bead" }
        isLength(definition.bandWidth, { (millimeter) : [55, 107.65, 400], (inch) : 4.2382 } as LengthBoundSpec);
        annotation { "Name" : "Rim down to the step" }
        isLength(definition.stepDepth, { (millimeter) : [5, 14.92, 100], (inch) : 0.5874 } as LengthBoundSpec);
        annotation { "Name" : "Body width under the step" }
        isLength(definition.bodyTopWidth, { (millimeter) : [50, 103.78, 400], (inch) : 4.0858 } as LengthBoundSpec);
        annotation { "Name" : "Body width at the base" }
        isLength(definition.bodyBaseWidth, { (millimeter) : [50, 102.91, 400], (inch) : 4.0516 } as LengthBoundSpec);
        annotation { "Name" : "Corner cut at the rim (each way)" }
        isLength(definition.rimCorner, { (millimeter) : [1, 6.7, 30], (inch) : 0.2638 } as LengthBoundSpec);
        annotation { "Name" : "Corner cut on the body (each way)" }
        isLength(definition.bodyCorner, { (millimeter) : [1, 9, 30], (inch) : 0.3543 } as LengthBoundSpec);
    }
    annotation { "Name" : "Bin height", "Default" : BinHeight.FULL, "UIHint" : [UIHint.SHOW_LABEL] }
    definition.binHeight is BinHeight;
    if (definition.binHeight != BinHeight.FULL)
    {
        annotation { "Name" : "Height of the bottom half (same for both halves)" }
        isLength(definition.splitHeight, { (millimeter) : [12, 24.2, 100], (inch) : 0.953 } as LengthBoundSpec);
    }
}

/** Fill in the dimensions of the chosen cup; Custom keeps the ones typed in. */
function withCupSize(definition is map) returns map
{
    return definition.cupSize == CupSize.CUSTOM ? definition : mergeMaps(definition, CUPS[definition.cupSize]);
}

/** On switching to Custom, start from the cup that was selected before. */
function startCustomCup(oldDefinition is map, definition is map) returns map
{
    if (definition.cupSize == CupSize.CUSTOM && oldDefinition.cupSize != undefined && oldDefinition.cupSize != CupSize.CUSTOM)
        return mergeMaps(definition, CUPS[oldDefinition.cupSize]);
    return definition;
}

/**
 * Cup dimensions, with each narrower width turned into an inset per side so it applies to the length too.
 * height, baseInset, baseCorner and topInset describe the bin being built, which for a thin bin is one half of the cup.
 */
function cupShape(definition is map) returns map
{
    const bandInset = (definition.cupWidth - definition.bandWidth) / 2;
    const bodyInset = (definition.cupWidth - definition.bodyTopWidth) / 2;
    const baseInset = (definition.cupWidth - definition.bodyBaseWidth) / 2;
    if (bandInset < 0 * millimeter || bodyInset < bandInset || baseInset < bodyInset)
        throw regenError("Cup widths must get smaller from the rim down: rim, under the bead, under the step, base.");
    const cup = { "length" : definition.cupLength, "width" : definition.cupWidth,
            "bandInset" : bandInset, "bodyInset" : bodyInset, "baseInset" : baseInset,
            "baseCorner" : definition.bodyCorner, "topInset" : bandInset, "height" : definition.cupHeight };
    if (definition.binHeight != BinHeight.BOTTOM && definition.binHeight != BinHeight.TOP)
        return cup;
    const S = definition.splitHeight;
    const sMax = tallestBottom(definition);
    if (S > sMax)
        throw regenError("The bottom half can be at most " ~ roundToPrecision(sMax / millimeter, 1) ~ " mm high, so the joint stays below the cup's step.");
    if (definition.binHeight == BinHeight.BOTTOM)
        return mergeMaps(cup, { "height" : S, "topInset" : bodyInsetAt(definition, cup, S) + LIP });
    return mergeMaps(cup, { "height" : definition.cupHeight - S - STACK_EASE,
                "baseInset" : bodyInsetAt(definition, cup, S + STACK_EASE) + LIP + STACK_GAP,
                "baseCorner" : definition.bodyCorner - (2 - sqrt(2)) * (LIP + STACK_GAP) });
}

/** Tallest bottom half whose joint still clears the cup's step. */
function tallestBottom(definition is map) returns ValueWithUnits
{
    return definition.cupHeight - definition.stepDepth - STACK_EASE - FOOT - LIP - STACK_GAP - 0.5 * millimeter;
}

/** Inset of the full cup's tapered body at height z. */
function bodyInsetAt(definition is map, cup is map, z is ValueWithUnits) returns ValueWithUnits
{
    const base = (definition.cupWidth - definition.bodyBaseWidth) / 2;
    return base + (cup.bodyInset - base) * (z / (definition.cupHeight - definition.stepDepth));
}

/** Sketch one horizontal section of the cup: a rectangle centred on the origin with its corners cut at 45 degrees. */
function cupSection(context is Context, id is Id, lx is ValueWithUnits, ly is ValueWithUnits, c is ValueWithUnits, z is ValueWithUnits)
{
    const a = lx / 2;
    const b = ly / 2;
    const sk = newSketchOnPlane(context, id, { "sketchPlane" : plane(vector(0 * millimeter, 0 * millimeter, z), vector(0, 0, 1), vector(1, 0, 0)) });
    skPolyline(sk, "outline", { "points" : [
                vector(a - c, -b), vector(a, -b + c), vector(a, b - c), vector(a - c, b),
                vector(-a + c, b), vector(-a, b - c), vector(-a, -b + c), vector(-a + c, -b), vector(a - c, -b)
            ] });
    skSolve(sk);
}

/**
 * The cup as one solid: tapered body, step, upper band and rim bead. The step and bead undersides ramp in at
 * 45 degrees inside the measured outline. The corners step in further than the sides, so their ramp runs higher.
 */
function buildCup(context is Context, id is Id, definition is map, cup is map, lx is ValueWithUnits, ly is ValueWithUnits)
{
    const H = definition.cupHeight;
    const k = 2 - sqrt(2);   // how much a 45-degree corner cut shrinks per unit of even inset
    const bandCorner = definition.rimCorner - k * cup.bandInset;
    const zStep = H - definition.stepDepth;
    const ramp = cup.bodyInset - cup.bandInset;
    const rampCorner = max(bandCorner, definition.bodyCorner + k * ramp);
    const zBand = zStep + ramp + (rampCorner - bandCorner) / sqrt(2);
    const zBead = H - definition.beadHeight;
    if (zStep <= 0 * millimeter || zBand > zBead || cup.bandInset > definition.beadHeight)
        throw regenError("Cup dimensions do not stack up: check the height, step and bead against the widths and corner cuts.");
    var sections = [
            { "z" : 0 * millimeter, "inset" : cup.baseInset, "c" : definition.bodyCorner },
            { "z" : zStep, "inset" : cup.bodyInset, "c" : definition.bodyCorner },
            { "z" : zStep + ramp, "inset" : cup.bandInset, "c" : rampCorner },
            { "z" : zBand, "inset" : cup.bandInset, "c" : bandCorner },
            { "z" : zBead, "inset" : cup.bandInset, "c" : bandCorner },
            { "z" : zBead + cup.bandInset, "inset" : 0 * millimeter, "c" : definition.rimCorner },
            { "z" : H, "inset" : 0 * millimeter, "c" : definition.rimCorner }
        ];
    const zLip = cup.height + STACK_EASE + FOOT + STACK_GAP;   // the lip's inner face is straight up to here, then a cone
    if (definition.binHeight == BinHeight.BOTTOM)
    {
        const zEnd = zLip + LIP / 2;
        sections = [sections[0], { "z" : zEnd, "inset" : bodyInsetAt(definition, cup, zEnd), "c" : definition.bodyCorner }];
    }
    else if (definition.binHeight == BinHeight.TOP)
    {
        const z0 = definition.splitHeight + STACK_EASE;
        const outer = bodyInsetAt(definition, cup, z0 + FOOT + LIP + STACK_GAP);
        var upper = [
                { "z" : 0 * millimeter, "inset" : cup.baseInset, "c" : cup.baseCorner },
                { "z" : FOOT, "inset" : cup.baseInset, "c" : cup.baseCorner },
                { "z" : FOOT + cup.baseInset - outer, "inset" : outer, "c" : definition.bodyCorner }
            ];
        for (var i = 1; i < size(sections); i += 1)
            upper = append(upper, mergeMaps(sections[i], { "z" : sections[i].z - z0 }));
        sections = upper;
    }
    stackSections(context, id, lx, ly, sections);
    if (definition.binHeight == BinHeight.BOTTOM)
    {
        const inset = cup.topInset;
        const c = definition.bodyCorner - (2 - sqrt(2)) * LIP;
        stackSections(context, id + "mouth", lx, ly, [
                    { "z" : cup.height, "inset" : inset, "c" : c },
                    { "z" : zLip, "inset" : inset, "c" : c },
                    { "z" : zLip + LIP, "inset" : inset - LIP, "c" : definition.bodyCorner }
                ]);
        const mouth = qCreatedBy(id + "mouth", EntityType.BODY);
        opBoolean(context, id + "mouthCut", {
                    "tools" : mouth,
                    "targets" : qSubtraction(qCreatedBy(id, EntityType.BODY), mouth),
                    "operationType" : BooleanOperationType.SUBTRACTION
                });
    }
}

/** Loft a solid through a list of cup sections. */
function stackSections(context is Context, id is Id, lx is ValueWithUnits, ly is ValueWithUnits, sections is array)
{
    var sketches = [];
    var solids = [];
    for (var i = 0; i < size(sections); i += 1)
    {
        const q = sections[i];
        cupSection(context, id + ("section" ~ i), lx - 2 * q.inset, ly - 2 * q.inset, q.c, q.z);
        sketches = append(sketches, qCreatedBy(id + ("section" ~ i), EntityType.BODY));
        if (i > 0 && q.z - sections[i - 1].z > 0.001 * millimeter)
        {
            opLoft(context, id + ("loft" ~ i), {
                        "profileSubqueries" : [qSketchRegion(id + ("section" ~ (i - 1))), qSketchRegion(id + ("section" ~ i))]
                    });
            solids = append(solids, qCreatedBy(id + ("loft" ~ i), EntityType.BODY));
        }
    }
    opDeleteBodies(context, id + "delSections", { "entities" : qUnion(sketches) });
    if (size(solids) > 1)
        opBoolean(context, id + "join", { "tools" : qUnion(solids), "operationType" : BooleanOperationType.UNION });
}

/** Trim bodies to a straight prism with the given outline, cut corners included. */
function clipToOutline(context is Context, id is Id, bodies is Query, lx is ValueWithUnits, ly is ValueWithUnits, c is ValueWithUnits, zTop is ValueWithUnits)
{
    cupSection(context, id + "sk", lx, ly, c, 0 * millimeter);
    opExtrude(context, id + "keep", {
                "entities" : qSketchRegion(id + "sk"),
                "direction" : vector(0, 0, 1),
                "endBound" : BoundingType.BLIND,
                "endDepth" : zTop
            });
    opDeleteBodies(context, id + "delSk", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
    opBoolean(context, id + "clip", {
                "tools" : qCreatedBy(id + "keep", EntityType.BODY),
                "targets" : bodies,
                "operationType" : BooleanOperationType.SUBTRACT_COMPLEMENT
            });
}

export enum ShelfSide
{
    annotation { "Name" : "Long side" }
    LONG,
    annotation { "Name" : "Short side" }
    SHORT
}

export enum ThreadSize
{
    annotation { "Name" : "#4-40" }
    N4_40,
    annotation { "Name" : "#6-32" }
    N6_32,
    annotation { "Name" : "#8-32" }
    N8_32,
    annotation { "Name" : "#10-24" }
    N10_24,
    annotation { "Name" : "#10-32" }
    N10_32,
    annotation { "Name" : "1/4-20" }
    Q_20,
    annotation { "Name" : "M3 x 0.5" }
    M3,
    annotation { "Name" : "M4 x 0.7" }
    M4,
    annotation { "Name" : "M5 x 0.8" }
    M5,
    annotation { "Name" : "Custom" }
    CUSTOM
}

export enum HeadStyle
{
    annotation { "Name" : "Socket head" }
    SOCKET,
    annotation { "Name" : "Button head" }
    BUTTON,
    annotation { "Name" : "Flat head (countersunk)" }
    FLAT
}

export enum ShelfEnd
{
    annotation { "Name" : "Left end" }
    LEFT,
    annotation { "Name" : "Right end" }
    RIGHT
}

export enum InsertType
{
    annotation { "Name" : "No flange (heat-set, e.g. WCP-0297)" }
    HEAT_SET,
    annotation { "Name" : "Flanged (screw-to-expand, e.g. WCP-0469, TTB-0074)" }
    FLANGED
}

// Per thread: major diameter, head diameter and height for socket / button / flat, heat-set insert
// hole diameter and installed length, label text, and whether it is metric. Inches unless noted.
const THREADS = {
    (ThreadSize.N4_40) : { "label" : "#4-40", "metric" : false, "dia" : 0.112, "socketD" : 0.183, "socketH" : 0.112, "buttonD" : 0.213, "buttonH" : 0.059, "flatD" : 0.255, "flatH" : 0.083, "insertHole" : 0.156, "insertLen" : 0.19 },
    (ThreadSize.N6_32) : { "label" : "#6-32", "metric" : false, "dia" : 0.138, "socketD" : 0.226, "socketH" : 0.138, "buttonD" : 0.262, "buttonH" : 0.073, "flatD" : 0.307, "flatH" : 0.097, "insertHole" : 0.187, "insertLen" : 0.25 },
    (ThreadSize.N8_32) : { "label" : "#8-32", "metric" : false, "dia" : 0.164, "socketD" : 0.270, "socketH" : 0.164, "buttonD" : 0.312, "buttonH" : 0.087, "flatD" : 0.359, "flatH" : 0.112, "insertHole" : 0.219, "insertLen" : 0.25 },
    (ThreadSize.N10_24) : { "label" : "#10-24", "metric" : false, "dia" : 0.190, "socketD" : 0.312, "socketH" : 0.190, "buttonD" : 0.361, "buttonH" : 0.101, "flatD" : 0.411, "flatH" : 0.127, "insertHole" : 0.250, "insertLen" : 0.31 },
    (ThreadSize.N10_32) : { "label" : "#10-32", "metric" : false, "dia" : 0.190, "socketD" : 0.312, "socketH" : 0.190, "buttonD" : 0.361, "buttonH" : 0.101, "flatD" : 0.411, "flatH" : 0.127, "insertHole" : 0.250, "insertLen" : 0.31 },
    (ThreadSize.Q_20) : { "label" : "1/4-20", "metric" : false, "dia" : 0.250, "socketD" : 0.375, "socketH" : 0.250, "buttonD" : 0.437, "buttonH" : 0.132, "flatD" : 0.531, "flatH" : 0.161, "insertHole" : 0.328, "insertLen" : 0.375 },
    (ThreadSize.M3) : { "label" : "M3", "metric" : true, "dia" : 3.0, "socketD" : 5.5, "socketH" : 3.0, "buttonD" : 5.7, "buttonH" : 1.65, "flatD" : 6.72, "flatH" : 1.86, "insertHole" : 4.0, "insertLen" : 5.8 },
    (ThreadSize.M4) : { "label" : "M4", "metric" : true, "dia" : 4.0, "socketD" : 7.0, "socketH" : 4.0, "buttonD" : 7.6, "buttonH" : 2.2, "flatD" : 8.96, "flatH" : 2.48, "insertHole" : 5.6, "insertLen" : 8.2 },
    (ThreadSize.M5) : { "label" : "M5", "metric" : true, "dia" : 5.0, "socketD" : 8.5, "socketH" : 5.0, "buttonD" : 9.5, "buttonH" : 2.75, "flatD" : 11.2, "flatH" : 3.1, "insertHole" : 6.4, "insertLen" : 9.5 }
};

const WALL = 1.6 * millimeter;          // wall at the base, the cup's narrowest outline
const FLOOR = 2 * millimeter;
const RAMP_FLAT = 2 * millimeter;       // flat shelf kept at the back wall above the label ramp
const SHELF_OFFSET = 0.5 * millimeter;  // shelf top sits this far below the rim
const END_MARGIN = 2 * millimeter;      // solid left at each end of the shelf
const INSERT_WALL = 2 * millimeter;     // plastic around the insert hole

export enum LabelPlacement
{
    annotation { "Name" : "Auto (bigger letters)" }
    AUTO,
    annotation { "Name" : "Front chamfer" }
    FRONT,
    annotation { "Name" : "Beside the sample (45-degree ramp)" }
    BESIDE
}

/** How the bin keeps bolts facing the same way. */
export enum BoltLayout
{
    annotation { "Name" : "Open bin (no walls)" }
    OPEN,
    annotation { "Name" : "Fit to size (wall where the rows end)" }
    FIT,
    annotation { "Name" : "Dividers (narrow channels)" }
    DIVIDERS
}
const MIN_CHANNEL = 14 * millimeter;   // narrowest channel fingers still reach into

annotation { "Feature Type Name" : "DeWalt Fastener Bin",
             "Feature Type Description" : "Hollow bin shaped like a DeWalt organizer cup, with a back shelf that holds a sample bolt in a cut-out, a heat-set insert for checking the thread, and the label on a 45-degree chamfer.",
             "Editing Logic Function" : "fastenerBinEditLogic" }
export const dewaltFastenerBin = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        cupSizePredicate(definition);
        annotation { "Name" : "Shelf runs along", "Default" : ShelfSide.LONG, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.shelfSide is ShelfSide;
        annotation { "Name" : "Show the parts in the bin", "Default" : false }
        definition.showPacking is boolean;
        annotation { "Name" : "Bolt layout", "Default" : BoltLayout.OPEN, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.boltLayout is BoltLayout;
        if (definition.boltLayout == BoltLayout.OPEN)
        {
            annotation { "Name" : "Notch for a thin divider at the halfway point", "Default" : false }
            definition.dividerNotch is boolean;
            if (definition.dividerNotch)
            {
                annotation { "Name" : "Add the divider as a separate part", "Default" : false }
                definition.addDivider is boolean;
            }
        }
        annotation { "Name" : "Thread", "UIHint" : [UIHint.SHOW_LABEL] }
        definition.thread is ThreadSize;
        if (definition.thread == ThreadSize.CUSTOM)
        {
            annotation { "Name" : "Custom thread name (for the label)" }
            definition.customName is string;
            annotation { "Name" : "Major diameter" }
            isLength(definition.customDia, { (inch) : [0.05, 0.19, 3], (millimeter) : 5 } as LengthBoundSpec);
            annotation { "Name" : "Head diameter" }
            isLength(definition.customHeadD, { (inch) : [0.1, 0.312, 1.5], (millimeter) : 8 } as LengthBoundSpec);
            annotation { "Name" : "Head height" }
            isLength(definition.customHeadH, { (inch) : [0, 0.19, 1], (millimeter) : 5 } as LengthBoundSpec);
            annotation { "Name" : "Insert hole diameter" }
            isLength(definition.customInsertHole, { (inch) : [0.1, 0.25, 0.6], (millimeter) : 6.4 } as LengthBoundSpec);
            annotation { "Name" : "Insert length" }
            isLength(definition.customInsertLen, { (inch) : [0.1, 0.31, 0.75], (millimeter) : 8 } as LengthBoundSpec);
        }
        else
        {
            annotation { "Name" : "Head style", "Default" : HeadStyle.SOCKET, "UIHint" : [UIHint.SHOW_LABEL] }
            definition.headStyle is HeadStyle;
        }
        annotation { "Name" : "Bolt length (flat heads: overall)" }
        isLength(definition.boltLength, { (inch) : [0.02, 1, 6], (millimeter) : 25 } as LengthBoundSpec);
        annotation { "Name" : "Label text (blank = automatic)" }
        definition.description is string;
        annotation { "Name" : "Add estimated quantity to the label", "Default" : false }
        definition.labelQty is boolean;
        annotation { "Name" : "Thread-check insert hole", "Default" : true }
        definition.insertHole is boolean;
        if (definition.insertHole)
        {
            annotation { "Name" : "Insert type", "Default" : InsertType.HEAT_SET, "UIHint" : [UIHint.SHOW_LABEL] }
            definition.insertType is InsertType;
            if (definition.insertType == InsertType.FLANGED)
            {
                annotation { "Name" : "Flange diameter" }
                isLength(definition.flangeDia, { (inch) : [0.1, 0.312, 0.75], (millimeter) : 7.93 } as LengthBoundSpec);
                annotation { "Name" : "Flange thickness" }
                isLength(definition.flangeDepth, { (inch) : [0, 0.04, 0.2], (millimeter) : 1.02 } as LengthBoundSpec);
            }
        }
        annotation { "Name" : "Bolt head at", "Default" : ShelfEnd.LEFT, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.headEnd is ShelfEnd;
        annotation { "Name" : "Engrave label", "Default" : true }
        definition.engrave is boolean;
        if (definition.engrave)
        {
            annotation { "Name" : "Label placement", "Default" : LabelPlacement.AUTO, "UIHint" : [UIHint.SHOW_LABEL] }
            definition.labelPlacement is LabelPlacement;
            annotation { "Name" : "Label as inlay part (multi-color printing)", "Default" : false }
            definition.labelInlay is boolean;
            if (definition.labelInlay)
            {
                annotation { "Name" : "Label inlay color", "Default" : InlayColor.WHITE, "UIHint" : [UIHint.SHOW_LABEL] }
                definition.inlayColor is InlayColor;
            }
        }
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;

        annotation { "Group Name" : "Capacity", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Minimum count to hold (0 = just report)" }
            isInteger(definition.minCount, { (unitless) : [0, 0, 5000] } as IntegerBoundSpec);
            annotation { "Name" : "Packing efficiency, % of neat stacking" }
            isInteger(definition.packingPct, { (unitless) : [10, 100, 100] } as IntegerBoundSpec);
            annotation { "Name" : "Fill line below the rim" }
            isLength(definition.fillBelowRim, { (millimeter) : [0, 0, 60], (inch) : 0 } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Clearances and sizes", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Groove clearance (on diameter)" }
            isLength(definition.grooveClearance, { (inch) : [0, 0.005, 0.05], (millimeter) : 0.13 } as LengthBoundSpec);
            annotation { "Name" : "Length clearance" }
            isLength(definition.lengthClearance, { (inch) : [0, 0.03, 0.25], (millimeter) : 0.75 } as LengthBoundSpec);
            annotation { "Name" : "Label chamfer width" }
            isLength(definition.chamferWidth, { (inch) : [0.2, 0.35, 0.75], (millimeter) : 9 } as LengthBoundSpec);
            annotation { "Name" : "Extra shelf width" }
            isLength(definition.extraShelf, { (millimeter) : [0, 0, 20], (inch) : 0 } as LengthBoundSpec);
            annotation { "Name" : "Insert hole override (0 = table)" }
            isLength(definition.insertHoleOverride, { (inch) : [0, 0, 0.6], (millimeter) : 0 } as LengthBoundSpec);
            annotation { "Name" : "Text height" }
            isLength(definition.textHeight, { (inch) : [0.1, 0.45, 0.5], (millimeter) : 11 } as LengthBoundSpec);
            annotation { "Name" : "Text depth" }
            isLength(definition.textDepth, { (inch) : [0.02, 0.06, 0.2], (millimeter) : 1.5 } as LengthBoundSpec);
        }
    }
    {
        const mm = millimeter;
        const f = resolveFastener(definition);

        // ---- derived sizes
        const shankD = f.dia + definition.grooveClearance;                 // shank groove diameter
        const headD = f.headD + definition.grooveClearance;
    // groove depth as a fraction of its diameter (0.5 = half-round); a shallower cradle needs a narrower shelf
    const grooveFrac = definition.grooveDepthFrac == undefined ? 0.5 : min(definition.grooveDepthFrac, 0.5);
    const grooveH = grooveFrac * headD;
    const cutW = grooveFrac >= 0.5 ? headD : 2 * sqrt(headD * grooveH - grooveH * grooveH);
    const zLift = headD / 2 - grooveH;   // the cut axis sits this far above the top face for a shallower cradle                // head pocket diameter
        const headL = f.headH + definition.lengthClearance;                // head pocket length along X
        const isFlat = definition.thread != ThreadSize.CUSTOM && definition.headStyle == HeadStyle.FLAT;
        var shankL = definition.boltLength + definition.lengthClearance;   // shank groove length
        if (isFlat)
            shankL = max(shankL - f.headH, 2 * mm);                        // flat heads are measured overall
        const insertD = definition.insertHoleOverride > 0 * mm ? definition.insertHoleOverride : f.insertHole;
        const flanged = definition.insertHole && definition.insertType == InsertType.FLANGED;
        const cbD = flanged ? definition.flangeDia + 0.01 * inch : insertD;   // widest cut the insert needs on top
        const cLeg = definition.chamferWidth * cos(45 * degree);           // chamfer leg (front ridge to shelf top)

        // Shelf cross-section (y toward the back, z up), seen from the side:
        //   top face ........ from the chamfer's top edge to the back wall, carries the bolt cut-out and insert
        //   label chamfer ... 45 degrees, facing up and forward, from the top face down to the front ridge
        //   underside ....... 45 degrees from the front ridge back to the wall, so it prints without supports
        // shelfW is the shelf's front-to-back size; the top face is shelfW - cLeg deep.
        var topBand = cutW;
        if (definition.insertHole)
            topBand = max(topBand, cbD + 2 * INSERT_WALL);
        var shelfW = cLeg + TEXT_MARGIN + topBand + TEXT_MARGIN + definition.extraShelf;
        shelfW = max(shelfW, 13 * mm);
        const shelfDrop = shelfW + cLeg;                                   // how far down the back wall it reaches

        // required length along the shelf
        // a thin bottom has no rim band behind it, so the slot and the insert hole start further in, clear of the cut corners
        var endSlot = END_MARGIN;
        var endIns = END_MARGIN;
        if (definition.binHeight == BinHeight.BOTTOM)
        {
            const corner = cupCavity(withCupSize(definition)).corner;
            endSlot = max(END_MARGIN, corner - TEXT_MARGIN - (topBand - cutW) / 2);
            endIns = max(END_MARGIN, corner - TEXT_MARGIN - 2 * INSERT_WALL);
        }
        var needX = 2 * endSlot + headL + shankL;
        if (definition.insertHole)
            needX += cbD + 2 * INSERT_WALL + END_MARGIN + endIns - endSlot;

        definition = withCupSize(definition);
        const cup = cupShape(definition);
        const H = cup.height;
        const cav = cupCavity(definition);
        const shelfLen = cav.Lcav;   // inner wall to inner wall
        if (needX > shelfLen)
        {
            var tips = "";
            if (definition.shelfSide == ShelfSide.SHORT)
                tips = tips ~ " Run the shelf along the long side.";
            if (definition.cupSize == CupSize.SMALL)
                tips = tips ~ " Use the large cup.";
            if (definition.insertHole)
                tips = tips ~ " Turning off the insert hole frees " ~ roundToPrecision((cbD + 2 * INSERT_WALL + END_MARGIN) / inch, 2) ~ " in.";
            throw regenError("The sample bolt needs " ~ roundToPrecision(needX / inch, 2) ~ " in along the shelf and this one is " ~ roundToPrecision(shelfLen / inch, 2) ~ " in." ~ tips);
        }
        if (shelfW > cav.Win - 15 * mm)
            throw regenError("The shelf would leave less than 15 mm of bin in front of it; run it along the long side, use a larger cup or reduce the chamfer width.");
        // in a thin bottom bin the shelf sits low enough that a sample left in its slot clears the bin above
        const shelfOffset = definition.binHeight == BinHeight.BOTTOM ? max(SHELF_OFFSET, headD - grooveH + 0.2 * mm) : SHELF_OFFSET;
        const tallEnough = shelfOffset + max(cLeg + 3 * mm, grooveH + 1 * mm) + FLOOR;
        if (H < tallEnough)
            throw regenError("The bin is too short for this shelf: it needs at least " ~ roundToPrecision(tallEnough / mm, 1) ~ " mm and this one is " ~ roundToPrecision(H / mm, 1) ~ " mm.");

        // ---- hollow cup, centred on the origin with its base on z = 0 and the shelf along X
        const onLong = definition.shelfSide == ShelfSide.LONG;
        buildCup(context, id + "bin", definition, cup, onLong ? cup.length : cup.width, onLong ? cup.width : cup.length);
        cupSection(context, id + "cavitySk", cav.Lcav, cav.Win, cav.corner, FLOOR);
        opExtrude(context, id + "cavity", {
                    "entities" : qSketchRegion(id + "cavitySk"),
                    "direction" : vector(0, 0, 1),
                    "endBound" : BoundingType.BLIND,
                    "endDepth" : H
                });
        opDeleteBodies(context, id + "delCavitySk", { "entities" : qCreatedBy(id + "cavitySk", EntityType.BODY) });
        opBoolean(context, id + "hollow", {
                    "tools" : qCreatedBy(id + "cavity", EntityType.BODY),
                    "targets" : qBodyType(qCreatedBy(id + "bin", EntityType.BODY), BodyType.SOLID),
                    "operationType" : BooleanOperationType.SUBTRACTION
                });
        const bin = qBodyType(qCreatedBy(id + "bin", EntityType.BODY), BodyType.SOLID);
        if (size(evaluateQuery(context, bin)) != 1)
            throw regenError("The cup failed to build (expected one solid).");
        // colour the bin now, before the label inlay exists, so the inlay keeps its own colour
        try silent
        {
            setProperty(context, { "entities" : bin, "propertyType" : PropertyType.APPEARANCE, "value" : binColor(definition.binColor) });
        }
        // With a label inlay the bin and the inlay become one composite part (open, so each shows its own
        // colour). It is made now, while the bin is the only body, so its part ID stays the same in every
        // configuration; the inlay joins it at the end.
        var binComposite = undefined;
        if (definition.engrave && definition.labelInlay == true)
        {
            opCreateCompositePart(context, id + "binWithLabel", { "bodies" : bin, "closed" : false });
            binComposite = qCreatedBy(id + "binWithLabel", EntityType.BODY);
        }

        // ---- where the shelf goes: inner back wall, just below the rim
        const sx0 = -cav.Lcav / 2;                     // inner side walls
        const sx1 = -sx0;
        const sy1 = cav.Win / 2;                       // inner back wall
        const sy0 = sy1 - shelfW;                      // front ridge of the shelf
        const zTop = H - shelfOffset;   // shelf top face
        const lap = 0.3 * mm;                          // overlap into the walls so the union fuses

        // ---- shelf prism: sketch its section on a plane normal to X and extrude wall to wall
        const skId = id + "shelfSk";
        const sk = newSketchOnPlane(context, skId, { "sketchPlane" : plane(vector(sx0 - lap, 0 * mm, 0 * mm), vector(1, 0, 0), vector(0, 1, 0)) });
        const yB = sy1 + lap;
        var section = [vector(sy0 + cLeg, zTop), vector(yB, zTop)];   // top edge of the chamfer, then the back
        const zB = zTop - cLeg - (yB - sy0);                          // where the 45-degree underside meets the back wall
        const zLow = FLOOR - lap;
        if (zB >= FLOOR)
            section = append(section, vector(yB, zB));
        else                                                          // a low bin: the underside runs into the floor first
            section = concatenateArrays([section, [vector(yB, zLow), vector(sy0 + zTop - cLeg - zLow, zLow)]]);
        section = concatenateArrays([section, [vector(sy0, zTop - cLeg), vector(sy0 + cLeg, zTop)]]);   // front ridge, and closed
        skPolyline(sk, "section", { "points" : section });
        skSolve(sk);
        opExtrude(context, id + "shelf", {
                    "entities" : qSketchRegion(skId),
                    "direction" : vector(1, 0, 0),
                    "endBound" : BoundingType.BLIND,
                    "endDepth" : (sx1 - sx0) + 2 * lap
                });
        // the cup's cut corners take the shelf's back corners with them
        clipToOutline(context, id + "shelfClip", qCreatedBy(id + "shelf", EntityType.BODY), cav.Lcav + 2 * lap, cav.Win + 2 * lap, cav.corner + (2 - sqrt(2)) * lap, H);
        opBoolean(context, id + "shelfUnion", {
                    "tools" : qUnion([bin, qCreatedBy(id + "shelf", EntityType.BODY)]),
                    "operationType" : BooleanOperationType.UNION
                });
        opDeleteBodies(context, id + "delShelfSk", { "entities" : qCreatedBy(skId, EntityType.BODY) });

        // ---- layout along the shelf: [head pocket][shank groove] ... [insert]
        const headLeft = definition.headEnd == ShelfEnd.LEFT;
        const yc = sy0 + cLeg + TEXT_MARGIN + topBand / 2;   // centreline of the cuts on the top face
        const dir = headLeft ? 1 : -1;
        const xStart = headLeft ? sx0 + endSlot : sx1 - endSlot;   // outer end of the head pocket
        const xHeadEnd = xStart + dir * headL;
        const xShankEnd = xHeadEnd + dir * shankL;

        // half-round grooves: axes lie on the shelf top surface. A flat head gets a cone (head diameter
        // tapering to the shank) so the pocket reads as countersunk rather than a short cylinder.
        if (isFlat)
        {
            // short full-diameter mouth for the length clearance, then a cone at the head's own angle
            const xCone = xStart + dir * definition.lengthClearance;
            fCylinder(context, id + "headMouth", {
                        "topCenter" : vector(xStart, yc, zTop + zLift),
                        "bottomCenter" : vector(xCone + dir * 0.01 * mm, yc, zTop + zLift),
                        "radius" : headD / 2
                    });
            fCone(context, id + "headPocket", {
                        "topCenter" : vector(xCone, yc, zTop + zLift),
                        "bottomCenter" : vector(xHeadEnd, yc, zTop + zLift),
                        "topRadius" : headD / 2,
                        "bottomRadius" : shankD / 2
                    });
        }
        else
            fCylinder(context, id + "headPocket", {
                        "topCenter" : vector(xStart, yc, zTop + zLift),
                        "bottomCenter" : vector(xHeadEnd, yc, zTop + zLift),
                        "radius" : headD / 2
                    });
        fCylinder(context, id + "shankGroove", {
                    "topCenter" : vector(xHeadEnd - dir * 0.5 * mm, yc, zTop + zLift),
                    "bottomCenter" : vector(xShankEnd, yc, zTop + zLift),
                    "radius" : shankD / 2
                });
        var tools = [qCreatedBy(id + "headPocket", EntityType.BODY), qCreatedBy(id + "shankGroove", EntityType.BODY)];
        if (isFlat)
            tools = append(tools, qCreatedBy(id + "headMouth", EntityType.BODY));

        var xIns = undefined;
        if (definition.insertHole)
        {
            xIns = headLeft ? sx1 - endIns - INSERT_WALL - cbD / 2 : sx0 + endIns + INSERT_WALL + cbD / 2;
            fCylinder(context, id + "insert", {
                        "topCenter" : vector(xIns, yc, zTop + 1 * mm),
                        "bottomCenter" : vector(xIns, yc, max(zTop - shelfDrop - 2 * mm, FLOOR)),
                        "radius" : insertD / 2
                    });
            tools = append(tools, qCreatedBy(id + "insert", EntityType.BODY));
            if (flanged && definition.flangeDepth > 0 * mm)
            {
                // counterbore so the insert's flange sits flush with the shelf
                fCylinder(context, id + "flangeCb", {
                            "topCenter" : vector(xIns, yc, zTop + 1 * mm),
                            "bottomCenter" : vector(xIns, yc, zTop - definition.flangeDepth),
                            "radius" : cbD / 2
                        });
                tools = append(tools, qCreatedBy(id + "flangeCb", EntityType.BODY));
            }
        }
        opBoolean(context, id + "cuts", {
                    "tools" : qUnion(tools),
                    "targets" : bin,
                    "operationType" : BooleanOperationType.SUBTRACTION
                });

        // ---- capacity: neat stacking of head-diameter x overall-length cylinders in the free space
        //      (layers from the floor to the fill line, each layer's depth reduced by the shelf's 45-degree
        //      underside), times a packing efficiency for loose bolts
        const zFloor = FLOOR;
        const boltD = f.headD;
        const boltLen = isFlat ? definition.boltLength : definition.boltLength + f.headH;
        const yFront = -sy1;
    // small fillets where the floor meets the walls: easier to scoop out small parts, and no lost capacity
    // (a bolt resting in the corner never touches a fillet smaller than its own radius); prints without overhang
    try silent
    {
        const floorFace = qContainsPoint(qOwnedByBody(bin, EntityType.FACE), vector((sx0 + sx1) / 2, (yFront + sy1) / 2, zFloor));
        opFillet(context, id + "floorFillet", {
                    "entities" : qAdjacent(floorFace, AdjacencyType.EDGE, EntityType.EDGE),
                    "radius" : 2 * mm,
                    "tangentPropagation" : true
                });
    }
        var space = { "Lin" : cav.Lcav, "Win" : cav.Win, "Lcav" : cav.Lcav, "xOff" : 0 * mm, "corner" : cav.corner, "zFloor" : zFloor, "zFill" : H - definition.fillBelowRim,
                      "zTop" : zTop, "cLeg" : cLeg, "shelfW" : shelfW, "shelfDrop" : shelfDrop };
        const layout = definition.partBore == undefined ? definition.boltLayout : undefined;   // spacers look the same from both ends
        if (layout != undefined)
            space.axis = layout == BoltLayout.FIT ? "X" : "SAME";
        var pack = packFor(definition.standMode, space, boltD, boltLen);
        var walls = [];        // left side of each channel wall
        var morePacks = [];    // what the other compartments hold
        var layoutNote = "";

        // optional divider: wall off the length that bolts lying along the shelf cannot use
        var pocketW = 0 * mm;
        var dividerX = undefined;
    var shortLeftover = undefined;
        const wantWall = layout == BoltLayout.FIT || definition.divideLeftover == true;
        const minLeftover = layout == BoltLayout.FIT ? 5 * mm : definition.minLeftover;
        if (wantWall && pack.count > 0)
        {
            // the bolt compartment must hold the bolts lying along the shelf and the sample slot above
            const slotEnd = endSlot + headL + shankL + END_MARGIN;
            const usable = max(floor(space.Lin / boltLen) * boltLen + 1 * mm, slotEnd);
            var leftover = space.Lin - usable - WALL;
            // the wall spans [wallLo, wallLo + WALL]; the pocket is at the end away from the bolt head
            var wallLo = headLeft ? sx1 - leftover - WALL : sx0 + leftover;
            if (xIns != undefined && wallLo < xIns + cbD / 2 + 0.5 * mm && wallLo + WALL > xIns - cbD / 2 - 0.5 * mm)
            {
                // keep the wall clear of the insert hole: slide it toward the pocket end
                wallLo = headLeft ? xIns + cbD / 2 + 0.5 * mm : xIns - cbD / 2 - 0.5 * mm - WALL;
                leftover = headLeft ? sx1 - wallLo - WALL : wallLo - sx0;
            }
            shortLeftover = leftover;
        if (leftover >= minLeftover)
            {
                pocketW = leftover;
                dividerX = headLeft ? wallLo : wallLo + WALL;
                var pocketSpace = space;
                pocketSpace.Lin = leftover;
                pocketSpace.xOff = headLeft ? wallLo + WALL - sx0 : 0 * mm;
                if (layout == undefined)   // bolts would have to lie crosswise in there
                    morePacks = [packFor(definition.standMode, pocketSpace, boltD, boltLen)];
                space.Lin = headLeft ? wallLo - sx0 : sx1 - wallLo - WALL;
                space.xOff = headLeft ? 0 * mm : wallLo + WALL - sx0;
                pack = packFor(definition.standMode, space, boltD, boltLen);
                // L-shaped wall: full height in front of the shelf, and only up to the shelf's front ridge underneath it,
        // so it fills the space under the shelf without crossing the label chamfer
        const yRidge = sy1 - shelfW;
        fCuboid(context, id + "divider", {
                    "corner1" : vector(wallLo, yFront - 0.3 * mm, zFloor - 0.3 * mm),
                    "corner2" : vector(wallLo + WALL, yRidge, zTop)
                });
        fCuboid(context, id + "dividerLow", {
                    "corner1" : vector(wallLo, yRidge - 0.3 * mm, zFloor - 0.3 * mm),
                    "corner2" : vector(wallLo + WALL, sy1 + 0.3 * mm, zTop - cLeg)
                });
        // slope the top of the wall down at 45 degrees to the label chamfer's front ridge so it does not hide the label
        opChamfer(context, id + "dividerSlope", {
                    "entities" : qContainsPoint(qCreatedBy(id + "divider", EntityType.EDGE), vector(wallLo + WALL / 2, yRidge, zTop)),
                    "chamferType" : ChamferType.EQUAL_OFFSETS,
                    "width" : cLeg
                });
        clipToOutline(context, id + "dividerClip", qUnion([qCreatedBy(id + "divider", EntityType.BODY), qCreatedBy(id + "dividerLow", EntityType.BODY)]), cav.Lcav + 2 * lap, cav.Win + 2 * lap, cav.corner + (2 - sqrt(2)) * lap, H);
                opBoolean(context, id + "dividerUnion", {
                            "tools" : qUnion([bin, qCreatedBy(id + "divider", EntityType.BODY), qCreatedBy(id + "dividerLow", EntityType.BODY)]),
                            "operationType" : BooleanOperationType.UNION
                        });
        // fillet every inside corner where the wall meets the bin (floor, front wall, back wall, shelf underside):
        // stronger, and still self-supporting since none of them overhangs more than 45 degrees
        const yMid = sy1 - shelfW / 2;
        const zMid = zTop - cLeg - shelfW / 2;
        const zUnderside = zTop - cLeg - shelfW;
        var dividerEdges = [];
        for (var xs in [wallLo, wallLo + WALL])
        {
            for (var p in [vector(xs, yMid, zMid),                                   // shelf underside
                           vector(xs, (yFront + sy1) / 2, zFloor),                   // floor
                           vector(xs, yFront, (zFloor + zTop) / 2),                  // front wall
                           vector(xs, sy1, (zFloor + zUnderside) / 2)])              // back wall below the shelf
                dividerEdges = append(dividerEdges, qContainsPoint(qCreatedBy(id, EntityType.EDGE), p));
        }
        try silent
        {
            opFillet(context, id + "dividerFillet", {
                        "entities" : qUnion(dividerEdges),
                        "radius" : 2 * mm,
                        "tangentPropagation" : true
                    });
        }
        catch
        {
            // fall back to whichever corners fillet on their own
            for (var i = 0; i < size(dividerEdges); i += 1)
            {
                try silent
                {
                    opFillet(context, id + ("dividerFillet" ~ i), {
                                "entities" : dividerEdges[i],
                                "radius" : 2 * mm,
                                "tangentPropagation" : true
                            });
                }
            }
        }
            }
        }
        // ---- channels front to back, narrower than a bolt is long, so a bolt cannot turn sideways in one
        if (layout == BoltLayout.DIVIDERS && pack.count > 0)
        {
            const widest = max(MIN_CHANNEL, 0.85 * boltLen);
            const n = max(1, min(ceil((space.Lin + WALL) / (widest + WALL)), floor((space.Lin + WALL) / (MIN_CHANNEL + WALL))));
            const w = (space.Lin - (n - 1) * WALL) / n;
            var packs = [];
            var held = 0;
            for (var i = 0; i < n; i += 1)
            {
                const p = packFor(undefined, mergeMaps(space, { "Lin" : w, "xOff" : i * (w + WALL), "axis" : "Y" }), boltD, boltLen);
                packs = append(packs, p);
                held += p.count;
            }
            if (held == 0)
                layoutNote = " Dividers left out: this bolt is too long or too thick to lie front to back in a channel. Try the shelf along the short side.";
            else
            {
                pack = packs[0];
                morePacks = subArray(packs, 1);
                layoutNote = " " ~ n ~ " channels, " ~ roundToPrecision(w / mm, 1) ~ " mm wide." ~ (w > boltLen ? " This bolt is short enough to still turn in them." : "");
                const zLow = zFloor - lap;
                const zUnder = min(zTop - cLeg, zTop - grooveH - 0.3 * mm);   // stays below the sample's slot
                var made = [];
                for (var i = 1; i < n; i += 1)
                {
                    const x = sx0 + i * (w + WALL) - WALL;
                    walls = append(walls, x);
                    sliceAlongX(context, id + ("channel" ~ i), [vector(yFront - lap, zLow), vector(yFront - lap, zTop), vector(sy0 - cLeg, zTop), vector(sy0, zTop - cLeg),
                                    vector(sy0 + 2 * mm, zTop - cLeg), vector(sy0 + 2 * mm, zUnder), vector(yB, zUnder), vector(yB, zLow), vector(yFront - lap, zLow)], x, x + WALL);
                    made = append(made, qCreatedBy(id + ("channel" ~ i), EntityType.BODY));
                }
                if (n > 1)
                {
                    const all = qUnion(made);
                    clipToOutline(context, id + "channelClip", all, cav.Lcav + 2 * lap, cav.Win + 2 * lap, cav.corner + (2 - sqrt(2)) * lap, H);
                    if (xIns != undefined)
                    {
                        // keep the insert hole open where a wall would fill it
                        fCylinder(context, id + "channelIns", { "bottomCenter" : vector(xIns, yc, zFloor), "topCenter" : vector(xIns, yc, H), "radius" : insertD / 2 });
                        opBoolean(context, id + "channelInsCut", { "tools" : qCreatedBy(id + "channelIns", EntityType.BODY), "targets" : all, "operationType" : BooleanOperationType.SUBTRACTION });
                    }
                    opBoolean(context, id + "channelUnion", { "tools" : qUnion([bin, all]), "operationType" : BooleanOperationType.UNION });
                }
            }
        }

        // ---- halfway notch for a removable divider: a slotted rail on the front wall, and a slotted rib under the shelf.
        // The flat divider drops straight down in front of the shelf; the rib closes off the space under it.
        const xRail = DIVIDER_SLOT / 2 + 1.2 * mm;
        const yRib = sy0 - 1.7 * mm;             // front face of the rib
        var notchNote = "";
        if (definition.dividerNotch == true && (layout == undefined || layout == BoltLayout.OPEN) && pocketW == 0 * mm && pack.count > 0)
        {
            var nearHalf = space;
            nearHalf.Lin = space.Lin / 2 - xRail;
            var farHalf = nearHalf;
            farHalf.xOff = space.Lin / 2 + xRail;
            const halfPack = packFor(definition.standMode, nearHalf, boltD, boltLen);
            if (halfPack.count == 0)
                notchNote = " Divider notch left out: these parts are too long for half the bin.";
            else
            {
                notchNote = " Counted with the halfway divider notch (" ~ pack.count ~ " neat without it).";
                pack = halfPack;
                morePacks = [packFor(definition.standMode, farHalf, boltD, boltLen)];
                // in front of the shelf the rib stays below the label, even when the label is on the lower ramp
                const zRib = max(zTop - cLeg - max(0 * mm, shelfW - cLeg - RAMP_FLAT) / 2 - 1 * mm, zFloor + 2 * mm);
                const zSink = zFloor - 0.3 * mm;
                const yEnd = min(sy1 + lap, sy0 + zTop - cLeg - zSink - 0.1 * mm);
                const rk = newSketchOnPlane(context, id + "ribSk", { "sketchPlane" : plane(vector(-xRail, 0 * mm, 0 * mm), vector(1, 0, 0), vector(0, 1, 0)) });
                skPolyline(rk, "rib", { "points" : [
                                vector(yRib, zSink), vector(yRib, zRib), vector(sy0, zRib), vector(sy0, zTop - cLeg),
                                vector(yEnd, zTop - cLeg - (yEnd - sy0)), vector(yEnd, zSink), vector(yRib, zSink)
                            ] });
                skSolve(rk);
                opExtrude(context, id + "rib", { "entities" : qSketchRegion(id + "ribSk"), "direction" : vector(1, 0, 0), "endBound" : BoundingType.BLIND, "endDepth" : 2 * xRail });
                opDeleteBodies(context, id + "delRibSk", { "entities" : qCreatedBy(id + "ribSk", EntityType.BODY) });
                fCuboid(context, id + "rail", { "corner1" : vector(-xRail, yFront - 0.3 * mm, zSink), "corner2" : vector(xRail, yFront + 1.5 * mm, H) });
                const ribs = qUnion([qCreatedBy(id + "rib", EntityType.BODY), qCreatedBy(id + "rail", EntityType.BODY)]);
                fCuboid(context, id + "slotBack", { "corner1" : vector(-DIVIDER_SLOT / 2, yRib - 1 * mm, zFloor), "corner2" : vector(DIVIDER_SLOT / 2, sy0 - 0.2 * mm, H) });
                fCuboid(context, id + "slotFront", { "corner1" : vector(-DIVIDER_SLOT / 2, yFront, zFloor), "corner2" : vector(DIVIDER_SLOT / 2, yFront + 2.5 * mm, H + 1 * mm) });
                var slots = [qCreatedBy(id + "slotBack", EntityType.BODY), qCreatedBy(id + "slotFront", EntityType.BODY)];
                if (xIns != undefined && abs(xIns) < xRail + insertD / 2)
                {
                    // keep the insert hole open where the rib would fill it
                    fCylinder(context, id + "insClear", { "bottomCenter" : vector(xIns, yc, zFloor), "topCenter" : vector(xIns, yc, H), "radius" : insertD / 2 });
                    slots = append(slots, qCreatedBy(id + "insClear", EntityType.BODY));
                }
                opBoolean(context, id + "ribSlot", { "tools" : qUnion(slots), "targets" : ribs, "operationType" : BooleanOperationType.SUBTRACTION });
                opBoolean(context, id + "ribUnion", { "tools" : qUnion([bin, ribs]), "operationType" : BooleanOperationType.UNION });
                if (definition.addDivider == true)
                {
                    const y0 = yFront + 0.2 * mm;
                    const y1 = sy0 - 0.4 * mm;
                    const z0 = zFloor + 0.2 * mm;
                    const z1 = H - 0.5 * mm;
                    const cut = 2.2 * mm;                    // clears the floor fillets
                    const dk = newSketchOnPlane(context, id + "divSk", { "sketchPlane" : plane(vector(-DIVIDER / 2, 0 * mm, 0 * mm), vector(1, 0, 0), vector(0, 1, 0)) });
                    skPolyline(dk, "sheet", { "points" : [vector(y0, z1), vector(y0, z0 + cut), vector(y0 + cut, z0), vector(y1 - cut, z0), vector(y1, z0 + cut), vector(y1, z1), vector(y0, z1)] });
                    skSolve(dk);
                    opExtrude(context, id + "sheet", { "entities" : qSketchRegion(id + "divSk"), "direction" : vector(1, 0, 0), "endBound" : BoundingType.BLIND, "endDepth" : DIVIDER });
                    opDeleteBodies(context, id + "delDivSk", { "entities" : qCreatedBy(id + "divSk", EntityType.BODY) });
                    const sheet = qCreatedBy(id + "sheet", EntityType.BODY);
                    setProperty(context, { "entities" : sheet, "propertyType" : PropertyType.NAME, "value" : "Divider " ~ roundToPrecision((y1 - y0) / mm, 1) ~ " x " ~ roundToPrecision((z1 - z0) / mm, 1) ~ " mm" });
                    setProperty(context, { "entities" : sheet, "propertyType" : PropertyType.APPEARANCE, "value" : binColor(definition.binColor) });
                }
            }
        }
        var pocketNeat = 0;
        for (var p in morePacks)
            pocketNeat += p.count;
        const pocketBolts = floor(pocketNeat * definition.packingPct / 100);
    const mainEst = floor(pack.count * definition.packingPct / 100);
    const est = mainEst + pocketBolts;   // the divider pocket counts when bolts fit in it

        var capMsg = "Holds about " ~ est ~ " (neat stacking " ~ (pack.count + pocketNeat) ~ " x " ~ definition.packingPct ~ "%, fill line " ~
            roundToPrecision(definition.fillBelowRim / mm, 0) ~ " mm below the rim, " ~ (pack.standing == true ? "standing on end in stacks" : size(pack.layers) ~ " layers") ~ ").";
        if (pocketW > 0 * mm)
            capMsg = capMsg ~ " Leftover pocket " ~ roundToPrecision(pocketW / mm, 0) ~ " mm wide at the " ~ (headLeft ? "right" : "left") ~
                " end" ~ (pocketBolts > 0 ? ": about " ~ pocketBolts ~ " of these bolts lying across, included in the total (" ~ mainEst ~ " in the main compartment)." : ", too small for these bolts; use it for nuts or washers.");
        else if (layout == BoltLayout.FIT)
            capMsg = capMsg ~ " The rows already fill the bin, so it needs no wall.";
        else if (wantWall)
            capMsg = capMsg ~ (shortLeftover == undefined ? " No leftover worth dividing." :
                " Divider skipped: only " ~ roundToPrecision(max(shortLeftover, 0 * inch) / inch, 2) ~ " in is left past the bolts, under the 'Smallest leftover worth dividing' of " ~
                roundToPrecision(definition.minLeftover / inch, 2) ~ " in.");
        capMsg = capMsg ~ notchNote ~ layoutNote;
        if (definition.minCount > 0)
        {
            if (est >= definition.minCount)
                capMsg = capMsg ~ " Meets the minimum of " ~ definition.minCount ~ ".";
            else
            {
                capMsg = capMsg ~ " Short of " ~ definition.minCount ~ ".";
                if (definition.cupSize == CupSize.SMALL)
                {
                    const big = withCupSize(mergeMaps(definition, { "cupSize" : CupSize.LARGE }));
                    const dz = cupShape(big).height - H;
                    const s2 = mergeMaps(mergeMaps(space, cupCavity(big)), { "xOff" : 0 * mm, "zFill" : space.zFill + dz, "zTop" : space.zTop + dz });
                    const e2 = floor(packFor(definition.standMode, s2, boltD, boltLen).count * definition.packingPct / 100);
                    capMsg = capMsg ~ " The large cup holds about " ~ e2 ~ ".";
                }
            }
        }
        reportFeatureInfo(context, id, capMsg);

        if (definition.showPacking && pack.count > 0)
        {
            const look = { "shank" : f.dia, "headH" : f.headH, "flat" : isFlat, "bore" : definition.partBore,
                    "button" : definition.headStyle == HeadStyle.BUTTON && definition.thread != ThreadSize.CUSTOM, "flip" : !headLeft };
            // the sample lies in its slot on the shelf
            drawPart(context, id + "sample", vector(xStart + dir * definition.lengthClearance / 2, yc, zTop + zLift), vector(dir, 0, 0), boltLen, boltD, look);
            drawPacking(context, id, concatenateArrays([[pack], morePacks]), boltD, boltLen, sx0, yFront, look);
        }

        // ---- label on the chamfer face, reading from the front
        var labelInlay = undefined;
        // a blank label falls back to the automatic one, so a configured Part Studio labels every size
        const desc = (definition.description != "") ? definition.description : defaultLabel(definition);
        if (definition.engrave && desc != "")
        {
            const nC = vector(0, -1, 1) / sqrt(2);
            const upSlope = vector(0, 1, 1) / sqrt(2);
            const qtyText = definition.labelQty ? "(qty " ~ est ~ ")" : "";
            const partsText = (definition.partNumbers is string) ? definition.partNumbers : "";   // passed in by the spacer bin
            const words = labelWords(desc, qtyText, partsText);

            // Front: the 45-degree chamfer along the whole shelf front.
            const front = {
                    "textPlane" : plane(vector(sx0 + TEXT_MARGIN, sy0, zTop - cLeg) + upSlope * (1 * mm), nC, vector(1, 0, 0)),
                    "bandLen" : (sx1 - sx0) - 2 * TEXT_MARGIN,
                    "bandH" : definition.chamferWidth - 2 * mm
                };

            // Beside: the stretch of shelf past the sample (between the groove end and the insert hole, the end
            // wall or the divider) ramped at 45 degrees from the shelf's underside up to a flat at the back, like
            // the bearing bin's chamfered label strip. The ramp is parallel to the front chamfer but set back,
            // so its face is much taller: it meets the 45-degree underside at a new, lower front ridge.
            const RAMP_GAP = 3 * mm;      // solid left between the ramp and the groove, insert or divider
            var fx0 = headLeft ? xShankEnd + RAMP_GAP : ((xIns != undefined) ? xIns + cbD / 2 + INSERT_WALL : sx0);
            var fx1 = headLeft ? ((xIns != undefined) ? xIns - cbD / 2 - INSERT_WALL : sx1) : xShankEnd - RAMP_GAP;
            if (definition.binHeight == BinHeight.BOTTOM)
            {
                // the ramp reaches 1 mm from the inner back wall, so it stops short of the cut corners
                fx0 = max(fx0, sx0 + cav.corner - (RAMP_FLAT - 1 * mm));
                fx1 = min(fx1, sx1 - cav.corner + (RAMP_FLAT - 1 * mm));
            }
            if (dividerX != undefined && dividerX + WALL + RAMP_GAP > fx0 && dividerX - WALL - RAMP_GAP < fx1)
            {
                // the divider wall stands in the stretch: keep the longer side of it
                const leftLen = (dividerX - WALL - RAMP_GAP) - fx0;
                const rightLen = fx1 - (dividerX + WALL + RAMP_GAP);
                if (leftLen >= rightLen)
                    fx1 = dividerX - WALL - RAMP_GAP;
                else
                    fx0 = dividerX + WALL + RAMP_GAP;
            }
            // channel walls cut the stretch up: keep its longest piece
            var from = fx0;
            var longest = [fx0, size(walls) == 0 ? fx1 : fx0];
            for (var wall in append(walls, fx1 + RAMP_GAP))
            {
                const to = min(wall - RAMP_GAP, fx1);
                if (size(walls) > 0 && to - from > longest[1] - longest[0])
                    longest = [from, to];
                from = max(from, wall + WALL + RAMP_GAP);
            }
            fx0 = longest[0];
            fx1 = longest[1];
            const rampK = shelfW - cLeg - RAMP_FLAT;              // how far the ramp sits behind the front chamfer
            const rampDrop = min(cLeg + rampK / 2, zTop - FLOOR);      // a thin bottom runs out of height: stop at the floor
            const rampYR = sy1 - RAMP_FLAT - rampDrop;                 // new front ridge, on the underside
            const rampZR = zTop - rampDrop;
            const rampFace = rampDrop * sqrt(2);                  // length of the ramp face up the slope
            var beside = undefined;
            if (rampK > 0 * mm && fx1 - fx0 - 2 * TEXT_MARGIN >= 20 * mm)
                beside = {
                        "textPlane" : plane(vector(fx0 + TEXT_MARGIN, rampYR, rampZR) + upSlope * (2.5 * mm), nC, vector(1, 0, 0)),
                        "bandLen" : fx1 - fx0 - 2 * TEXT_MARGIN,
                        "bandH" : rampFace - 3.5 * mm
                    };

            // Auto picks whichever spot gives clearly bigger letters (by the layout estimate).
            var band = front;
            const placement = (definition.labelPlacement is LabelPlacement) ? definition.labelPlacement : LabelPlacement.AUTO;
            if (beside != undefined)
            {
                const hFront = bestLayout(words, front.bandLen, front.bandH, definition.textHeight).h;
                const hBeside = bestLayout(words, beside.bandLen, beside.bandH, definition.textHeight).h;
                if (placement == LabelPlacement.BESIDE || (placement == LabelPlacement.AUTO && hBeside >= 1.15 * hFront))
                    band = beside;
            }
            else if (placement == LabelPlacement.BESIDE)
                reportFeatureWarning(context, id, "No room beside the sample for the label; it went on the front chamfer.");

            if (band == beside)
            {
                const rk = newSketchOnPlane(context, id + "rampSk", { "sketchPlane" : plane(vector(fx0, 0 * mm, 0 * mm), vector(1, 0, 0), vector(0, 1, 0)) });
                skPolyline(rk, "ramp", { "points" : [
                        vector(rampYR, rampZR),
                        vector(sy1 - RAMP_FLAT + 1 * mm, zTop + 1 * mm),
                        vector(sy0 - 0.5 * mm, zTop + 1 * mm),
                        vector(sy0 - 0.5 * mm, rampZR),
                        vector(rampYR, rampZR)
                    ] });
                skSolve(rk);
                opExtrude(context, id + "ramp", {
                        "entities" : qSketchRegion(id + "rampSk"),
                        "direction" : vector(1, 0, 0),
                        "endBound" : BoundingType.BLIND,
                        "endDepth" : fx1 - fx0
                    });
                opBoolean(context, id + "rampCut", { "tools" : qCreatedBy(id + "ramp", EntityType.BODY), "targets" : bin, "operationType" : BooleanOperationType.SUBTRACTION });
                opDeleteBodies(context, id + "delRampSk", { "entities" : qCreatedBy(id + "rampSk", EntityType.BODY) });
            }

            const lab = engraveLabel(context, id, bin, {
                    "textPlane" : band.textPlane,
                    "bandLen" : band.bandLen,
                    "bandH" : band.bandH,
                    "cutDir" : -nC,
                    "maxHeight" : definition.textHeight,
                    "depth" : definition.textDepth,
                    "desc" : desc,
                    "qty" : qtyText,
                    "parts" : (definition.partNumbers is string) ? definition.partNumbers : "",   // passed in by the spacer bin
                    "inlay" : definition.labelInlay == true,
                    "name" : desc,
                    "inlayColor" : (definition.labelInlay == true) ? inlayColor(definition.inlayColor) : color(0.97, 0.97, 0.97)
                });
            labelInlay = lab.inlay;
            if (lab.note != "")
                reportFeatureInfo(context, id, capMsg ~ lab.note);
        }

        // ---- name
        var name = "DeWalt Fastener Bin";
        if (desc != "")
            name = name ~ " " ~ desc;
        name = name ~ " " ~ round(definition.cupLength / mm) ~ "x" ~ round(definition.cupWidth / mm);
        if (definition.binHeight != BinHeight.FULL)
            name = name ~ (definition.binHeight == BinHeight.TOP ? " thin top" : " thin bottom");
        setProperty(context, { "entities" : bin, "propertyType" : PropertyType.NAME, "value" : name });

        // the inlay joins the bin's composite part (made up front), so one part inserts and exports both
        if (binComposite != undefined)
        {
            if (labelInlay != undefined)
                opModifyCompositePart(context, id + "addLabel", { "composite" : binComposite, "toAdd" : labelInlay, "toRemove" : qNothing() });
            setProperty(context, { "entities" : binComposite, "propertyType" : PropertyType.NAME, "value" : name });
            if (labelInlay != undefined)
            {
                // re-apply after joining the composite; the join can reset the appearance
                setProperty(context, { "entities" : labelInlay, "propertyType" : PropertyType.APPEARANCE, "value" : inlayColor(definition.inlayColor) });
            }
        }
    });

/** Inside of the cup: Lcav along the shelf, Win front to back, and the leg of its cut corners. Lin is the compartment length. */
function cupCavity(definition is map) returns map
{
    const cup = cupShape(definition);
    const onLong = definition.shelfSide == ShelfSide.LONG;
    const inset = 2 * (cup.baseInset + WALL);
    const len = (onLong ? cup.length : cup.width) - inset;
    return { "Lin" : len, "Lcav" : len, "Win" : (onLong ? cup.width : cup.length) - inset, "corner" : cup.baseCorner - (2 - sqrt(2)) * WALL };
}

/** True when a w x h cell at (x, y) from the compartment's front left clears the cup's cut corners. */
function clearsCorners(s is map, x is ValueWithUnits, y is ValueWithUnits, w is ValueWithUnits, h is ValueWithUnits) returns boolean
{
    const xc = s.xOff + x;
    return min(xc, s.Lcav - xc - w) + min(y, s.Win - y - h) >= s.corner - 0.01 * millimeter;
}

/** Cells of an nx by ny block starting at (x, y) that clear the cut corners. */
function clearCells(s is map, x is ValueWithUnits, y is ValueWithUnits, w is ValueWithUnits, h is ValueWithUnits, nx is number, ny is number) returns number
{
    var n = nx * ny;
    for (var i = 0; i < nx; i += 1)
    {
        const xc = s.xOff + x + i * w;
        if (min(xc, s.Lcav - xc - w) >= s.corner)
            continue;   // column is away from both ends, so no corner reaches it
        for (var j = 0; j < ny; j += 1)
            if (!clearsCorners(s, x + i * w, y + j * h, w, h))
                n -= 1;
    }
    return n;
}

/** How far the shelf reaches forward from the inner back wall at height z (0 below its underside). */
function shelfIntrusion(s is map, z is ValueWithUnits) returns ValueWithUnits
{
    const zBottom = s.zTop - s.shelfDrop;   // underside meets the back wall
    if (z <= zBottom)
        return 0 * meter;
    const zRidge = s.zTop - s.cLeg;         // front ridge
    if (z >= zRidge)
        return s.shelfW;
    return s.shelfW - (zRidge - z);
}

/**
 * Neat stacking: layers from the floor up, each layer the orientation with the most bolts, lying along
 * the shelf (X) or across the bin (Y). The free depth of a layer is the inner depth minus the shelf's
 * intrusion at the layer's top.
 */
// Picks lying or standing per mode: undefined/"LYING" = lying only, "STANDING", or "AUTO" = whichever holds more.
function packFor(mode, s is map, d is ValueWithUnits, len is ValueWithUnits) returns map
{
    if (mode == "STANDING")
        return packStanding(s, d, len);
    const lying = packBolts(s, d, len);
    if (mode == "AUTO")
    {
        const st = packStanding(s, d, len);
        if (st.count > lying.count)
            return st;
    }
    return lying;
}

// Upright stacks (spacers standing on end) on a square grid of d x d cells: rows from the front, each
// row as tall as the fill line or, under the shelf, the 45-degree underside at the row's back edge allows.
function packStanding(s is map, d is ValueWithUnits, t is ValueWithUnits) returns map
{
    const nCols = floor(s.Lin / d);
    var rows = [];
    var count = 0;
    var k = 0;
    while (nCols > 0 && (k + 1) * d <= s.Win)
    {
        const g = s.Win - (k + 1) * d;   // gap from the row's back edge to the back wall
        var ceiling = s.zFill;
        if (g < s.shelfW)
            ceiling = min(ceiling, s.zTop - s.shelfDrop + g);
        const n = max(floor((ceiling - s.zFloor) / t), 0);
        rows = append(rows, n);
        count += clearCells(s, 0 * meter, k * d, d, d, nCols, 1) * n;
        k += 1;
    }
    return { "count" : count, "layers" : [], "standing" : true, "rows" : rows, "nCols" : nCols, "zFloor" : s.zFloor, "space" : s };
}

// s.axis: undefined = mixed directions, "X" or "Y" = all of them that way, "SAME" = whichever one way holds more.
function packBolts(s is map, d is ValueWithUnits, len is ValueWithUnits) returns map
{
    if (s.axis == "SAME")
    {
        const px = packBolts(mergeMaps(s, { "axis" : "X" }), d, len);
        const py = packBolts(mergeMaps(s, { "axis" : "Y" }), d, len);
        return py.count > px.count ? py : px;
    }
    var layers = [];
    var count = 0;
    var z = s.zFloor;
    var guard = 0;
    while (guard < 300)
    {
        guard += 1;
        if (z + d > s.zFill)
            break;
        const D = s.Win - shelfIntrusion(s, z + d);
        var best = undefined;
        for (var axis in (s.axis == undefined ? ["X", "Y"] : [s.axis]))
        {
            // primary orientation fills the layer; the strip it leaves is filled crosswise
            var nx = 0;
            var ny = 0;
            var snx = 0;
            var sny = 0;
            if (axis == "X")
            {
                nx = floor(s.Lin / len);
                ny = floor(D / d);
                snx = floor((s.Lin - nx * len) / d);   // crosswise bolts in the strip at the end
                sny = floor(D / len);
            }
            else
            {
                nx = floor(s.Lin / d);
                ny = floor(D / len);
                snx = floor(s.Lin / len);              // lengthwise bolts in the strip at the back
                sny = floor((D - ny * len) / d);
            }
            if (nx * ny <= 0 || s.axis != undefined)
            {
                snx = 0;
                sny = 0;
            }
            const n = axis == "X" ?
                clearCells(s, 0 * meter, 0 * meter, len, d, nx, ny) + clearCells(s, nx * len, 0 * meter, d, len, snx, sny) :
                clearCells(s, 0 * meter, 0 * meter, d, len, nx, ny) + clearCells(s, 0 * meter, ny * len, len, d, snx, sny);
            if (n <= 0)
                continue;
            if (best == undefined || n > best.n)
                best = { "h" : d, "axis" : axis, "nx" : nx, "ny" : ny, "snx" : snx, "sny" : sny, "n" : n, "D" : D, "z" : z };
        }
        if (best == undefined)
            break;
        layers = append(layers, best);
        count += best.n;
        z += d;
    }
    return { "count" : count, "layers" : layers, "space" : s };
}

/** One bolt or spacer: head end at `from`, pointing along `along`. A bore makes it a spacer. */
function drawPart(context is Context, id is Id, from is Vector, along is Vector, len is ValueWithUnits, d is ValueWithUnits, look is map)
{
    const r = d / 2 * 0.98;
    const l = len * 0.97;
    const part = qUnion([qCreatedBy(id + "body", EntityType.BODY), qCreatedBy(id + "shank", EntityType.BODY)]);
    if (look.headH <= 0 * millimeter || look.headH >= l || look.shank >= d)
        fCylinder(context, id + "body", { "bottomCenter" : from, "topCenter" : from + along * l, "radius" : r });
    else
    {
        if (look.flat)
            fCone(context, id + "body", { "bottomCenter" : from, "topCenter" : from + along * look.headH, "bottomRadius" : r, "topRadius" : look.shank / 2 });
        else
            fCylinder(context, id + "body", { "bottomCenter" : from, "topCenter" : from + along * look.headH, "radius" : r });
        fCylinder(context, id + "shank", { "bottomCenter" : from + along * (look.headH / 2), "topCenter" : from + along * l, "radius" : look.shank / 2 });
        opBoolean(context, id + "join", { "tools" : part, "operationType" : BooleanOperationType.UNION });
        if (look.button == true)   // domed head
        {
            try silent
            {
                opFillet(context, id + "dome", { "entities" : qContainsPoint(qOwnedByBody(part, EntityType.EDGE), from + perpendicularVector(along) * r), "radius" : look.headH * 0.8 });
            }
        }
        fCylinder(context, id + "drive", { "bottomCenter" : from - along * millimeter, "topCenter" : from + along * (look.headH * 0.55), "radius" : look.shank * 0.4 });
        opBoolean(context, id + "driveCut", { "tools" : qCreatedBy(id + "drive", EntityType.BODY), "targets" : part, "operationType" : BooleanOperationType.SUBTRACTION });
    }
    if (look.bore != undefined)
    {
        fCylinder(context, id + "bore", { "bottomCenter" : from - along * millimeter, "topCenter" : from + along * (len + millimeter), "radius" : look.bore / 2 });
        opBoolean(context, id + "boreCut", { "tools" : qCreatedBy(id + "bore", EntityType.BODY), "targets" : part, "operationType" : BooleanOperationType.SUBTRACTION });
    }
}

/** The estimated load and the sample in its slot, as one closed composite part separate from the bin. */
function drawPacking(context is Context, id is Id, packs is array, d is ValueWithUnits, len is ValueWithUnits,
                     xLeft is ValueWithUnits, yFront is ValueWithUnits, look is map)
{
    var all = [qCreatedBy(id + "sample", EntityType.BODY)];
    var count = 0;
    var k = 0;
    for (var pack in packs)
    {
        if (pack.count == 0)
            continue;
        const r = drawPackBlocks(context, id, pack, d, len, xLeft + pack.space.xOff, yFront, k, look);
        all = concatenateArrays([all, r.all]);
        count += pack.count;
        k = r.k;
    }
    const bodies = qBodyType(qUnion(all), BodyType.SOLID);
    const steel = color(0.62, 0.64, 0.67);
    setProperty(context, { "entities" : bodies, "propertyType" : PropertyType.APPEARANCE, "value" : steel });
    opCreateCompositePart(context, id + "packing", { "bodies" : bodies, "closed" : true });
    const group = qCreatedBy(id + "packing", EntityType.BODY);
    setProperty(context, { "entities" : group, "propertyType" : PropertyType.APPEARANCE, "value" : steel });
    setProperty(context, { "entities" : group, "propertyType" : PropertyType.NAME, "value" : "Parts shown (" ~ count ~ " and the sample) - not for printing" });
}

/** Cylinders for one packing, layer by layer: a block in the primary orientation, then the crosswise block in the strip. */
function drawPackBlocks(context is Context, id is Id, pack is map, d is ValueWithUnits, len is ValueWithUnits,
                        xStart is ValueWithUnits, yFront is ValueWithUnits, kStart is number, look is map) returns map
{
    const mm = millimeter;
    const l = len * 0.97;
    if (pack.standing == true)
    {
        // one part, patterned into upright stacks
        var kk = kStart;
        var stacks = [];
        var at = [];
        for (var row = 0; row < size(pack.rows); row += 1)
            for (var c = 0; c < pack.nCols; c += 1)
                if (clearsCorners(pack.space, c * d, row * d, d, d))
                    for (var i = 0; i < pack.rows[row]; i += 1)
                        at = append(at, vector(xStart + (c + 0.5) * d, yFront + (row + 0.5) * d, pack.zFloor + (i + 0.015) * len));
        if (size(at) > 0)
        {
            const seed = id + ("stack" ~ kk);
            drawPart(context, seed, at[0], vector(0, 0, 1), len, d, look);
            stacks = [qCreatedBy(seed, EntityType.BODY)];
            var moves = [];
            var ids = [];
            for (var i = 1; i < size(at); i += 1)
            {
                moves = append(moves, transform(at[i] - at[0]));
                ids = append(ids, "s" ~ i);
            }
            if (size(moves) > 0)
            {
                opPattern(context, id + ("stackPat" ~ kk), { "entities" : qCreatedBy(seed, EntityType.BODY), "transforms" : moves, "instanceNames" : ids });
                stacks = append(stacks, qCreatedBy(id + ("stackPat" ~ kk), EntityType.BODY));
            }
            kk += 1;
        }
        return { "all" : stacks, "k" : kk };
    }
    var k = kStart;
    var all = [];
    for (var L in pack.layers)
    {
        var blocks = [];
        if (L.axis == "X")
        {
            blocks = append(blocks, { "along" : "X", "x" : xStart, "y" : yFront, "nx" : L.nx, "ny" : L.ny });
            if (L.snx * L.sny > 0)
                blocks = append(blocks, { "along" : "Y", "x" : xStart + L.nx * len, "y" : yFront, "nx" : L.snx, "ny" : L.sny });
        }
        else
        {
            blocks = append(blocks, { "along" : "Y", "x" : xStart, "y" : yFront, "nx" : L.nx, "ny" : L.ny });
            if (L.snx * L.sny > 0)
                blocks = append(blocks, { "along" : "X", "x" : xStart, "y" : yFront + L.ny * len, "nx" : L.snx, "ny" : L.sny });
        }
        for (var B in blocks)
        {
            var first;
            var axisA;
            var axisB;
            if (B.along == "X")
            {
                first = { "a" : vector(B.x + (len - l) / 2, B.y + d / 2, L.z + d / 2), "b" : vector(B.x + (len + l) / 2, B.y + d / 2, L.z + d / 2) };
                axisA = vector(len, 0 * mm, 0 * mm);
                axisB = vector(0 * mm, d, 0 * mm);
            }
            else
            {
                first = { "a" : vector(B.x + d / 2, B.y + (len - l) / 2, L.z + d / 2), "b" : vector(B.x + d / 2, B.y + (len + l) / 2, L.z + d / 2) };
                axisA = vector(d, 0 * mm, 0 * mm);
                axisB = vector(0 * mm, len, 0 * mm);
            }
            const cylId = id + ("pack" ~ k);
            if (look.flip && B.along == "X")   // heads at the same end as the sample's
                first = { "a" : first.b, "b" : first.a };
            drawPart(context, cylId, first.a, normalize(first.b - first.a), len, d, look);
            const cw = B.along == "X" ? len : d;
            const ch = B.along == "X" ? d : len;
            var transforms = [];
            var names = [];
            for (var i = 0; i < B.nx; i += 1)
            {
                for (var j = 0; j < B.ny; j += 1)
                {
                    if ((i == 0 && j == 0) || !clearsCorners(pack.space, B.x - xStart + i * cw, B.y - yFront + j * ch, cw, ch))
                        continue;
                    transforms = append(transforms, transform(axisA * i + axisB * j));
                    names = append(names, "p" ~ k ~ "_" ~ i ~ "_" ~ j);
                }
            }
            if (size(transforms) > 0)
            {
                opPattern(context, id + ("packPat" ~ k), { "entities" : qCreatedBy(cylId, EntityType.BODY), "transforms" : transforms, "instanceNames" : names });
                all = append(all, qCreatedBy(id + ("packPat" ~ k), EntityType.BODY));
            }
            // the first cylinder is only the pattern's seed when it would sit in a cut corner
            if (clearsCorners(pack.space, B.x - xStart, B.y - yFront, cw, ch))
                all = append(all, qCreatedBy(cylId, EntityType.BODY));
            else
                opDeleteBodies(context, id + ("packSeed" ~ k), { "entities" : qCreatedBy(cylId, EntityType.BODY) });
            k += 1;
        }
    }
    return { "all" : all, "k" : k };
}

function resolveFastener(definition is map) returns map
{
    if (definition.thread == ThreadSize.CUSTOM)
        return { "dia" : definition.customDia, "headD" : definition.customHeadD, "headH" : definition.customHeadH,
                 "insertHole" : definition.customInsertHole, "insertLen" : definition.customInsertLen };
    const t = THREADS[definition.thread];
    const u = t.metric ? millimeter : inch;
    var headD = t.socketD;
    var headH = t.socketH;
    if (definition.headStyle == HeadStyle.BUTTON)
    {
        headD = t.buttonD;
        headH = t.buttonH;
    }
    else if (definition.headStyle == HeadStyle.FLAT)
    {
        headD = t.flatD;
        headH = t.flatH;
    }
    return { "dia" : t.dia * u, "headD" : headD * u, "headH" : headH * u, "insertHole" : t.insertHole * u, "insertLen" : t.insertLen * u };
}

function headAbbrev(style) returns string
{
    if (style == HeadStyle.BUTTON)
        return "BHCS";
    if (style == HeadStyle.FLAT)
        return "FHCS";
    return "SHCS";
}

function defaultLabel(definition is map) returns string
{
    if (definition.thread == undefined || definition.boltLength == undefined)
        return "";
    if (definition.thread == ThreadSize.CUSTOM)
    {
        if (definition.customName == undefined || definition.customName == "")
            return "";
        const chars = splitIntoCharacters(definition.customName);
        const metric = chars[0] == "M" || chars[0] == "m";
        return definition.customName ~ " x " ~ lengthText(definition.boltLength, metric);
    }
    const t = THREADS[definition.thread];
    return t.label ~ " x " ~ lengthText(definition.boltLength, t.metric) ~ " " ~ headAbbrev(definition.headStyle);
}

function lengthText(len is ValueWithUnits, metric is boolean) returns string
{
    if (metric)
        return roundToPrecision(len / millimeter, 0) ~ "mm";
    return roundToPrecision(len / inch, 3) ~ "\"";
}

/** Prefill the label from thread, head and length; follow them unless the user typed their own. */
export function fastenerBinEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean) returns map
{
    definition = startCustomCup(oldDefinition, definition);
    const newLabel = defaultLabel(definition);
    if (oldDefinition == {} || oldDefinition.thread == undefined)
    {
        if (definition.description == undefined || definition.description == "")
            definition.description = newLabel;
        return definition;
    }
    const oldLabel = defaultLabel(oldDefinition);
    if (oldLabel != newLabel)
    {
        if (definition.description == undefined || definition.description == "" || definition.description == oldLabel)
            definition.description = newLabel;
    }
    return definition;
}

// =====================================================================================================
// DeWalt Spacer Bin
// -----------------------------------------------------------------------------------------------------
// The fastener bin with a spacer in place of a bolt: a full-length half-round groove on the shelf for
// a sample spacer (no head pocket, no insert hole), the label on the 45-degree chamfer in front of it,
// and the same capacity estimate and optional divider. The groove is centred in the shelf's top band
// with TEXT_MARGIN (2 mm, 0.079 in) of shelf on each side of it, so long spacers (up to 2 in and more)
// fit as long as the shelf is long enough.
// Sizes: WCP hex spacers ("Hex Washers" drawing): 1/2" hex = 0.768" OD, 3/8" hex = 0.625" OD.
// =====================================================================================================

export enum SpacerSize
{
    annotation { "Name" : "1/2\" hex (0.768\" OD, WCP-0786 to 0792)" }
    HEX_1_2,
    annotation { "Name" : "3/8\" hex (0.625\" OD, WCP-0955 to 0961)" }
    HEX_3_8,
    annotation { "Name" : "Custom" }
    CUSTOM
}

export enum SpacerOrientation
{
    annotation { "Name" : "Auto (whichever holds more)" }
    AUTO,
    annotation { "Name" : "Lying down" }
    LYING,
    annotation { "Name" : "Standing on end (stacks)" }
    STANDING
}

// WCP plastic hex spacers ("Hex Washers" drawing; part numbers from wcproducts.com/products/plastic-washers):
// 1/2" hex ID x 3/4" OD (0.768" on the drawing) and 3/8" hex ID x 5/8" OD (0.625"), each 1/32" to 2" wide.
export enum SpacerPart
{
    annotation { "Name" : "1/2\" hex x 1/32\" (WCP-0786)" }
    HEX12_1_32,
    annotation { "Name" : "1/2\" hex x 1/16\" (WCP-0787)" }
    HEX12_1_16,
    annotation { "Name" : "1/2\" hex x 1/8\" (WCP-0788)" }
    HEX12_1_8,
    annotation { "Name" : "1/2\" hex x 1/4\" (WCP-0789)" }
    HEX12_1_4,
    annotation { "Name" : "1/2\" hex x 1/2\" (WCP-0790)" }
    HEX12_1_2,
    annotation { "Name" : "1/2\" hex x 1\" (WCP-0791)" }
    HEX12_1,
    annotation { "Name" : "1/2\" hex x 2\" (WCP-0792)" }
    HEX12_2,
    annotation { "Name" : "3/8\" hex x 1/32\" (WCP-0955)" }
    HEX38_1_32,
    annotation { "Name" : "3/8\" hex x 1/16\" (WCP-0956)" }
    HEX38_1_16,
    annotation { "Name" : "3/8\" hex x 1/8\" (WCP-0957)" }
    HEX38_1_8,
    annotation { "Name" : "3/8\" hex x 1/4\" (WCP-0958)" }
    HEX38_1_4,
    annotation { "Name" : "3/8\" hex x 1/2\" (WCP-0959)" }
    HEX38_1_2,
    annotation { "Name" : "3/8\" hex x 1\" (WCP-0960)" }
    HEX38_1,
    annotation { "Name" : "3/8\" hex x 2\" (WCP-0961)" }
    HEX38_2,
    annotation { "Name" : "Custom" }
    CUSTOM
}

const SPACERS = {
    (SpacerPart.HEX12_1_32) : { "half" : true, "len" : 0.03125, "lenText" : "1/32", "pn" : "WCP-0786" },
    (SpacerPart.HEX12_1_16) : { "half" : true, "len" : 0.0625, "lenText" : "1/16", "pn" : "WCP-0787" },
    (SpacerPart.HEX12_1_8) : { "half" : true, "len" : 0.125, "lenText" : "1/8", "pn" : "WCP-0788" },
    (SpacerPart.HEX12_1_4) : { "half" : true, "len" : 0.25, "lenText" : "1/4", "pn" : "WCP-0789" },
    (SpacerPart.HEX12_1_2) : { "half" : true, "len" : 0.5, "lenText" : "1/2", "pn" : "WCP-0790" },
    (SpacerPart.HEX12_1) : { "half" : true, "len" : 1, "lenText" : "1", "pn" : "WCP-0791" },
    (SpacerPart.HEX12_2) : { "half" : true, "len" : 2, "lenText" : "2", "pn" : "WCP-0792" },
    (SpacerPart.HEX38_1_32) : { "half" : false, "len" : 0.03125, "lenText" : "1/32", "pn" : "WCP-0955" },
    (SpacerPart.HEX38_1_16) : { "half" : false, "len" : 0.0625, "lenText" : "1/16", "pn" : "WCP-0956" },
    (SpacerPart.HEX38_1_8) : { "half" : false, "len" : 0.125, "lenText" : "1/8", "pn" : "WCP-0957" },
    (SpacerPart.HEX38_1_4) : { "half" : false, "len" : 0.25, "lenText" : "1/4", "pn" : "WCP-0958" },
    (SpacerPart.HEX38_1_2) : { "half" : false, "len" : 0.5, "lenText" : "1/2", "pn" : "WCP-0959" },
    (SpacerPart.HEX38_1) : { "half" : false, "len" : 1, "lenText" : "1", "pn" : "WCP-0960" },
    (SpacerPart.HEX38_2) : { "half" : false, "len" : 2, "lenText" : "2", "pn" : "WCP-0961" }
};

annotation { "Feature Type Name" : "DeWalt Spacer Bin",
        "Editing Logic Function" : "spacerBinEditLogic",
        "Feature Type Description" : "DeWalt organizer cup for shaft spacers, with a sample spacer groove, an engraved label and a capacity estimate." }
export const dewaltSpacerBin = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        cupSizePredicate(definition);
        annotation { "Name" : "Shelf runs along", "Default" : ShelfSide.LONG, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.shelfSide is ShelfSide;
        annotation { "Name" : "Show the parts in the bin", "Default" : false }
        definition.showPacking is boolean;
        annotation { "Name" : "Notch for a thin divider at the halfway point", "Default" : false }
        definition.dividerNotch is boolean;
        if (definition.dividerNotch)
        {
            annotation { "Name" : "Add the divider as a separate part", "Default" : false }
            definition.addDivider is boolean;
        }

        annotation { "Name" : "Spacer", "Default" : SpacerPart.HEX12_1_4, "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.SHOW_LABEL] }
        definition.spacerPart is SpacerPart;
        if (definition.spacerPart == SpacerPart.CUSTOM)
        {
            annotation { "Name" : "Spacer size", "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.SHOW_LABEL] }
            definition.spacer is SpacerSize;
            if (definition.spacer == SpacerSize.CUSTOM)
            {
                annotation { "Name" : "Outside diameter" }
                isLength(definition.customOD, { (inch) : [0.1, 0.75, 3] } as LengthBoundSpec);
                annotation { "Name" : "Size for the label (e.g. 1/2\" round)" }
                definition.customName is string;
            }
            annotation { "Name" : "Spacer length", "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE] }
            isLength(definition.spacerLength, { (inch) : [0.02, 0.25, 6] } as LengthBoundSpec);
        }
        annotation { "Name" : "Orientation for the count", "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.SHOW_LABEL] }
        definition.orientation is SpacerOrientation;
        annotation { "Name" : "Label text (blank = automatic)" }
        definition.labelOverride is string;
        annotation { "Name" : "Add estimated quantity to the label", "Default" : true }
        definition.labelQty is boolean;
        annotation { "Name" : "Engrave label", "Default" : true }
        definition.engrave is boolean;
        if (definition.engrave)
        {
            annotation { "Name" : "Label placement", "Default" : LabelPlacement.AUTO, "UIHint" : [UIHint.SHOW_LABEL] }
            definition.labelPlacement is LabelPlacement;
            annotation { "Name" : "Add the WCP part number to the label", "Default" : true }
            definition.addPartNumber is boolean;
            annotation { "Name" : "Label as inlay part (multi-color printing)", "Default" : false }
            definition.labelInlay is boolean;
            if (definition.labelInlay)
            {
                annotation { "Name" : "Label inlay color", "Default" : InlayColor.WHITE, "UIHint" : [UIHint.SHOW_LABEL] }
                definition.inlayColor is InlayColor;
            }
        }
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;

        annotation { "Group Name" : "Capacity", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Minimum count to hold (0 = just report)" }
            isInteger(definition.minCount, { (unitless) : [0, 0, 5000] } as IntegerBoundSpec);
            annotation { "Name" : "Packing efficiency, % of neat stacking" }
            isInteger(definition.packingPct, { (unitless) : [10, 100, 100] } as IntegerBoundSpec);
            annotation { "Name" : "Fill line below the rim" }
            isLength(definition.fillBelowRim, { (millimeter) : [0, 0, 60], (inch) : 0 } as LengthBoundSpec);
            annotation { "Name" : "Divider for leftover space", "Default" : false }
            definition.divideLeftover is boolean;
            if (definition.divideLeftover)
            {
                annotation { "Name" : "Smallest leftover worth dividing" }
                isLength(definition.minLeftover, { (millimeter) : [5, 15, 60], (inch) : 0.6 } as LengthBoundSpec);
            }
        }

        annotation { "Group Name" : "Clearances and sizes", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Groove clearance (on diameter)" }
            isLength(definition.grooveClearance, { (inch) : [0, 0.005, 0.05], (millimeter) : 0.13 } as LengthBoundSpec);
            annotation { "Name" : "Length clearance" }
            isLength(definition.lengthClearance, { (inch) : [0, 0.03, 0.25], (millimeter) : 0.75 } as LengthBoundSpec);
            annotation { "Name" : "Label chamfer width" }
            isLength(definition.chamferWidth, { (inch) : [0.2, 0.35, 0.75], (millimeter) : 9 } as LengthBoundSpec);
            annotation { "Name" : "Extra shelf width" }
            isLength(definition.extraShelf, { (millimeter) : [0, 0, 20], (inch) : 0 } as LengthBoundSpec);
            annotation { "Name" : "Text height" }
            isLength(definition.textHeight, { (inch) : [0.1, 0.45, 0.5], (millimeter) : 11 } as LengthBoundSpec);
            annotation { "Name" : "Text depth" }
            isLength(definition.textDepth, { (inch) : [0.02, 0.06, 0.2], (millimeter) : 1.5 } as LengthBoundSpec);
        }
    }
    {
        definition = withCupSize(definition);
        var od = 0.768 * inch;
        var sizeName = "0.5\" hex";
        var bore = 0.5 * inch;   // only for drawing the spacers
        var spacerLen = 0.25 * inch;
        var partNo = "";
        if (definition.spacerPart == SpacerPart.CUSTOM)
        {
            if (definition.spacer == SpacerSize.HEX_3_8)
            {
                od = 0.625 * inch;
                bore = 0.375 * inch;
                sizeName = "0.375\" hex";
            }
            else if (definition.spacer == SpacerSize.CUSTOM)
            {
                od = definition.customOD;
                bore = od / 2;
                sizeName = definition.customName == "" ? roundToPrecision(od / inch, 3) ~ "\" OD" : definition.customName;
            }
            spacerLen = definition.spacerLength;
        }
        else
        {
            const s = SPACERS[definition.spacerPart];
            od = s.half ? 0.768 * inch : 0.625 * inch;
            bore = s.half ? 0.5 * inch : 0.375 * inch;
            sizeName = s.half ? "1/2\" hex" : "3/8\" hex";
            spacerLen = s.len * inch;
            partNo = s.pn;
        }
        var label = definition.labelOverride;
        if (label == "")
        {
            if (definition.spacerPart == SpacerPart.CUSTOM)
                label = sizeName ~ " spacer x " ~ roundToPrecision(spacerLen / inch, 5) ~ "\"";
            else
                label = sizeName ~ " x " ~ SPACERS[definition.spacerPart].lenText ~ "\" spacer";
        }

        // a spacer is a headless bolt whose shank is the spacer's outside diameter; no insert hole
        var fb = {
            "cupSize" : definition.cupSize, "shelfSide" : definition.shelfSide,
            "binHeight" : definition.binHeight, "splitHeight" : definition.splitHeight,
            "dividerNotch" : definition.dividerNotch, "addDivider" : definition.dividerNotch && definition.addDivider == true,
            "partBore" : bore, "boltLayout" : BoltLayout.OPEN,
            "cupLength" : definition.cupLength,
            "cupWidth" : definition.cupWidth,
            "cupHeight" : definition.cupHeight,
            "beadHeight" : definition.beadHeight,
            "bandWidth" : definition.bandWidth,
            "stepDepth" : definition.stepDepth,
            "bodyTopWidth" : definition.bodyTopWidth,
            "bodyBaseWidth" : definition.bodyBaseWidth,
            "rimCorner" : definition.rimCorner,
            "bodyCorner" : definition.bodyCorner,
            "thread" : ThreadSize.CUSTOM, "customName" : label,
            "customDia" : od, "customHeadD" : od, "customHeadH" : 0 * inch,
            "customInsertHole" : 0.25 * inch, "customInsertLen" : 0.31 * inch,
            "headStyle" : HeadStyle.SOCKET, "boltLength" : spacerLen,
            "description" : label, "labelQty" : definition.labelQty,
            "insertHole" : false, "insertType" : InsertType.FLANGED,
            "flangeDia" : 0.312 * inch, "flangeDepth" : 0.04 * inch, "insertHoleOverride" : 0 * inch,
            "headEnd" : ShelfEnd.LEFT, "engrave" : definition.engrave,
            "showPacking" : definition.showPacking, "divideLeftover" : definition.divideLeftover,
            "minLeftover" : definition.divideLeftover == true ? definition.minLeftover : 15 * millimeter,
            "packingPct" : definition.packingPct, "fillBelowRim" : definition.fillBelowRim, "minCount" : definition.minCount,
            "grooveClearance" : definition.grooveClearance, "lengthClearance" : definition.lengthClearance,
            "chamferWidth" : definition.chamferWidth, "extraShelf" : definition.extraShelf,
            "textHeight" : definition.textHeight, "textDepth" : definition.textDepth,
            "partNumbers" : (definition.engrave && definition.addPartNumber == true) ? partNo : "",
            "labelInlay" : definition.engrave && definition.labelInlay == true,
            "inlayColor" : (definition.engrave && definition.labelInlay == true) ? definition.inlayColor : InlayColor.WHITE,
            "binColor" : definition.binColor,
            "labelPlacement" : (definition.labelPlacement is LabelPlacement) ? definition.labelPlacement : LabelPlacement.AUTO
        };
        // deepest groove (up to half-round) whose shelf still fits the bin height: the shelf's 45-degree underside
        // must end 10 mm above the bottom, and the shelf is 2 x chamfer leg + 4 mm of margins + the groove width deep
        const grooveD = od + definition.grooveClearance;
        const cLeg = definition.chamferWidth * cos(45 * degree);
        const wMax = definition.cupHeight - 10 * millimeter - 2 * cLeg - 4 * millimeter - definition.extraShelf - 0.2 * millimeter;
        var frac = 0.5;
        if (wMax < grooveD)
            frac = wMax > 2 * millimeter ? (grooveD - sqrt(grooveD * grooveD - wMax * wMax)) / 2 / grooveD : 0.05;
        fb.grooveDepthFrac = frac;
        fb.standMode = definition.orientation == SpacerOrientation.STANDING ? "STANDING" :
                (definition.orientation == SpacerOrientation.LYING ? "LYING" : "AUTO");
        callSubfeatureAndProcessStatus(id, dewaltFastenerBin, context, id + "fb", fb);
    });

export function spacerBinEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean) returns map
{
    return startCustomCup(oldDefinition, definition);
}

// =====================================================================================================
// DeWalt Plain Bin
// -----------------------------------------------------------------------------------------------------
// An open cup for parts that have no bin of their own: a labelled 45-degree strip along the back and, when
// there is more than one compartment, fixed walls between them. Compartments share the bin by their shares.
// =====================================================================================================

annotation { "Feature Type Name" : "DeWalt Plain Bin",
        "Feature Type Description" : "Open DeWalt organizer cup with a label strip, split into as many labelled compartments as you need." }
export const dewaltPlainBin = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        cupSizePredicate(definition);
        annotation { "Name" : "Label strip", "Default" : true }
        definition.labelStrip is boolean;
        annotation { "Name" : "Labels run along", "Default" : ShelfSide.LONG, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.shelfSide is ShelfSide;
        annotation { "Name" : "Compartments", "Item name" : "compartment", "Item label template" : "#label" }
        definition.compartments is array;
        for (var c in definition.compartments)
        {
            annotation { "Name" : "Label" }
            c.label is string;
            annotation { "Name" : "Share of the bin" }
            isInteger(c.share, { (unitless) : [1, 1, 8] } as IntegerBoundSpec);
        }
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;
        annotation { "Group Name" : "Label details", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Label strip width" }
            isLength(definition.stripWidth, { (millimeter) : [6, 14, 20], (inch) : 0.55 } as LengthBoundSpec);
            annotation { "Name" : "Text height (largest)" }
            isLength(definition.textHeight, { (millimeter) : [3, 8, 14], (inch) : 0.3 } as LengthBoundSpec);
            annotation { "Name" : "Text depth" }
            isLength(definition.textDepth, { (millimeter) : [0.4, 1.2, 4], (inch) : 0.05 } as LengthBoundSpec);
        }
    }
    {
        const mm = millimeter;
        definition = withCupSize(definition);
        const cup = cupShape(definition);
        const cav = cupCavity(definition);
        const H = cup.height;
        const onLong = definition.shelfSide == ShelfSide.LONG;
        const parts = size(definition.compartments) == 0 ? [{ "label" : "", "share" : 1 }] : definition.compartments;
        const n = size(parts);
        if (cav.Lcav - (n - 1) * WALL < n * 12 * mm)
            throw regenError("Too many compartments for this bin.", ["compartments"]);

        // ---- hollow cup, with its label strip along X at the back
        buildCup(context, id + "bin", definition, cup, onLong ? cup.length : cup.width, onLong ? cup.width : cup.length);
        const bin = qBodyType(qCreatedBy(id + "bin", EntityType.BODY), BodyType.SOLID);
        cupSection(context, id + "cavitySk", cav.Lcav, cav.Win, cav.corner, FLOOR);
        opExtrude(context, id + "cavity", { "entities" : qSketchRegion(id + "cavitySk"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : H });
        opDeleteBodies(context, id + "delCavitySk", { "entities" : qCreatedBy(id + "cavitySk", EntityType.BODY) });
        opBoolean(context, id + "hollow", { "tools" : qCreatedBy(id + "cavity", EntityType.BODY), "targets" : bin, "operationType" : BooleanOperationType.SUBTRACTION });
        try silent
        {
            setProperty(context, { "entities" : bin, "propertyType" : PropertyType.APPEARANCE, "value" : binColor(definition.binColor) });
        }

        // ---- label strip: flat at the back wall, 45-degree face, 45-degree underside so it prints without supports
        const leg = definition.stripWidth * cos(45 * degree);
        var total = 0;
        var least = 8;
        for (var c in parts)
        {
            total += c.share;
            least = min(least, c.share);
        }
        const room = cav.Lcav - (n - 1) * WALL;
        // narrow compartments need their label strip clear of the cut corners
        const flat = room * least / total < 40 * mm ? cav.corner : RAMP_FLAT;
        const sy1 = cav.Win / 2;
        const sy0 = sy1 - flat - leg;                  // front ridge
        const zTop = H - SHELF_OFFSET;
        const zRidge = zTop - leg;
        const lap = 0.3 * mm;                          // overlap into the walls so the unions fuse
        const zLow = FLOOR - lap;
        const yB = sy1 + lap;
        if (zRidge < FLOOR + 3 * mm)
            throw regenError("The bin is too short for this label strip.", ["stripWidth"]);
        var section = [vector(sy0 + leg, zTop), vector(yB, zTop)];
        if (zRidge - (yB - sy0) >= FLOOR)
            section = append(section, vector(yB, zRidge - (yB - sy0)));
        else   // a low bin: the underside runs into the floor first
            section = concatenateArrays([section, [vector(yB, zLow), vector(sy0 + zRidge - zLow, zLow)]]);
        section = concatenateArrays([section, [vector(sy0, zRidge), vector(sy0 + leg, zTop)]]);
        var added = [];
        if (definition.labelStrip)
        {
            sliceAlongX(context, id + "strip", section, -cav.Lcav / 2 - lap, cav.Lcav / 2 + lap);
            added = [qCreatedBy(id + "strip", EntityType.BODY)];
        }

        // ---- walls between compartments: up to the rim in front, sloping down to the strip so they hide no label
        var x = -cav.Lcav / 2;
        var spans = [];
        for (var i = 0; i < n; i += 1)
        {
            const w = room * parts[i].share / total;
            spans = append(spans, [x, x + w]);
            if (i < n - 1)
            {
                const wallId = id + ("wall" ~ i);
                sliceAlongX(context, wallId, [vector(-yB, zLow), vector(-yB, zTop), vector(sy0 - leg, zTop), vector(sy0, zRidge), vector(yB, zRidge), vector(yB, zLow), vector(-yB, zLow)], x + w, x + w + WALL);
                added = append(added, qCreatedBy(wallId, EntityType.BODY));
            }
            x += w + WALL;
        }
        if (size(added) > 0)
        {
            clipToOutline(context, id + "clip", qUnion(added), cav.Lcav + 2 * lap, cav.Win + 2 * lap, cav.corner + (2 - sqrt(2)) * lap, H);
            opBoolean(context, id + "join", { "tools" : qUnion(concatenateArrays([[bin], added])), "operationType" : BooleanOperationType.UNION });
        }

        // ---- labels, one per compartment
        const nC = vector(0, -1, 1) / sqrt(2);
        const upSlope = vector(0, 1, 1) / sqrt(2);
        var name = "";
        for (var i = 0; i < n; i += 1)
        {
            const label = parts[i].label;
            if (label == "")
                continue;
            name = name ~ (name == "" ? "" : " / ") ~ label;
            if (!definition.labelStrip)
                continue;
            const x0 = spans[i][0] + (i == 0 ? max(1 * mm, cav.corner - flat + 1 * mm) : 1 * mm);
            const x1 = spans[i][1] - (i == n - 1 ? max(1 * mm, cav.corner - flat + 1 * mm) : 1 * mm);
            engraveLabel(context, id + ("label" ~ i), bin, {
                        "textPlane" : plane(vector(x0, sy0, zRidge) + upSlope * (1 * mm), nC, vector(1, 0, 0)),
                        "bandLen" : x1 - x0, "bandH" : definition.stripWidth - 2 * mm, "cutDir" : -nC,
                        "maxHeight" : definition.textHeight, "depth" : definition.textDepth,
                        "desc" : label, "qty" : "", "parts" : "", "inlay" : false, "name" : label, "inlayColor" : color(0.97, 0.97, 0.97)
                    });
        }
        setProperty(context, { "entities" : bin, "propertyType" : PropertyType.NAME, "value" : (name == "" ? "DeWalt Plain Bin" : name) ~ " " ~ round(definition.cupLength / mm) ~ "x" ~ round(definition.cupWidth / mm)
                        ~ (definition.binHeight == BinHeight.TOP ? " thin top" : (definition.binHeight == BinHeight.BOTTOM ? " thin bottom" : "")) });
    });

/** A solid with the given y-z outline (closed), from x0 to x1. */
function sliceAlongX(context is Context, id is Id, points is array, x0 is ValueWithUnits, x1 is ValueWithUnits)
{
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(x0, 0 * millimeter, 0 * millimeter), vector(1, 0, 0), vector(0, 1, 0)) });
    skPolyline(sk, "outline", { "points" : points });
    skSolve(sk);
    opExtrude(context, id + "solid", { "entities" : qSketchRegion(id + "sk"), "direction" : vector(1, 0, 0), "endBound" : BoundingType.BLIND, "endDepth" : x1 - x0 });
    opDeleteBodies(context, id + "delSk", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}
