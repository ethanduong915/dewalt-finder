FeatureScript 2656;
import(path : "onshape/std/common.fs", version : "2656.0");
import(path : "onshape/std/geometry.fs", version : "2656.0");
BC::import(path : "c35db54e8ee9fe2ad3eb4db8", version : "f2ada9d6579d6140cea8f95e");

/**
 * DeWalt Bearing Bin
 * ------------------
 * The Gridfinity Bearing Bin with its outside swapped for a DeWalt organizer cup, so the printed bin
 * drops into the case in place of a yellow cup. Troughs, bore-check post, label, inlay and capacity
 * estimate work as they do in "Bearing Bin FeatureScript"; the bearing list is copied from there.
 *
 * CUP SIZES (outside, mm; the numbers are in CUPS below)
 *   Large: widths, step and bead from calipers, length from a tape measure.
 *   Small: 110 x 80 rim, 78 under the bead, 75 body and 49.07 height measured; bead height, step depth,
 *   body taper and corner cuts are taken from the large cup.
 *   Corner cuts on both are estimated from photos. The length steps in by the same amounts as the width.
 *   Pick "Custom" to type your own sizes, starting from the last cup picked.
 *   The undersides of the step and bead are 45-degree ramps cut into the measured outline, so the bin
 *   prints upright without supports and is never larger than the cup. The small nubs under the cup's
 *   corners are left off.
 *
 * LAYOUT
 *   Troughs run along the long or the short side; Automatic takes whichever holds more bearings.
 *   Every trough cut is clipped to the body outline less the end wall, so walls keep that thickness at
 *   the cut corners too. Spare width goes to the front wall first, which lets the front trough run full length.
 */

export enum BoreShape
{
    annotation { "Name" : "Round" }
    ROUND,
    annotation { "Name" : "Hex" }
    HEX,
    annotation { "Name" : "Rounded hex (round bore)" }
    ROUNDED_HEX
}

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
const LIP = 1.6 * millimeter;         // lip thickness
const FOOT = 2 * millimeter;          // straight part of the foot, inside the lip
const STACK_GAP = 0.3 * millimeter;   // clearance per side between foot and lip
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

export enum TroughDirection
{
    annotation { "Name" : "Automatic (holds the most)" }
    AUTO,
    annotation { "Name" : "Long side" }
    LONG,
    annotation { "Name" : "Short side" }
    SHORT
}

export enum LabelStyle
{
    annotation { "Name" : "Top of the back strip" }
    TOP,
    annotation { "Name" : "45-degree chamfer facing the troughs" }
    CHAMFER_45
}

// Filament colours for planning a drawer in the assembly: the Bambu Lab PLA Basic range, so what you
// see in CAD is what comes off the printer. The bin and the label inlay each pick one, and configuring
// the parameter makes it a dropdown on every instance.
export enum BinColor
{
    annotation { "Name" : "Jade White" }
    JADE_WHITE,
    annotation { "Name" : "Beige" }
    BEIGE,
    annotation { "Name" : "Gold" }
    GOLD,
    annotation { "Name" : "Silver" }
    SILVER,
    annotation { "Name" : "Gray" }
    GRAY,
    annotation { "Name" : "Light Gray" }
    LIGHT_GRAY,
    annotation { "Name" : "Dark Gray" }
    DARK_GRAY,
    annotation { "Name" : "Blue Gray" }
    BLUE_GRAY,
    annotation { "Name" : "Black" }
    BLACK,
    annotation { "Name" : "Bronze" }
    BRONZE,
    annotation { "Name" : "Brown" }
    BROWN,
    annotation { "Name" : "Red" }
    RED,
    annotation { "Name" : "Magenta" }
    MAGENTA,
    annotation { "Name" : "Pink" }
    PINK,
    annotation { "Name" : "Orange" }
    ORANGE,
    annotation { "Name" : "Yellow" }
    YELLOW,
    annotation { "Name" : "Bambu Green" }
    BAMBU_GREEN,
    annotation { "Name" : "Mistletoe Green" }
    MISTLETOE_GREEN,
    annotation { "Name" : "Cyan" }
    CYAN,
    annotation { "Name" : "Blue" }
    BLUE,
    annotation { "Name" : "Purple" }
    PURPLE
}

export enum InlayColor
{
    annotation { "Name" : "Jade White" }
    WHITE,
    annotation { "Name" : "Black" }
    BLACK
}

const BIN_COLORS = {
    (BinColor.JADE_WHITE) : color(0.97, 0.97, 0.97),   // #FFFFFF
    (BinColor.BEIGE) : color(0.97, 0.90, 0.87),   // #F7E6DE
    (BinColor.GOLD) : color(0.89, 0.74, 0.41),   // #E4BD68
    (BinColor.SILVER) : color(0.65, 0.66, 0.67),   // #A6A9AA
    (BinColor.GRAY) : color(0.56, 0.56, 0.54),   // #8E9089
    (BinColor.LIGHT_GRAY) : color(0.82, 0.83, 0.84),   // #D1D3D5
    (BinColor.DARK_GRAY) : color(0.33, 0.33, 0.33),   // #545454
    (BinColor.BLUE_GRAY) : color(0.36, 0.40, 0.47),   // #5B6579
    (BinColor.BLACK) : color(0.05, 0.05, 0.05),   // #000000
    (BinColor.BRONZE) : color(0.52, 0.49, 0.28),   // #847D48
    (BinColor.BROWN) : color(0.62, 0.26, 0.17),   // #9D432C
    (BinColor.RED) : color(0.76, 0.18, 0.12),   // #C12E1F
    (BinColor.MAGENTA) : color(0.93, 0.05, 0.55),   // #EC008C
    (BinColor.PINK) : color(0.96, 0.35, 0.45),   // #F55A74
    (BinColor.ORANGE) : color(0.97, 0.42, 0.07),   // #FF6A13
    (BinColor.YELLOW) : color(0.96, 0.93, 0.16),   // #F4EE2A
    (BinColor.BAMBU_GREEN) : color(0.05, 0.68, 0.26),   // #00AE42
    (BinColor.MISTLETOE_GREEN) : color(0.25, 0.56, 0.26),   // #3F8E43
    (BinColor.CYAN) : color(0.05, 0.53, 0.84),   // #0086D6
    (BinColor.BLUE) : color(0.05, 0.16, 0.54),   // #0A2989
    (BinColor.PURPLE) : color(0.37, 0.26, 0.72)   // #5E43B7
};

export enum BoreCheckEnd
{
    annotation { "Name" : "Left end" }
    LEFT,
    annotation { "Name" : "Right end" }
    RIGHT
}

export enum BearingType
{
    annotation { "Name" : "1/2\" hex, 1.125\" OD flanged (AndyMark am-2986, WCP-0783, REV-21-1915, TTB-0001)" }
    HEX_0500_OD1125,
    annotation { "Name" : "1/2\" rounded hex, 1.125\" OD flanged (WCP-0785, REV-21-1916, TTB-0014)" }
    ROUNDED_HEX_0541_OD1125,
    annotation { "Name" : "1/2\" round, 1.125\" OD flanged (FR8ZZ, WCP-0781, TTB-0025)" }
    ROUND_0500_OD1125,
    annotation { "Name" : "1/2\" round, 1.0\" OD flanged (WCP-2059)" }
    ROUND_0500_OD1000,
    annotation { "Name" : "1/2\" round, 0.875\" OD flanged (WCP-2056)" }
    ROUND_0500_OD0875,
    annotation { "Name" : "1/2\" rounded hex, 1.0\" OD flanged (REV-21-3197, WCP-2058)" }
    ROUNDED_HEX_0541_OD1000,
    annotation { "Name" : "1/2\" rounded hex, 0.875\" OD flanged (WCP-2057)" }
    ROUNDED_HEX_0541_OD0875,
    annotation { "Name" : "3/8\" hex, 1.125\" OD flanged (AndyMark am-0692, WCP-1507)" }
    HEX_0375_OD1125,
    annotation { "Name" : "3/8\" round, 1.125\" OD flanged (WCP-0780)" }
    ROUND_0375_OD1125,
    annotation { "Name" : "3/8\" round, 1.0\" OD flanged (WCP-2060)" }
    ROUND_0375_OD1000,
    annotation { "Name" : "3/8\" hex, 0.875\" OD flanged (AndyMark am-4489)" }
    HEX_0375_OD0875,
    annotation { "Name" : "3/8\" rounded hex, 0.875\" OD flanged (WCP-0784, TTB-0028)" }
    ROUNDED_HEX_0403_OD0875,
    annotation { "Name" : "3/8\" rounded hex, 1.0\" OD flanged (WCP-2061)" }
    ROUNDED_HEX_0403_OD1000,
    annotation { "Name" : "3/8\" round, 0.875\" OD flanged (FR6ZZ, WCP-0779, TTB-0008)" }
    ROUND_0375_OD0875,
    annotation { "Name" : "1/4\" round, 0.625\" OD flanged (FR4ZZ, WCP-0042)" }
    ROUND_0250_OD0625,
    annotation { "Name" : "1/4\" round, 0.875\" OD flanged (WCP-2055)" }
    ROUND_0250_OD0875,
    annotation { "Name" : "1/4\" round, 0.5\" OD flanged (WCP-0072)" }
    ROUND_0250_OD0500,
    annotation { "Name" : "3/4\" round, 1.375\" OD flanged (WCP-0782)" }
    ROUND_0750_OD1375,
    annotation { "Name" : "12 mm round, 24 mm OD flanged (WCP-1734)" }
    ROUND_0472_OD0945,
    annotation { "Name" : "17 mm round, 26 mm OD flanged (WCP-2372)" }
    ROUND_0669_OD1024,
    annotation { "Name" : "30 mm round, 42 mm OD flanged (WCP-0299)" }
    ROUND_1181_OD1653,
    annotation { "Name" : "15T spline, 1.125\" OD flanged (REV-21-3294; round post)" }
    SPLINE_15T_OD1125,
    annotation { "Name" : "0.315\" round (8 mm), 0.875\" OD flanged (WCP-2054)" }
    ROUND_0315_OD0875,
    annotation { "Name" : "8 mm round, 16 mm OD flanged (WCP-1508)" }
    ROUND_0315_OD0630,
    annotation { "Name" : "0.302\" round (spline shaft), 0.875\" OD flanged (CTRE 217-5830)" }
    ROUND_0302_OD0875,
    annotation { "Name" : "#10 clearance, 0.875\" OD flanged (REV-21-3199)" }
    ROUND_0190_OD0875,
    annotation { "Name" : "3/4\" needle bearing, 1.0\" OD (REV-21-2386)" }
    NEEDLE_0750_OD1000,
    annotation { "Name" : "3/8\" V-groove bearing, 1.209\" OD (REV-29-1014)" }
    VGROOVE_0375_OD1209,
    annotation { "Name" : "1/2\" rounded hex bushing, 0.75\" OD flanged (REV-21-3900)" }
    BUSHING_0541_OD0750,
    annotation { "Name" : "1/2\" rounded hex bushing, 1.0\" OD flanged (REV-21-3902)" }
    BUSHING_0541_OD1000,
    annotation { "Name" : "1/2\" rounded hex bushing, 1.125\" OD flanged (REV-21-3903)" }
    BUSHING_0541_OD1125,
    annotation { "Name" : "Custom (set bore, OD and width yourself)" }
    CUSTOM
}

