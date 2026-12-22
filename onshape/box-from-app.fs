FeatureScript 2656;
import(path : "onshape/std/common.fs", version : "2656.0");
import(path : "onshape/std/geometry.fs", version : "2656.0");
// Bin Common is exported so its colour list can drive this feature's dialog
export import(path : "c35db54e8ee9fe2ad3eb4db8", version : "f2ada9d6579d6140cea8f95e");
Bear::import(path : "67ac32a44342da77ae2147e4", version : "ea5be188f82e54a640cda0a1");
Fast::import(path : "d7d641f9df412d9abd6cbced", version : "88ebe11afdd08b6ea1f37c11");

/**
 * DeWalt Box From App
 * -------------------
 * Builds every bin of one DeWalt Pro organizer box in its place, from the code that the DeWalt Finder app
 * copies ("Bins to print" page). The bins are the features from this document's bearing and fastener studios
 * with their usual settings, so a change there reaches here when it is committed (Onshape moves the import).
 *
 * Seen from above with the handle toward you: row A is by the hinge, row B in front of it, five places each,
 * and C1 and C2 sit left and right of the handle. A large bin takes two places in a row.
 */
const PITCH_X = 80.75 * millimeter;    // half a large cup
const PITCH_Y = 110.5 * millimeter;
const ARM_DEPTH = 80 * millimeter;     // the pockets beside the handle
const HALF = 24.2 * millimeter;        // height of a thin bottom bin
const COLUMN = { "1" : 0, "2" : 1, "3" : 2, "4" : 3, "5" : 4 };

annotation { "Feature Type Name" : "DeWalt Box From App",
        "Feature Type Description" : "Paste a box's code from the DeWalt Finder app to build all of its bins, each in its place in the box." }
export const dewaltBoxFromApp = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Code from DeWalt Finder" }
        definition.code is string;
        annotation { "Name" : "Show the parts in the bins (slower)", "Default" : false }
        definition.showParts is boolean;
        annotation { "Name" : "Divider notch in every bin", "Default" : false }
        definition.allNotches is boolean;
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;
    }
    {
        if (definition.code == "")
            throw regenError("Paste a box's code from the DeWalt Finder app.", ["code"]);
        var plan = undefined;
        try silent
        {
            plan = parseJson(definition.code);
        }
        if (!(plan is map) || !(plan.bins is array))
            throw regenError("That is not a complete code. Use Copy Onshape code in the DeWalt Finder app and paste all of it.", ["code"]);
        if (size(plan.bins) == 0)
            throw regenError("This box has no bins left to print.", ["code"]);

        const boxNo = plan.n == undefined ? plan["box"] : plan.n;   // older codes call it "box"
        var failed = "";
        var built = 0;
        for (var i = 0; i < size(plan.bins); i += 1)
        {
            const b = plan.bins[i];
            const binId = id + ("bin" ~ i);
            try
            {
                buildBin(context, binId, b, definition);
                putInPlace(context, binId, b, "Box " ~ boxNo ~ " " ~ b.c);
                built += 1;
            }
            catch (e)
            {
                failed = failed ~ (failed == "" ? "" : ", ") ~ b.c;
                println(b.c ~ ": " ~ toString(e));
            }
        }
        if (built == 0)
            throw regenError("None of the bins could be built. Try one of them with its own feature to see why.");
        if (failed != "")
            reportFeatureWarning(context, id, "Built " ~ built ~ " bins. These places failed: " ~ failed ~ ". Try them with their own feature to see why.");
        else
            reportFeatureInfo(context, id, "Box " ~ boxNo ~ ": " ~ built ~ (built == 1 ? " bin." : " bins."));
    });