// Bore shape, bore (diameter, or across flats for hex), race OD, flange OD (= OD if unflanged), overall
// width including the flange, default label, vendor part numbers (for the label's second line). Inches.
// Only parts stocked by the usual FRC vendors (AndyMark, WCP, REV, TTB); where vendors differ, the
// larger flange and width are used so the trough and the capacity estimate stay safe. Anything else goes through CUSTOM.
const BEARINGS = {
    (BearingType.HEX_0500_OD1125) : { "shape" : BoreShape.HEX, "bore" : 0.500, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "0.5\" hex 1.125\" OD", "parts" : "am-2986 / WCP-0783 / REV-21-1915 / TTB-0001" },
    (BearingType.ROUNDED_HEX_0541_OD1125) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "0.5\" rounded hex 1.125\" OD", "parts" : "WCP-0785 / REV-21-1916 / TTB-0014" },
    (BearingType.ROUND_0500_OD1125) : { "shape" : BoreShape.ROUND, "bore" : 0.500, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "0.5\" ID 1.125\" OD", "parts" : "FR8ZZ / WCP-0781 / TTB-0025" },
    (BearingType.ROUND_0500_OD1000) : { "shape" : BoreShape.ROUND, "bore" : 0.500, "od" : 1.000, "flange" : 1.100, "width" : 0.281, "label" : "0.5\" ID 1.0\" OD", "parts" : "WCP-2059" },
    (BearingType.ROUND_0500_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.500, "od" : 0.875, "flange" : 0.965, "width" : 0.281, "label" : "0.5\" ID 0.875\" OD", "parts" : "WCP-2056" },
    (BearingType.ROUNDED_HEX_0541_OD1000) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 1.000, "flange" : 1.100, "width" : 0.281, "label" : "0.5\" rounded hex 1.0\" OD", "parts" : "REV-21-3197 / WCP-2058" },
    (BearingType.ROUNDED_HEX_0541_OD0875) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 0.875, "flange" : 0.965, "width" : 0.281, "label" : "0.5\" rounded hex 0.875\" OD", "parts" : "WCP-2057" },
    (BearingType.HEX_0375_OD1125) : { "shape" : BoreShape.HEX, "bore" : 0.375, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "0.375\" hex 1.125\" OD", "parts" : "am-0692 / WCP-1507" },
    (BearingType.ROUND_0375_OD1125) : { "shape" : BoreShape.ROUND, "bore" : 0.375, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "0.375\" ID 1.125\" OD", "parts" : "WCP-0780" },
    (BearingType.ROUND_0375_OD1000) : { "shape" : BoreShape.ROUND, "bore" : 0.375, "od" : 1.000, "flange" : 1.100, "width" : 0.281, "label" : "0.375\" ID 1.0\" OD", "parts" : "WCP-2060" },
    (BearingType.HEX_0375_OD0875) : { "shape" : BoreShape.HEX, "bore" : 0.375, "od" : 0.875, "flange" : 0.975, "width" : 0.281, "label" : "0.375\" hex 0.875\" OD", "parts" : "am-4489" },
    (BearingType.ROUNDED_HEX_0403_OD0875) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.403, "od" : 0.875, "flange" : 0.970, "width" : 0.281, "label" : "0.375\" rounded hex 0.875\" OD", "parts" : "WCP-0784 / TTB-0028" },
    (BearingType.ROUNDED_HEX_0403_OD1000) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.403, "od" : 1.000, "flange" : 1.100, "width" : 0.281, "label" : "0.375\" rounded hex 1.0\" OD", "parts" : "WCP-2061" },
    (BearingType.ROUND_0375_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.375, "od" : 0.875, "flange" : 0.969, "width" : 0.281, "label" : "0.375\" ID 0.875\" OD", "parts" : "FR6ZZ / WCP-0779 / TTB-0008" },
    (BearingType.ROUND_0250_OD0625) : { "shape" : BoreShape.ROUND, "bore" : 0.250, "od" : 0.625, "flange" : 0.718, "width" : 0.196, "label" : "0.25\" ID 0.625\" OD", "parts" : "FR4ZZ / WCP-0042" },
    (BearingType.ROUND_0250_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.250, "od" : 0.875, "flange" : 0.965, "width" : 0.281, "label" : "0.25\" ID 0.875\" OD", "parts" : "WCP-2055" },
    (BearingType.ROUND_0250_OD0500) : { "shape" : BoreShape.ROUND, "bore" : 0.250, "od" : 0.500, "flange" : 0.547, "width" : 0.188, "label" : "0.25\" ID 0.5\" OD", "parts" : "WCP-0072" },
    (BearingType.ROUND_0750_OD1375) : { "shape" : BoreShape.ROUND, "bore" : 0.750, "od" : 1.375, "flange" : 1.512, "width" : 0.437, "label" : "0.75\" ID 1.375\" OD", "parts" : "WCP-0782" },
    (BearingType.ROUND_0472_OD0945) : { "shape" : BoreShape.ROUND, "bore" : 0.472, "od" : 0.945, "flange" : 1.043, "width" : 0.236, "label" : "12mm ID 24mm OD", "parts" : "WCP-1734" },
    (BearingType.ROUND_0669_OD1024) : { "shape" : BoreShape.ROUND, "bore" : 0.669, "od" : 1.024, "flange" : 1.102, "width" : 0.197, "label" : "17mm ID 26mm OD", "parts" : "WCP-2372" },
    (BearingType.ROUND_1181_OD1653) : { "shape" : BoreShape.ROUND, "bore" : 1.181, "od" : 1.653, "flange" : 1.772, "width" : 0.276, "label" : "30mm ID 42mm OD", "parts" : "WCP-0299" },
    (BearingType.SPLINE_15T_OD1125) : { "shape" : BoreShape.ROUND, "bore" : 0.315, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "15T spline 1.125\" OD", "parts" : "REV-21-3294" },
    (BearingType.ROUND_0315_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.315, "od" : 0.875, "flange" : 0.965, "width" : 0.281, "label" : "0.315\" ID 0.875\" OD", "parts" : "WCP-2054" },
    (BearingType.ROUND_0315_OD0630) : { "shape" : BoreShape.ROUND, "bore" : 0.315, "od" : 0.630, "flange" : 0.709, "width" : 0.197, "label" : "8mm ID 16mm OD", "parts" : "WCP-1508" },
    (BearingType.ROUND_0302_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.302, "od" : 0.875, "flange" : 0.969, "width" : 0.281, "label" : "0.302\" ID 0.875\" OD", "parts" : "217-5830" },
    (BearingType.ROUND_0190_OD0875) : { "shape" : BoreShape.ROUND, "bore" : 0.190, "od" : 0.875, "flange" : 0.970, "width" : 0.281, "label" : "#10 ID 0.875\" OD", "parts" : "REV-21-3199" },
    (BearingType.NEEDLE_0750_OD1000) : { "shape" : BoreShape.ROUND, "bore" : 0.750, "od" : 1.000, "flange" : 1.000, "width" : 0.500, "label" : "0.75\" needle 1.0\" OD", "parts" : "REV-21-2386" },
    (BearingType.VGROOVE_0375_OD1209) : { "shape" : BoreShape.ROUND, "bore" : 0.375, "od" : 1.209, "flange" : 1.209, "width" : 0.437, "label" : "0.375\" V-groove 1.209\" OD", "parts" : "REV-29-1014" },
    (BearingType.BUSHING_0541_OD0750) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 0.750, "flange" : 0.850, "width" : 0.313, "label" : "13.75mm bushing 0.75\" OD", "parts" : "REV-21-3900" },
    (BearingType.BUSHING_0541_OD1000) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 1.000, "flange" : 1.100, "width" : 0.313, "label" : "13.75mm bushing 1.0\" OD", "parts" : "REV-21-3902" },
    (BearingType.BUSHING_0541_OD1125) : { "shape" : BoreShape.ROUNDED_HEX, "bore" : 0.541, "od" : 1.125, "flange" : 1.225, "width" : 0.313, "label" : "13.75mm bushing 1.125\" OD", "parts" : "REV-21-3903" }
};

const WALL_BEHIND_POST = 1.6 * millimeter;
const MIN_FLOOR = 2 * millimeter;
const POCKET_WALL = 1.2 * millimeter;    // left between the bore-check pocket and the back of the upper band
const TEXT_MARGIN = 2 * millimeter;
const NOTCH = 0.8 * millimeter;          // depth of the halfway divider groove
const CAPACITY_SLACK = 0.5 * millimeter; // end play left in each trough


annotation { "Feature Type Name" : "DeWalt Bearing Bin",
             "Feature Type Description" : "Bearing bin shaped like a DeWalt organizer cup: pick a bearing from the vendor list, and the feature fits as many troughs as the cup allows, adds a 45-degree bore-check post, estimates how many bearings fit and engraves a label with that count.",
             "Editing Logic Function" : "bearingBinEditLogic" }
export const dewaltBearingBin = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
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
        annotation { "Name" : "Troughs run along", "Default" : TroughDirection.AUTO, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.troughDirection is TroughDirection;
        annotation { "Name" : "Bearing", "UIHint" : [UIHint.SHOW_LABEL] }
        definition.bearing is BearingType;
        if (definition.bearing == BearingType.CUSTOM)
        {
            annotation { "Name" : "Bore shape" }
            definition.boreShape is BoreShape;
            annotation { "Name" : "Bore (diameter, or hex across flats)" }
            isLength(definition.boreSize, { (inch) : [0.1, 0.5, 2], (millimeter) : 12.7 } as LengthBoundSpec);
            annotation { "Name" : "Bearing OD" }
            isLength(definition.bearingOD, { (inch) : [0.25, 1.125, 3], (millimeter) : 28.575 } as LengthBoundSpec);
            annotation { "Name" : "Flange OD (same as OD if unflanged)" }
            isLength(definition.flangeOD, { (inch) : [0.25, 1.225, 3], (millimeter) : 31.115 } as LengthBoundSpec);
            annotation { "Name" : "Bearing width (overall, with flange)" }
            isLength(definition.bearingWidth, { (inch) : [0.05, 0.313, 2], (millimeter) : 7.94 } as LengthBoundSpec);
        }
        annotation { "Name" : "Space between bearings (wall between troughs)" }
        isLength(definition.webWidth, { (inch) : [0.05, 0.125, 0.5], (millimeter) : 3.2 } as LengthBoundSpec);
        annotation { "Name" : "Auto label from the bearing", "Default" : true }
        definition.autoLabel is boolean;
        if (!definition.autoLabel)
        {
            annotation { "Name" : "Label text" }
            definition.description is string;
        }
        annotation { "Name" : "Add estimated max quantity to the label", "Default" : true }
        definition.labelQty is boolean;
        annotation { "Name" : "Add vendor part numbers on a second line", "Default" : true }
        definition.labelParts is boolean;
        if (definition.labelParts)
        {
            annotation { "Name" : "Part numbers (blank = from the bearing list)" }
            definition.partNumbers is string;
        }
        annotation { "Name" : "Show the parts in the bin", "Default" : false }
        definition.showFit is boolean;
        annotation { "Name" : "Notch for a thin divider at the halfway point", "Default" : false }
        definition.dividerNotch is boolean;
        if (definition.dividerNotch)
        {
            annotation { "Name" : "Add the divider as a separate part", "Default" : false }
            definition.addDivider is boolean;
        }
        
        annotation { "Name" : "Add bore-check post", "Default" : true }
        definition.boreCheck is boolean;
        if (definition.boreCheck)
        {
            annotation { "Name" : "Bore check post at", "Default" : BoreCheckEnd.LEFT }
            definition.boreCheckEnd is BoreCheckEnd;
        }
        annotation { "Name" : "Label placement", "Default" : LabelStyle.TOP }
        definition.labelStyle is LabelStyle;
        if (definition.labelStyle == LabelStyle.CHAMFER_45)
        {
            annotation { "Name" : "Chamfer the strip from the trough edge (45 degrees up to a shelf at the back)", "Default" : true }
            definition.chamferFull is boolean;
            if (definition.chamferFull)
            {
                annotation { "Name" : "Flat shelf kept at the back edge" }
                isLength(definition.chamferShelf, { (millimeter) : [1, 3.2, 15], (inch) : 0.125 } as LengthBoundSpec);
            }
            else
            {
                annotation { "Name" : "Chamfer face width" }
                isLength(definition.chamferWidth, { (inch) : [0.25, 0.5, 1], (millimeter) : 12.7 } as LengthBoundSpec);
            }
        }
        annotation { "Name" : "Engrave label", "Default" : true }
        definition.engrave is boolean;
        if (definition.engrave)
        {
            annotation { "Name" : "Label as inlay part (multi-color printing)", "Default" : false }
            definition.labelInlay is boolean;
            if (definition.labelInlay)
            {
                annotation { "Name" : "Label inlay color", "Default" : InlayColor.WHITE, "UIHint" : [UIHint.SHOW_LABEL] }
                definition.inlayColor is InlayColor;
            }
        }
        annotation { "Name" : "Mate connector at each trough", "Default" : true }
        definition.mateConnectors is boolean;
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;

        annotation { "Group Name" : "Clearances and walls", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Trough clearance (added to flange OD)" }
            isLength(definition.channelClearance, { (inch) : [0, 0.005, 0.05], (millimeter) : 0.13 } as LengthBoundSpec);
            annotation { "Name" : "Front wall (minimum)" }
            isLength(definition.sideWall, { (millimeter) : [1.2, 1.6, 10], (inch) : 0.063 } as LengthBoundSpec);
            annotation { "Name" : "End wall (also the minimum at the cut corners)" }
            isLength(definition.endWall, { (millimeter) : [1, 1.6, 10], (inch) : 0.063 } as LengthBoundSpec);
            annotation { "Name" : "Minimum back strip for the label" }
            isLength(definition.minLabelStrip, { (inch) : [0, 0.5, 2], (millimeter) : 12.7 } as LengthBoundSpec);
            annotation { "Name" : "End wall brace (collar at each end of the troughs)" }
            isLength(definition.endBrace, { (millimeter) : [0, 3, 15], (inch) : 0.118 } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Bore check details", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Pocket clearance (added to flange OD)" }
            isLength(definition.pocketGap, { (inch) : [0, 0.04, 0.15], (millimeter) : 1 } as LengthBoundSpec);
            annotation { "Name" : "Post clearance (taken off the bore)" }
            isLength(definition.postGap, { (inch) : [0, 0.015, 0.06], (millimeter) : 0.38 } as LengthBoundSpec);
            annotation { "Name" : "Pocket depth" }
            isLength(definition.pocketDepth, { (millimeter) : [2.5, 11, 50], (inch) : 0.433 } as LengthBoundSpec);
            annotation { "Name" : "Post height" }
            isLength(definition.postHeight, { (inch) : [0.05, 0.25, 1], (millimeter) : 6.35 } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Label details", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Text height" }
            isLength(definition.textHeight, { (inch) : [0.1, 0.45, 1], (millimeter) : 11 } as LengthBoundSpec);
            annotation { "Name" : "Text depth" }
            isLength(definition.textDepth, { (inch) : [0.02, 0.125, 0.3], (millimeter) : 3.2 } as LengthBoundSpec);
            if (definition.labelStyle != LabelStyle.CHAMFER_45)
            {
                annotation { "Name" : "Label reads from the back of the bin", "Default" : true }
                definition.flipText is boolean;
            }
        }
    }
    {
        const mm = millimeter;
        const b = resolveBearing(definition);

        // ---- validation of the bearing itself
        if (b.flange < b.od)
            throw regenError("Flange OD must be at least the bearing OD.");
        if (b.bore >= b.od)
            throw regenError("Bore must be smaller than the bearing OD.");
        if (b.width <= 0 * mm)
            throw regenError("Bearing width must be more than zero.");

        // label: the preset's (or one built from a custom bearing's sizes), or the user's own text
        var baseLabel = (definition.autoLabel != false) ? bearingLabel(definition, b) : definition.description;
        if (baseLabel == undefined)
            baseLabel = "";

        // ---- layout math (spec: Geometry rules)
        definition = withCupSize(definition);
        const cup = cupShape(definition);
        const H = cup.height;
        const D = b.flange + definition.channelClearance;   // trough width
        const w = definition.webWidth;
        const P = b.flange + definition.pocketGap;    // bore-check pocket diameter
        const p = b.bore - definition.postGap;        // post size
        var sMin = max(definition.minLabelStrip, definition.endWall);
        if (definition.boreCheck)
        {
            // the post needs a wall behind it, and the pocket must not break out of the back; at the rim, where the
            // pocket reaches furthest back, the cup is wider than its base by the step
            sMin = max(sMin, (definition.pocketDepth + p / 2) * cos(45 * degree) + WALL_BEHIND_POST);
            sMin = max(sMin, (definition.pocketDepth + P / 2) * cos(45 * degree) + POCKET_WALL - (cup.baseInset - cup.topInset));
        }
        if (H < D + MIN_FLOOR)
        {
            var tip = "";
            const need = D + MIN_FLOOR;
            const under = definition.cupHeight - STACK_EASE - need;   // bottom half that leaves the top half tall enough
            if (definition.binHeight == BinHeight.BOTTOM && need <= tallestBottom(definition))
                tip = " Set the height of the bottom half to " ~ ceil(need / mm) ~ " mm or more.";
            else if (definition.binHeight != BinHeight.FULL && under >= 12 * mm)
                tip = (definition.binHeight == BinHeight.BOTTOM ? " It only fits in the top half: choose that, and set" : " Set") ~ " the height of the bottom half to " ~ floor(under / mm) ~ " mm or less.";
            else if (definition.binHeight != BinHeight.FULL && definition.cupHeight >= need)
                tip = " Use a full-height bin.";
            throw regenError("This part is too large for the bin: it needs a height of at least " ~ roundToPrecision((D + MIN_FLOOR) / mm, 1) ~
                " mm and this one is " ~ roundToPrecision(H / mm, 1) ~ " mm." ~ tip);
        }

        const along = troughLayout(definition, cup.length, cup.width, cup, D, sMin, b.width);
        const across = troughLayout(definition, cup.width, cup.length, cup, D, sMin, b.width);
        var useLong = along.capacity >= across.capacity;
        if (definition.troughDirection != TroughDirection.AUTO)
            useLong = definition.troughDirection == TroughDirection.LONG;
        const lay = useLong ? along : across;
        const N = lay.count;
        if (N < 1)
            throw regenError("No trough fits this way round: try the other trough direction" ~ (definition.boreCheck ? " or turn off the bore check." : "."));

        // ---- solid cup, centred on the origin with its base on z = 0 and the troughs along X
        buildCup(context, id + "bin", definition, cup, useLong ? cup.length : cup.width, useLong ? cup.width : cup.length);
        const bin = qBodyType(qCreatedBy(id + "bin", EntityType.BODY), BodyType.SOLID);
        if (size(evaluateQuery(context, bin)) != 1)
            throw regenError("The cup body failed to build (expected one solid).");
        // colour the bin now, before the label inlay exists, so the inlay keeps its own colour
        try silent
        {
            setProperty(context, { "entities" : bin, "propertyType" : PropertyType.APPEARANCE, "value" : BIN_COLORS[definition.binColor] });
        }
        // With a label inlay the bin and the inlay become one composite part (open, so the bin and the label
        // each show their own colour). It is made now, while the bin is the only body, so its part ID stays
        // the same in every configuration (an assembly instance keeps working when you change the bearing or size); the inlay joins it at the end.
        var binComposite = undefined;
        if (definition.engrave && definition.labelInlay == true)
        {
            opCreateCompositePart(context, id + "binWithLabel", { "bodies" : bin, "closed" : false });
            binComposite = qCreatedBy(id + "binWithLabel", EntityType.BODY);
        }

        // the walls are set out from the body at its narrowest, the base
        const zTop = H;
        const zc = zTop - D / 2;                                   // trough axis height
        const yFront = -lay.baseW / 2 + lay.front;
        const yHinge = yFront + N * D + (N - 1) * w;               // back wall of the last trough
        const x0 = -lay.baseL / 2 + definition.endWall;
        const x1 = -x0;
        const yBack = lay.baseW / 2;

        // ---- end wall braces. The open pocket stops `brace` short of each end wall, leaving a collar
        // where every trough keeps its round profile up to the rim (opened with a slot on top so the
        // bearings still show). Between troughs that material ties the thin end wall to the webs all
        // the way up; without it the wall stands alone above the trough centre line and printed bins
        // cracked along that layer. The slot edges meet the circle at 45 degrees, so the collar never
        // overhangs more than 45 degrees. Set the brace to 0 for the old open-ended pocket.
        var brace = definition.endBrace;
        if (brace * 2 > (x1 - x0) - 20 * mm)
            brace = max(0 * mm, ((x1 - x0) - 20 * mm) / 2);
        const slot = D * cos(45 * degree);
        const px0 = x0 + brace;
        const px1 = x1 - brace;
        const chamfer = definition.labelStyle == LabelStyle.CHAMFER_45;
        const chamferFull = chamfer && definition.chamferFull == true;   // strip ramped from the trough edge

        // ---- shared pocket above the trough centre line
        fCuboid(context, id + "pocket", {
            "corner1" : vector(px0, yFront, zc),
            "corner2" : vector(px1, yHinge, zTop + 1 * mm)
                });
        // ---- troughs
        var troughTools = [qCreatedBy(id + "pocket", EntityType.BODY)];
        for (var i = 0; i < N; i += 1)
        {
            const yi = yFront + D / 2 + i * (D + w);
            const tid = id + ("trough" ~ i);
            fCylinder(context, tid, {
                        "topCenter" : vector(x0, yi, zc),
                        "bottomCenter" : vector(x1, yi, zc),
                        "radius" : D / 2
                    });
            troughTools = append(troughTools, qCreatedBy(tid, EntityType.BODY));
            if (brace > 0 * mm)
            {
                // slot over the collar so the bearing is still visible and the overhang stays at 45 degrees
                // (with the strip ramped the hinge wall is gone, so the last trough gets no ear on that side: the slot
                // stops just short of the hinge line and the chamfer's own overshoot takes the last quarter millimetre)
                const ySlotHi = (chamferFull && i == N - 1) ? (yHinge - 0.25 * mm) : (yi + slot / 2);
                const sid = id + ("slot" ~ i);
                fCuboid(context, sid, {
                    "corner1" : vector(x0, yi - slot / 2, zc),
                    "corner2" : vector(x1, ySlotHi, zTop + 1 * mm)
                });
                troughTools = append(troughTools, qCreatedBy(sid, EntityType.BODY));
            }
        }
        // clip the cuts to the body outline less the end wall, so nothing breaks out at the cut corners
        const t = definition.endWall;
        cupSection(context, id + "keepSk", lay.baseL - 2 * t, lay.baseW - 2 * t, cup.baseCorner - (2 - sqrt(2)) * t, 0 * mm);
        opExtrude(context, id + "keepIn", {
                    "entities" : qSketchRegion(id + "keepSk"),
                    "direction" : vector(0, 0, 1),
                    "endBound" : BoundingType.BLIND,
                    "endDepth" : zTop + 2 * mm
                });
        opDeleteBodies(context, id + "delKeepSk", { "entities" : qCreatedBy(id + "keepSk", EntityType.BODY) });
        opBoolean(context, id + "troughClip", {
                    "tools" : qCreatedBy(id + "keepIn", EntityType.BODY),
                    "targets" : qUnion(troughTools),
                    "operationType" : BooleanOperationType.SUBTRACT_COMPLEMENT
                });
        opBoolean(context, id + "troughCut", {
                    "tools" : qUnion(troughTools),
                    "targets" : bin,
                    "operationType" : BooleanOperationType.SUBTRACTION
                });

        // ---- halfway notch: a groove around each trough, open to the rim, that a thin divider drops into
        const notch = definition.dividerNotch ? min([NOTCH, w / 2 - 0.3 * mm, definition.sideWall - 0.6 * mm]) : 0 * mm;
        const hasNotch = notch > 0.2 * mm;
        if (hasNotch)
        {
            var grooves = [];
            for (var i = 0; i < N; i += 1)
            {
                const yi = yFront + D / 2 + i * (D + w);
                fCylinder(context, id + ("notch" ~ i), {
                            "bottomCenter" : vector(-DIVIDER_SLOT / 2, yi, zc),
                            "topCenter" : vector(DIVIDER_SLOT / 2, yi, zc),
                            "radius" : D / 2 + notch
                        });
                fCuboid(context, id + ("notchUp" ~ i), {
                            "corner1" : vector(-DIVIDER_SLOT / 2, yi - D / 2 - notch, zc),
                            "corner2" : vector(DIVIDER_SLOT / 2, yi + D / 2 + notch, zTop)
                        });
                grooves = concatenateArrays([grooves, [qCreatedBy(id + ("notch" ~ i), EntityType.BODY), qCreatedBy(id + ("notchUp" ~ i), EntityType.BODY)]]);
            }
            opBoolean(context, id + "notchCut", { "tools" : qUnion(grooves), "targets" : bin, "operationType" : BooleanOperationType.SUBTRACTION });
        }

        // ---- bore check: 45-degree pocket with a post, hinged on the last trough's top back edge
        var pocketAtLeft = true;
        var pocketIn = 0 * mm;
        const thinBottom = definition.binHeight == BinHeight.BOTTOM;
        // a point x in from the side and y in from the back keeps a full wall at the cut corner when x + y reaches this
        const cornerReach = cup.baseCorner + definition.endWall * sqrt(2);
        if (definition.boreCheck)
        {
            pocketAtLeft = definition.boreCheckEnd == BoreCheckEnd.LEFT;
            // a thin bottom has no rim band behind it: move the pocket in until its round end clears the cut corner
            if (thinBottom)
                pocketIn = max(0 * mm, cornerReach - (definition.endWall + P / 2 * (1 - sqrt(1.5)) + (yBack - yHinge) - definition.pocketDepth * cos(45 * degree)));
            const xpc = pocketAtLeft ? (x0 + pocketIn + P / 2) : (x1 - pocketIn - P / 2);
            // The pocket axis passes through the hinge line and runs down and back at 45 degrees,
            // so the front half of the pocket opens into the cavity and the back half is a tilted
            // counterbore in the strip (this is how the hand-built reference is cut).
            const n = vector(0, -1, 1) / sqrt(2);    // plane normal, pointing up and forward
            const d = -n;                             // down and back, along the pocket axis
            const C = vector(xpc, yHinge, zTop);
            const postTop = C + d * (definition.pocketDepth - definition.postHeight);
            const postBottom = C + d * definition.pocketDepth;

            // The cylinder also runs a full P up and forward of the hinge: that is the path a bearing
            // takes sliding onto the post, and the end-wall brace would otherwise leave an ear of the
            // last trough standing in it. Above the rim it cuts nothing.
            fCylinder(context, id + "pocketCyl", {
                        "topCenter" : C - d * P,
                        "bottomCenter" : postBottom,
                        "radius" : P / 2
                    });
            if (b.shape == BoreShape.HEX)
            {
                const sk = newSketchOnPlane(context, id + "hexSk", { "sketchPlane" : plane(postTop, n, vector(1, 0, 0)) });
                skRegularPolygon(sk, "hex", {
                            "center" : vector(0, 0) * mm,
                            "firstVertex" : vector((p / 2) / cos(30 * degree), 0 * mm),
                            "sides" : 6
                        });
                skSolve(sk);
                opExtrude(context, id + "post", {
                            "entities" : qSketchRegion(id + "hexSk"),
                            "direction" : d,
                            "endBound" : BoundingType.BLIND,
                            "endDepth" : definition.postHeight
                        });
                opDeleteBodies(context, id + "delHexSk", { "entities" : qCreatedBy(id + "hexSk", EntityType.BODY) });
            }
            else
            {
                fCylinder(context, id + "post", {
                            "topCenter" : postTop,
                            "bottomCenter" : postBottom,
                            "radius" : p / 2
                        });
            }
            opBoolean(context, id + "toolCut", {
                        "tools" : qCreatedBy(id + "post", EntityType.BODY),
                        "targets" : qCreatedBy(id + "pocketCyl", EntityType.BODY),
                        "operationType" : BooleanOperationType.SUBTRACTION
                    });
            opBoolean(context, id + "boreCut", {
                        "tools" : qCreatedBy(id + "pocketCyl", EntityType.BODY),
                        "targets" : bin,
                        "operationType" : BooleanOperationType.SUBTRACTION
                    });
            const breakout = yHinge + (definition.pocketDepth + P / 2) * cos(45 * degree) - (yBack + cup.baseInset - cup.topInset);
            if (breakout > 0 * mm)
                reportFeatureWarning(context, id, "Bore-check pocket breaks through the back face by " ~ roundToPrecision(breakout / mm, 1) ~ " mm (cosmetic).");
            if (b.shape == BoreShape.HEX && p < 6 * mm)
                reportFeatureWarning(context, id, "Hex post this small may not print accurately; consider a round post.");
        }


        // ---- capacity: bearings stand on edge in each trough, faces together, so a trough holds
        // floor(length / width). The bore-check post is what is left of the strip inside the pocket, so
        // the trough cut has already trimmed it back and it never reaches into a trough.
        // The front trough can be shorter than the rest, where the cup's corners are cut.
        const capacity = lay.capacity;
        var capMsg = "Holds about " ~ capacity ~ ": " ~ N ~ (N == 1 ? " trough" : " troughs") ~ " along the " ~ (useLong ? "long" : "short") ~ " side (";
        for (var i = 0; i < N; i += 1)
            capMsg = capMsg ~ (i == 0 ? "" : " + ") ~ lay.perTrough[i];
        capMsg = capMsg ~ ")";
        capMsg = capMsg ~ " at " ~ roundToPrecision(b.width / inch, 3) ~ " in per bearing.";
        // reported at the end, once the label layout knows whether it had to leave anything off

        var labelText = baseLabel;
        // the quantity is its own piece of text, so the layout can put it wherever it fits best
        const qtyText = (definition.labelQty != false && labelText != "") ? ("(max " ~ capacity ~ ")") : "";
            // second row: vendor part numbers for reordering, the user's own or the bearing list's
            var partsText = "";
            if (definition.labelParts != false)
            {
                partsText = (definition.partNumbers == undefined) ? "" : definition.partNumbers;
                if (partsText == "" && b.parts != undefined)
                    partsText = b.parts;
            }
        // ---- 45-degree label chamfer on the back strip (Andrew's inset). Either a triangular groove on the
        // front top edge with legs of chamferWidth * cos 45, or (chamferFull) the strip ramped at 45 degrees from
        // the trough edge up to a flat shelf at the back. The sloped face carries the label.
        var cx0 = x0;
        var cx1 = x1;
        var cLeg = 0 * mm;
        if (chamfer)
        {
            if (chamferFull)
            {
                cLeg = min(D / 2, (yBack - yHinge) - definition.chamferShelf);
                // 45 degrees from the trough edge (centre line) up, stopping short of the back edge by the shelf so
                // the back wall and the end panels keep a flat, full-thickness top instead of a knife edge
                if (cLeg < 4 * mm)
                    throw regenError("Back strip too narrow for the chamfer; reduce the shelf or turn the troughs the other way.");
            }
            else
            {
                cLeg = definition.chamferWidth * cos(45 * degree);
            }
            if (definition.boreCheck)
            {
                if (pocketAtLeft)
                    cx0 = x0 + pocketIn + P + 0.125 * inch;
                else
                    cx1 = x1 - pocketIn - P - 0.125 * inch;
            }
            if (!chamferFull && cLeg > (yBack - yHinge) - 2 * mm)
                throw regenError("Label chamfer is wider than the back strip; reduce the chamfer width.");
            if (thinBottom)
            {
                const inward = max(0 * mm, cornerReach - definition.endWall - (yBack - yHinge - cLeg - 1 * mm));
                cx0 = max(cx0, x0 + inward);
                cx1 = min(cx1, x1 - inward);
            }
            if (cx1 - cx0 < 10 * mm)
                throw regenError("No room for the label chamfer beside the bore check; run the troughs along the long side or turn off the bore check.");
            // the cut overshoots the hinge line by 0.5 mm so it never leaves a sliver against the pocket face
            opBoolean(context, id + "chamferBool", {
                "tools" : chamferTool(context, id + "chamferA", yHinge - 0.5 * mm, zTop - cLeg - 0.5 * mm, zTop, cx0, cx1),
                "targets" : bin,
                "operationType" : BooleanOperationType.SUBTRACTION
            });
        }

        var labelInlay = undefined;
        // ---- label
        if (definition.engrave && (labelText != "" || partsText != ""))
        {
            var bx0 = x0 + TEXT_MARGIN;
            var bx1 = x1 - TEXT_MARGIN;
            if (definition.boreCheck)
            {
                if (pocketAtLeft)
                    bx0 = x0 + pocketIn + P + TEXT_MARGIN;
                else
                    bx1 = x1 - pocketIn - P - TEXT_MARGIN;
            }
            var by0 = yHinge + 1 * mm;
            var by1 = yBack - 1.6 * mm;
            if (thinBottom)
            {
                bx0 = max(bx0, x0 + cornerReach - definition.endWall - (yBack - by1));
                bx1 = min(bx1, x1 - cornerReach + definition.endWall + (yBack - by1));
            }
            var textPlane = (definition.flipText != false) ?
                plane(vector(bx1, by1, zTop), vector(0, 0, 1), vector(-1, 0, 0)) :
                plane(vector(bx0, by0, zTop), vector(0, 0, 1), vector(1, 0, 0));
            var cutDir = vector(0, 0, -1);
            if (chamfer)
            {
                // band lives on the sloped face: x along the strip, y up the slope; reads from the front
                const faceW = cLeg * sqrt(2);   // length of the sloped face
                bx0 = max(cx0, x0) + TEXT_MARGIN;
                bx1 = min(cx1, x1) - TEXT_MARGIN;
                by0 = 2.5 * mm;   // keeps the letters a full wall away from the ramp's lower edge
                by1 = faceW - 1 * mm;
                const nC = vector(0, -1, 1) / sqrt(2);
                const upSlope = vector(0, 1, 1) / sqrt(2);
                textPlane = plane(vector(bx0, yHinge, zTop - cLeg) + upSlope * by0, nC, vector(1, 0, 0));
                by0 = 0 * mm;
                by1 = faceW - 3.5 * mm;   // band height: 2.5 mm off the bottom edge, 1 mm off the shelf
                cutDir = -nC;
            }
            const lab = BC::engraveLabel(context, id, bin, {
                    "textPlane" : textPlane,
                    "bandLen" : bx1 - bx0,
                    "bandH" : by1 - by0,
                    "cutDir" : cutDir,
                    "maxHeight" : definition.textHeight,
                    "depth" : definition.textDepth,
                    "desc" : labelText,
                    "qty" : qtyText,
                    "parts" : partsText,
                    "inlay" : definition.labelInlay == true,
                    "name" : baseLabel,
                    "inlayColor" : (definition.inlayColor == InlayColor.BLACK) ? color(0.1, 0.1, 0.1) : color(0.97, 0.97, 0.97)
                });
            labelInlay = lab.inlay;
            capMsg = capMsg ~ lab.note;
        }

        reportFeatureInfo(context, id, capMsg);

        // ---- mate connectors, one per trough on the -X end wall, z along the trough
        if (definition.mateConnectors)
        {
            for (var i = 0; i < N; i += 1)
            {
                const yi = yFront + D / 2 + i * (D + w);
                opMateConnector(context, id + ("mc" ~ i), {
                            "coordSystem" : coordSystem(vector(-lay.baseL / 2 + lay.xStart[i], yi, zc), vector(0, 1, 0), vector(1, 0, 0)),
                            "owner" : bin
                        });
            }
        }


        // ---- optional dividers, one per trough: a disc cut off level just under the rim
        if (hasNotch && definition.addDivider == true)
        {
            var discs = [];
            for (var i = 0; i < N; i += 1)
            {
                const yi = yFront + D / 2 + i * (D + w);
                fCylinder(context, id + ("disc" ~ i), {
                            "bottomCenter" : vector(-DIVIDER / 2, yi, zc),
                            "topCenter" : vector(DIVIDER / 2, yi, zc),
                            "radius" : D / 2 + notch - 0.2 * mm
                        });
                discs = append(discs, qCreatedBy(id + ("disc" ~ i), EntityType.BODY));
            }
            fCuboid(context, id + "discKeep", { "corner1" : vector(-5 * mm, -lay.baseW, 0 * mm), "corner2" : vector(5 * mm, lay.baseW, zTop - 0.3 * mm) });
            opBoolean(context, id + "discClip", { "tools" : qCreatedBy(id + "discKeep", EntityType.BODY), "targets" : qUnion(discs), "operationType" : BooleanOperationType.SUBTRACT_COMPLEMENT });
            setProperty(context, { "entities" : qUnion(discs), "propertyType" : PropertyType.NAME, "value" : "Divider for " ~ roundToPrecision(b.flange / inch, 3) ~ "\" trough" });
            setProperty(context, { "entities" : qUnion(discs), "propertyType" : PropertyType.APPEARANCE, "value" : BIN_COLORS[definition.binColor] });
        }

        // ---- optional: the parts themselves, as one separate composite part
        if (definition.showFit && capacity > 0)
            drawParts(context, id + "parts", b, lay, yFront, D, w, zc, definition.dividerNotch && definition.addDivider == true);

        // ---- name
        var name = (definition.binName is string) ? definition.binName : "DeWalt Bearing Bin";   // the collar bin passes "Collar Bin"
        if (baseLabel != "")
            name = name ~ " " ~ baseLabel;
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
                setProperty(context, { "entities" : labelInlay, "propertyType" : PropertyType.APPEARANCE, "value" : (definition.inlayColor == InlayColor.BLACK) ? color(0.1, 0.1, 0.1) : color(0.97, 0.97, 0.97) });
            }
        }
    });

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