/** One bin, centred on the origin. */
function buildBin(context is Context, id is Id, b is map, definition is map)
{
    const colour = b.x == 1 ? BinColor.RED : definition.binColor;   // red = the app could not sort this part
    const notch = definition.allNotches || b.d == 1;
    if (b.k == "bearing" || b.k == "collar")
    {
        const shared = {
                "cupSize" : b.s as Bear::CupSize, "binHeight" : b.h as Bear::BinHeight, "splitHeight" : HALF,
                "troughDirection" : Bear::TroughDirection.AUTO, "webWidth" : 0.125 * inch,
                "labelQty" : true, "labelParts" : true, "showFit" : definition.showParts, "dividerNotch" : notch, "addDivider" : false,
                "boreCheck" : true, "boreCheckEnd" : Bear::BoreCheckEnd.LEFT,
                "engrave" : true, "labelInlay" : false, "mateConnectors" : false, "binColor" : toString(colour) as Bear::BinColor,   // that studio has its own copy of the list
                "textHeight" : 0.45 * inch, "textDepth" : 0.125 * inch
            };
        if (b.k == "collar")
            Bear::dewaltShaftCollarBin(context, id, mergeMaps(shared, { "collar" : b.p as Bear::CollarPart, "labelStyle" : Bear::LabelStyle.CHAMFER_45 }));
        else
            Bear::dewaltBearingBin(context, id, mergeMaps(shared, { "bearing" : b.p as Bear::BearingType, "labelStyle" : Bear::LabelStyle.TOP,
                            "autoLabel" : true, "partNumbers" : "", "flipText" : false,   // read it from the handle side, like the other bins
                            "channelClearance" : 0.005 * inch, "sideWall" : 1.6 * millimeter, "endWall" : 1.6 * millimeter,
                            "minLabelStrip" : 0.5 * inch, "endBrace" : 3 * millimeter, "pocketGap" : 0.04 * inch, "postGap" : 0.015 * inch,
                            "pocketDepth" : 11 * millimeter, "postHeight" : 0.25 * inch }));
        return;
    }
    const cup = { "cupSize" : b.s as Fast::CupSize, "binHeight" : b.h as Fast::BinHeight, "splitHeight" : HALF,
            "shelfSide" : b.r == "SHORT" ? Fast::ShelfSide.SHORT : Fast::ShelfSide.LONG, "binColor" : colour };
    if (b.k == "plain")
    {
        var compartments = [];
        for (var item in b.i)
            compartments = append(compartments, { "label" : item[0], "share" : item[1] });
        Fast::dewaltPlainBin(context, id, mergeMaps(cup, { "compartments" : compartments, "labelStrip" : b.x != 1, "stripWidth" : 14 * millimeter, "textHeight" : 8 * millimeter, "textDepth" : 1.2 * millimeter }));
        return;
    }
    const shelf = mergeMaps(cup, {
                "showPacking" : definition.showParts, "dividerNotch" : notch, "addDivider" : false,
                "engrave" : true, "labelPlacement" : Fast::LabelPlacement.AUTO, "labelInlay" : false,
                "minCount" : 0, "packingPct" : 100, "fillBelowRim" : 0 * millimeter,
                "grooveClearance" : 0.005 * inch, "lengthClearance" : 0.03 * inch, "chamferWidth" : 0.35 * inch, "extraShelf" : 0 * millimeter,
                "textHeight" : 0.45 * inch, "textDepth" : 0.06 * inch
            });
    if (b.k == "spacer")
        Fast::dewaltSpacerBin(context, id, mergeMaps(shelf, { "divideLeftover" : false, "spacerPart" : b.p as Fast::SpacerPart, "orientation" : Fast::SpacerOrientation.AUTO,
                        "labelOverride" : "", "labelQty" : true, "addPartNumber" : true }));
    else
    {
        const bolt = mergeMaps(shelf, { "thread" : b.t as Fast::ThreadSize, "headStyle" : b.e as Fast::HeadStyle, "boltLength" : b.l * millimeter, "boltLayout" : (b.f is string ? b.f : "OPEN") as Fast::BoltLayout,
                    "description" : "", "labelQty" : false, "insertHole" : true, "insertType" : Fast::InsertType.HEAT_SET, "insertHoleOverride" : 0 * inch, "headEnd" : Fast::ShelfEnd.LEFT });
        var built = false;
        try silent
        {
            Fast::dewaltFastenerBin(context, id + "shelf", bolt);
            built = true;
        }
        // a long bolt in a small cup: the shelf has room for the sample bolt only without the insert hole (the app counts it that way too)
        if (!built)
            Fast::dewaltFastenerBin(context, id + "noInsert", mergeMaps(bolt, { "insertHole" : false }));
    }
}

/** Turn a bin to suit its place, move it there and put the place in front of its name. */
function putInPlace(context is Context, id is Id, b is map, place is string)
{
    const bodies = qCreatedBy(id, EntityType.BODY);
    const bin = qSubtraction(qBodyType(bodies, BodyType.SOLID), qContainedInCompositeParts(qBodyType(bodies, BodyType.COMPOSITE)));   // not the parts shown in it
    const mark = splitIntoCharacters(b.c);
    const col = COLUMN[mark[1]];
    const large = b.s == "LARGE";
    const arm = mark[0] == "C";
    const width = 5 * PITCH_X;
    const x = arm ? (col == 0 ? 55 * millimeter : width - 55 * millimeter) : (col + (large ? 1 : 0.5)) * PITCH_X;
    const y = arm ? ARM_DEPTH / 2 : ARM_DEPTH + (mark[0] == "B" ? 0.5 : 1.5) * PITCH_Y;
    const z = b.h == "TOP" ? HALF + 0.2 * millimeter : 0 * millimeter;
    const d = evBox3d(context, { "topology" : bin, "tight" : true });
    const isWide = d.maxCorner[0] - d.minCorner[0] > d.maxCorner[1] - d.minCorner[1];
    var move = transform(vector(x, y, z));
    if (isWide != (arm || large))
        move = move * rotationAround(line(vector(0, 0, 0) * millimeter, vector(0, 0, 1)), 90 * degree);
    opTransform(context, id + "place", { "bodies" : bodies, "transform" : move });
    const half = b.h == "TOP" ? " top" : (b.h == "BOTTOM" ? " bottom" : "");
    setProperty(context, { "entities" : bin, "propertyType" : PropertyType.NAME, "value" : place ~ half ~ " " ~ (b.n is string ? b.n : b.k) });
}