/**
 * Set out troughs along a cup side of length `alongRim`. Distances are from the base outline, the narrowest part.
 * Returns { count, capacity, baseL, baseW, front : front wall, xStart : end inset per trough, perTrough : bearings per trough }.
 */
function troughLayout(definition is map, alongRim is ValueWithUnits, acrossRim is ValueWithUnits, cup is map,
    D is ValueWithUnits, strip is ValueWithUnits, partWidth is ValueWithUnits) returns map
{
    const baseL = alongRim - 2 * cup.baseInset;
    const baseW = acrossRim - 2 * cup.baseInset;
    const pitch = D + definition.webWidth;
    const avail = baseW - definition.sideWall - strip + definition.webWidth;
    const count = max(0, floor(avail / pitch));
    // a cut whose corner sits (x, y) in from the sides keeps a full wall at the cut corner when x + y >= corner
    const corner = cup.baseCorner + definition.endWall * sqrt(2);
    const front = definition.sideWall + max(0 * millimeter, min(avail - count * pitch, corner - definition.endWall - definition.sideWall));
    var xStart = [];
    var perTrough = [];
    var capacity = 0;
    for (var i = 0; i < count; i += 1)
    {
        const fromFront = front + i * pitch;
        const toSide = min(fromFront, baseW - fromFront - D);
        const x = max(definition.endWall, corner - toSide);
        const run = baseL - 2 * x - CAPACITY_SLACK;
        const split = definition.dividerNotch && definition.addDivider == true;
        const n = split ? 2 * max(0, floor((run - DIVIDER_SLOT) / 2 / partWidth)) : max(0, floor(run / partWidth));
        xStart = append(xStart, x);
        perTrough = append(perTrough, n);
        capacity += n;
    }
    return { "count" : count, "capacity" : capacity, "baseL" : baseL, "baseW" : baseW, "front" : front, "xStart" : xStart, "perTrough" : perTrough };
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

/**
 * Triangular prism for the label chamfer: a 45-degree face through (yLo, zLo) rising toward the back,
 * closed above the rim, sketched at x = xa and extruded to x = xb. Returns the tool body.
 */
function chamferTool(context is Context, id is Id, yLo is ValueWithUnits, zLo is ValueWithUnits, zTop is ValueWithUnits, xa is ValueWithUnits, xb is ValueWithUnits) returns Query
{
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(xa, 0 * millimeter, 0 * millimeter), vector(1, 0, 0), vector(0, 1, 0)) });
    const top = zTop + 1 * millimeter;
    // sketch x = world Y, sketch y = world Z
    skPolyline(sk, "tri", { "points" : [
                vector(yLo, zLo),
                vector(yLo + (top - zLo), top),
                vector(yLo, top),
                vector(yLo, zLo)
            ] });
    skSolve(sk);
    opExtrude(context, id + "cut", {
            "entities" : qSketchRegion(id + "sk"),
            "direction" : vector(1, 0, 0),
            "endBound" : BoundingType.BLIND,
            "endDepth" : xb - xa
        });
    opDeleteBodies(context, id + "delSk", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
    return qCreatedBy(id + "cut", EntityType.BODY);
}

function resolveBearing(definition is map) returns map
{
    if (definition.bearing == BearingType.CUSTOM)
        return { "shape" : definition.boreShape, "bore" : definition.boreSize, "od" : definition.bearingOD, "flange" : definition.flangeOD, "width" : definition.bearingWidth, "parts" : "" };
    const r = BEARINGS[definition.bearing];
    return { "shape" : r.shape, "bore" : r.bore * inch, "od" : r.od * inch, "flange" : r.flange * inch, "width" : r.width * inch, "label" : r.label, "parts" : r.parts };
}

/** Label for the chosen bearing: the preset's, or one built from a custom bearing's sizes. */
function bearingLabel(definition is map, b is map) returns string
{
    if (definition.bearing != BearingType.CUSTOM)
        return BEARINGS[definition.bearing].label;
    const shapeName = (b.shape == BoreShape.HEX) ? "hex" : ((b.shape == BoreShape.ROUNDED_HEX) ? "rounded hex" : "ID");
    return roundToPrecision(b.bore / inch, 3) ~ "\" " ~ shapeName ~ " " ~ roundToPrecision(b.od / inch, 3) ~ "\" OD";
}

/**
 * The estimated load as real-looking parts: race, flange and bore, standing face to face on each trough's floor.
 * They form one closed composite part, separate from the bin, so the bin can still be exported on its own.
 */
function drawParts(context is Context, id is Id, b is map, lay is map,
    yFront is ValueWithUnits, D is ValueWithUnits, w is ValueWithUnits, zc is ValueWithUnits, split is boolean)
{
    const r = b.flange / 2;
    const zb = zc - (D / 2 - r) + 0.01 * millimeter;   // resting on the trough floor
    const len = 0.97 * b.width;                        // a hair short, so neighbours read as separate pieces
    var spots = [];
    for (var i = 0; i < lay.count; i += 1)
    {
        const yi = yFront + D / 2 + i * (D + w);
        const n = lay.perTrough[i];
        const xs = -lay.baseL / 2 + lay.xStart[i] + CAPACITY_SLACK / 2;
        for (var j = 0; j < n; j += 1)
        {
            // with the divider in, the second half is filled from the far end
            const x = (split && j >= n / 2) ? (-xs - (n - j) * b.width) : (xs + j * b.width);
            spots = append(spots, vector(x, yi, zb));
        }
    }
    const o = spots[0];
    const X = vector(1, 0, 0);
    fCylinder(context, id + "race", { "bottomCenter" : o, "topCenter" : o + X * len, "radius" : b.od / 2 });
    const part = qUnion([qCreatedBy(id + "race", EntityType.BODY), qCreatedBy(id + "flange", EntityType.BODY)]);
    if (b.flange > b.od + 0.1 * millimeter)
    {
        fCylinder(context, id + "flange", { "bottomCenter" : o, "topCenter" : o + X * min(0.0625 * inch, b.width / 3), "radius" : r });
        opBoolean(context, id + "join", { "tools" : part, "operationType" : BooleanOperationType.UNION });
    }
    if (b.shape == BoreShape.HEX)
    {
        const sk = newSketchOnPlane(context, id + "hexSk", { "sketchPlane" : plane(o - X * millimeter, X, vector(0, 1, 0)) });
        skRegularPolygon(sk, "hex", { "center" : vector(0, 0) * millimeter, "firstVertex" : vector(b.bore / 2 / cos(30 * degree), 0 * millimeter), "sides" : 6 });
        skSolve(sk);
        opExtrude(context, id + "bore", { "entities" : qSketchRegion(id + "hexSk"), "direction" : X, "endBound" : BoundingType.BLIND, "endDepth" : b.width + 2 * millimeter });
        opDeleteBodies(context, id + "delHexSk", { "entities" : qCreatedBy(id + "hexSk", EntityType.BODY) });
    }
    else
        fCylinder(context, id + "bore", { "bottomCenter" : o - X * millimeter, "topCenter" : o + X * (b.width + millimeter), "radius" : b.bore / 2 });
    opBoolean(context, id + "boreCut", { "tools" : qCreatedBy(id + "bore", EntityType.BODY), "targets" : part, "operationType" : BooleanOperationType.SUBTRACTION });
    var transforms = [];
    var names = [];
    for (var i = 1; i < size(spots); i += 1)
    {
        transforms = append(transforms, transform(spots[i] - o));
        names = append(names, "p" ~ i);
    }
    if (size(transforms) > 0)
        opPattern(context, id + "pattern", { "entities" : part, "transforms" : transforms, "instanceNames" : names });
    const all = qUnion([part, qCreatedBy(id + "pattern", EntityType.BODY)]);
    const steel = color(0.62, 0.64, 0.67);
    setProperty(context, { "entities" : all, "propertyType" : PropertyType.APPEARANCE, "value" : steel });
    opCreateCompositePart(context, id + "group", { "bodies" : all, "closed" : true });
    const group = qCreatedBy(id + "group", EntityType.BODY);
    setProperty(context, { "entities" : group, "propertyType" : PropertyType.APPEARANCE, "value" : steel });
    setProperty(context, { "entities" : group, "propertyType" : PropertyType.NAME, "value" : "Parts shown (" ~ size(spots) ~ ") - not for printing" });
}

function defaultLabel(definition is map) returns string
{
    if (definition.bearing == undefined || definition.bearing == BearingType.CUSTOM)
        return "";
    return BEARINGS[definition.bearing].label;
}

/** Prefill the label from the bearing preset and follow preset changes unless the user typed their own. */
export function bearingBinEditLogic(context is Context, id is Id, oldDefinition is map, definition is map, isCreating is boolean) returns map
{
    definition = startCustomCup(oldDefinition, definition);
    const newLabel = defaultLabel(definition);
    if (oldDefinition == {} || oldDefinition.bearing == undefined)
    {
        if (definition.description == undefined || definition.description == "")
            definition.description = newLabel;
        return definition;
    }
    if (oldDefinition.bearing != definition.bearing)
    {
        const oldLabel = defaultLabel(oldDefinition);
        if (definition.description == undefined || definition.description == "" || definition.description == oldLabel)
            definition.description = newLabel;
    }
    return definition;
}



// ---------------------------------------------------------------------------------------------------
// DeWalt Shaft Collar Bin
// ---------------------------------------------------------------------------------------------------
// The bearing bin with shaft collars in place of bearings: collars stand on edge in the same U troughs,
// the bore-check post takes a collar's bore, and the label names the collar and its part number.
// Sizes: REV-21-1912 / -1911 (1.38" OD, 0.50" body plus a 0.03" hub each side) and REV-21-2900 (1.10" OD,
// 0.25" wide; its clamp ear reaches about 0.62" from centre, so the trough is sized for 1.25") from the REV
// drawings; WCP clamping collars from the "Clamping Shaft Collars" drawing. SplineXS gets no bore-check post
// (no spline post shape here).
export enum CollarPart
{
    annotation { "Name" : "REV-21-1912 (1/2\" hex, 2-piece plastic, 1.38\" OD)" }
    REV_21_1912,
    annotation { "Name" : "REV-21-1911 (1/2\" hex, 1-piece plastic, 1.38\" OD)" }
    REV_21_1911,
    annotation { "Name" : "REV-21-2900 (1/2\" hex, aluminum M3 clamp, 1.10\" OD)" }
    REV_21_2900,
    annotation { "Name" : "WCP-0799 (1/2\" hex, 1.0\" OD)" }
    WCP_0799,
    annotation { "Name" : "WCP-0071 (1/2\" hex split, 1.0\" OD)" }
    WCP_0071,
    annotation { "Name" : "WCP-0800 (1/2\" hex split, 1.125\" OD)" }
    WCP_0800,
    annotation { "Name" : "WCP-0324 (1/2\" hex split, 1.125\" OD)" }
    WCP_0324,
    annotation { "Name" : "WCP-0798 (1/2\" round, 1.0\" OD)" }
    WCP_0798,
    annotation { "Name" : "WCP-0797 (3/8\" hex, 0.875\" OD)" }
    WCP_0797,
    annotation { "Name" : "WCP-0796 (3/8\" round, 0.875\" OD)" }
    WCP_0796,
    annotation { "Name" : "WCP-0795 (8 mm round, 0.708\" OD)" }
    WCP_0795,
    annotation { "Name" : "WCP-1125 (SplineXS split, 0.708\" OD (no bore-check post))" }
    WCP_1125,
    annotation { "Name" : "Custom" }
    CUSTOM
}

const COLLARS = {
    (CollarPart.REV_21_1912) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1.38, "trough" : 1.38, "width" : 0.56, "boreName" : "1/2\" hex", "pn" : "REV-21-1912", "post" : true },
    (CollarPart.REV_21_1911) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1.38, "trough" : 1.38, "width" : 0.56, "boreName" : "1/2\" hex", "pn" : "REV-21-1911", "post" : true },
    (CollarPart.REV_21_2900) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1.1, "trough" : 1.25, "width" : 0.25, "boreName" : "1/2\" hex", "pn" : "REV-21-2900", "post" : true },
    (CollarPart.WCP_0799) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1, "trough" : 1, "width" : 0.25, "boreName" : "1/2\" hex", "pn" : "WCP-0799", "post" : true },
    (CollarPart.WCP_0071) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1, "trough" : 1, "width" : 0.25, "boreName" : "1/2\" hex", "pn" : "WCP-0071", "post" : true },
    (CollarPart.WCP_0800) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1.125, "trough" : 1.125, "width" : 0.375, "boreName" : "1/2\" hex", "pn" : "WCP-0800", "post" : true },
    (CollarPart.WCP_0324) : { "shape" : BoreShape.HEX, "bore" : 0.5, "od" : 1.125, "trough" : 1.125, "width" : 0.375, "boreName" : "1/2\" hex", "pn" : "WCP-0324", "post" : true },
    (CollarPart.WCP_0798) : { "shape" : BoreShape.ROUND, "bore" : 0.5, "od" : 1, "trough" : 1, "width" : 0.25, "boreName" : "1/2\" round", "pn" : "WCP-0798", "post" : true },
    (CollarPart.WCP_0797) : { "shape" : BoreShape.HEX, "bore" : 0.375, "od" : 0.875, "trough" : 0.875, "width" : 0.25, "boreName" : "3/8\" hex", "pn" : "WCP-0797", "post" : true },
    (CollarPart.WCP_0796) : { "shape" : BoreShape.ROUND, "bore" : 0.375, "od" : 0.875, "trough" : 0.875, "width" : 0.25, "boreName" : "3/8\" round", "pn" : "WCP-0796", "post" : true },
    (CollarPart.WCP_0795) : { "shape" : BoreShape.ROUND, "bore" : 0.315, "od" : 0.708, "trough" : 0.708, "width" : 0.25, "boreName" : "8mm round", "pn" : "WCP-0795", "post" : true },
    (CollarPart.WCP_1125) : { "shape" : BoreShape.ROUND, "bore" : 0.315, "od" : 0.708, "trough" : 0.708, "width" : 0.25, "boreName" : "SplineXS", "pn" : "WCP-1125", "post" : false }
};

annotation { "Feature Type Name" : "DeWalt Shaft Collar Bin",
        "Feature Type Description" : "DeWalt organizer cup for shaft collars standing on edge in troughs, with a bore-check post and an engraved label.",
        "Editing Logic Function" : "collarBinEditLogic" }
export const dewaltShaftCollarBin = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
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
        annotation { "Name" : "Troughs run along", "Default" : TroughDirection.AUTO, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.troughDirection is TroughDirection;
        annotation { "Name" : "Shaft collar", "Default" : CollarPart.REV_21_1912, "UIHint" : [UIHint.REMEMBER_PREVIOUS_VALUE, UIHint.SHOW_LABEL] }
        definition.collar is CollarPart;
        if (definition.collar == CollarPart.CUSTOM)
        {
            annotation { "Name" : "Bore shape", "UIHint" : [UIHint.SHOW_LABEL] }
            definition.boreShape is BoreShape;
            annotation { "Name" : "Bore size (hex: across flats)" }
            isLength(definition.boreSize, { (inch) : [0.1, 0.5, 2], (millimeter) : 12.7 } as LengthBoundSpec);
            annotation { "Name" : "Outside diameter (include any clamp ear)" }
            isLength(definition.collarOD, { (inch) : [0.25, 1.125, 3], (millimeter) : 28.575 } as LengthBoundSpec);
            annotation { "Name" : "Width" }
            isLength(definition.collarWidth, { (inch) : [0.05, 0.375, 2], (millimeter) : 9.525 } as LengthBoundSpec);
            annotation { "Name" : "Label text" }
            definition.customName is string;
        }
        annotation { "Name" : "Space between collars (wall between troughs)" }
        isLength(definition.webWidth, { (inch) : [0.05, 0.125, 0.5], (millimeter) : 3.2 } as LengthBoundSpec);
        annotation { "Name" : "Add estimated max quantity to the label", "Default" : true }
        definition.labelQty is boolean;
        annotation { "Name" : "Add the part number to the label", "Default" : true }
        definition.labelParts is boolean;
        annotation { "Name" : "Show the parts in the bin", "Default" : false }
        definition.showFit is boolean;
        annotation { "Name" : "Notch for a thin divider at the halfway point", "Default" : false }
        definition.dividerNotch is boolean;
        if (definition.dividerNotch)
        {
            annotation { "Name" : "Add the divider as a separate part", "Default" : false }
            definition.addDivider is boolean;
        }
        annotation { "Name" : "Add bore-check post", "Default" : true }
        definition.boreCheck is boolean;
        if (definition.boreCheck)
        {
            annotation { "Name" : "Post at", "UIHint" : [UIHint.SHOW_LABEL] }
            definition.boreCheckEnd is BoreCheckEnd;
        }
        annotation { "Name" : "Label placement", "Default" : LabelStyle.CHAMFER_45, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.labelStyle is LabelStyle;
        annotation { "Name" : "Engrave label", "Default" : true }
        definition.engrave is boolean;
        if (definition.engrave)
        {
            annotation { "Name" : "Label as inlay part (multi-color printing)", "Default" : false }
            definition.labelInlay is boolean;
            if (definition.labelInlay)
            {
                annotation { "Name" : "Label inlay color", "Default" : InlayColor.WHITE, "UIHint" : [UIHint.SHOW_LABEL] }
                definition.inlayColor is InlayColor;
            }
        }
        annotation { "Name" : "Mate connector at each trough", "Default" : true }
        definition.mateConnectors is boolean;
        annotation { "Name" : "Bin color (Bambu PLA Basic)", "Default" : BinColor.GRAY, "UIHint" : [UIHint.SHOW_LABEL] }
        definition.binColor is BinColor;
        annotation { "Group Name" : "Label details", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Text height" }
            isLength(definition.textHeight, { (inch) : [0.1, 0.45, 1], (millimeter) : 11 } as LengthBoundSpec);
            annotation { "Name" : "Text depth" }
            isLength(definition.textDepth, { (inch) : [0.02, 0.125, 0.3], (millimeter) : 3.2 } as LengthBoundSpec);
        }
    }
    {
        definition = withCupSize(definition);
        var c;
        if (definition.collar == CollarPart.CUSTOM)
        {
            c = { "shape" : definition.boreShape, "bore" : definition.boreSize / inch, "od" : definition.collarOD / inch,
                  "trough" : definition.collarOD / inch, "width" : definition.collarWidth / inch,
                  "boreName" : "", "pn" : "", "post" : true };
        }
        else
            c = COLLARS[definition.collar];
        var desc = "";
        if (definition.collar == CollarPart.CUSTOM)
            desc = definition.customName;
        if (desc == "")
            desc = (c.boreName != "" ? c.boreName ~ " " : "") ~ "collar " ~ roundToPrecision(c.od, 3) ~ "\" OD";
        const inlay = definition.engrave && definition.labelInlay == true;
        // a shaft collar is a flangeless "bearing" whose OD is the collar's (or its clamp ear's) envelope
        const b = {
            "cupSize" : CupSize.CUSTOM,   // sizes already looked up above
            "troughDirection" : definition.troughDirection,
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
            "bearing" : BearingType.CUSTOM,
            "boreShape" : c.shape, "boreSize" : c.bore * inch,
            "bearingOD" : c.trough * inch, "flangeOD" : c.trough * inch, "bearingWidth" : c.width * inch,
            "webWidth" : definition.webWidth,
            "autoLabel" : false, "description" : desc,
            "labelQty" : definition.labelQty,
            "labelParts" : definition.labelParts && c.pn != "", "partNumbers" : c.pn,
            "showFit" : definition.showFit,
            "binHeight" : definition.binHeight, "splitHeight" : definition.splitHeight,
            "dividerNotch" : definition.dividerNotch, "addDivider" : definition.dividerNotch && definition.addDivider == true,
            "boreCheck" : definition.boreCheck && c.post,
            "boreCheckEnd" : (definition.boreCheckEnd is BoreCheckEnd) ? definition.boreCheckEnd : BoreCheckEnd.LEFT,
            "labelStyle" : definition.labelStyle,
            "chamferFull" : true, "chamferShelf" : 0.125 * inch, "chamferWidth" : 0.5 * inch,
            "engrave" : definition.engrave,
            "labelInlay" : inlay,
            "inlayColor" : inlay ? definition.inlayColor : InlayColor.WHITE,
            "mateConnectors" : definition.mateConnectors,
            "binColor" : definition.binColor,
            "channelClearance" : 0.005 * inch, "sideWall" : 1.6 * millimeter, "endWall" : 1.6 * millimeter,
            "minLabelStrip" : 0.5 * inch, "endBrace" : 3 * millimeter,
            "pocketGap" : 0.04 * inch, "postGap" : 0.015 * inch,
            "pocketDepth" : 11 * millimeter, "postHeight" : 0.25 * inch,
            "textHeight" : definition.textHeight, "textDepth" : definition.textDepth,
            "flipText" : true,
            "binName" : "DeWalt Collar Bin"
        };
        callSubfeatureAndProcessStatus(id, dewaltBearingBin, context, id + "bb", b);
    });

/** Keep the custom fields in step with the chosen collar so switching to Custom starts from it. */
export function collarBinEditLogic(context is Context, id is Id, oldDefinition is map, definition is map,
    isCreating is boolean, specifiedParameters is map, hiddenBodies is Query) returns map
{
    definition = startCustomCup(oldDefinition, definition);
    if (definition.collar != CollarPart.CUSTOM || oldDefinition.collar == undefined || oldDefinition.collar == CollarPart.CUSTOM)
        return definition;
    const c = COLLARS[oldDefinition.collar];
    if (c == undefined)
        return definition;
    definition.boreShape = c.shape;
    definition.boreSize = c.bore * inch;
    definition.collarOD = c.trough * inch;
    definition.collarWidth = c.width * inch;
    return definition;
}
