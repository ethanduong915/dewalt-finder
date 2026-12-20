// Copied by a script from the DeWalt bin FeatureScripts in Onshape, so both use the same sizes. Cups in mm, parts in inches (metric threads in mm).
export const CUPS = {
  LARGE: {"cupLength": 161.5, "cupWidth": 110.34, "cupHeight": 48.6, "beadHeight": 1.75, "bandWidth": 107.65, "stepDepth": 14.92, "bodyTopWidth": 103.78, "bodyBaseWidth": 102.91, "rimCorner": 6.7, "bodyCorner": 9.0},
  SMALL: {"cupLength": 110.0, "cupWidth": 80.0, "cupHeight": 49.07, "beadHeight": 1.75, "bandWidth": 78.0, "stepDepth": 14.92, "bodyTopWidth": 75.0, "bodyBaseWidth": 74.1, "rimCorner": 6.7, "bodyCorner": 9.0}
};
export const BEARINGS = {
  HEX_0500_OD1125: {"shape": "HEX", "bore": 0.5, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "0.5\" hex 1.125\" OD", "parts": "am-2986 / WCP-0783 / REV-21-1915 / TTB-0001", "name": "1/2\" hex, 1.125\" OD flanged (AndyMark am-2986, WCP-0783, REV-21-1915, TTB-0001)"},
  ROUNDED_HEX_0541_OD1125: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "0.5\" rounded hex 1.125\" OD", "parts": "WCP-0785 / REV-21-1916 / TTB-0014", "name": "1/2\" rounded hex, 1.125\" OD flanged (WCP-0785, REV-21-1916, TTB-0014)"},
  ROUND_0500_OD1125: {"shape": "ROUND", "bore": 0.5, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "0.5\" ID 1.125\" OD", "parts": "FR8ZZ / WCP-0781 / TTB-0025", "name": "1/2\" round, 1.125\" OD flanged (FR8ZZ, WCP-0781, TTB-0025)"},
  ROUND_0500_OD1000: {"shape": "ROUND", "bore": 0.5, "od": 1.0, "flange": 1.1, "width": 0.281, "label": "0.5\" ID 1.0\" OD", "parts": "WCP-2059", "name": "1/2\" round, 1.0\" OD flanged (WCP-2059)"},
  ROUND_0500_OD0875: {"shape": "ROUND", "bore": 0.5, "od": 0.875, "flange": 0.965, "width": 0.281, "label": "0.5\" ID 0.875\" OD", "parts": "WCP-2056", "name": "1/2\" round, 0.875\" OD flanged (WCP-2056)"},
  ROUNDED_HEX_0541_OD1000: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 1.0, "flange": 1.1, "width": 0.281, "label": "0.5\" rounded hex 1.0\" OD", "parts": "REV-21-3197 / WCP-2058", "name": "1/2\" rounded hex, 1.0\" OD flanged (REV-21-3197, WCP-2058)"},
  ROUNDED_HEX_0541_OD0875: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 0.875, "flange": 0.965, "width": 0.281, "label": "0.5\" rounded hex 0.875\" OD", "parts": "WCP-2057", "name": "1/2\" rounded hex, 0.875\" OD flanged (WCP-2057)"},
  HEX_0375_OD1125: {"shape": "HEX", "bore": 0.375, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "0.375\" hex 1.125\" OD", "parts": "am-0692 / WCP-1507", "name": "3/8\" hex, 1.125\" OD flanged (AndyMark am-0692, WCP-1507)"},
  ROUND_0375_OD1125: {"shape": "ROUND", "bore": 0.375, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "0.375\" ID 1.125\" OD", "parts": "WCP-0780", "name": "3/8\" round, 1.125\" OD flanged (WCP-0780)"},
  ROUND_0375_OD1000: {"shape": "ROUND", "bore": 0.375, "od": 1.0, "flange": 1.1, "width": 0.281, "label": "0.375\" ID 1.0\" OD", "parts": "WCP-2060", "name": "3/8\" round, 1.0\" OD flanged (WCP-2060)"},
  HEX_0375_OD0875: {"shape": "HEX", "bore": 0.375, "od": 0.875, "flange": 0.975, "width": 0.281, "label": "0.375\" hex 0.875\" OD", "parts": "am-4489", "name": "3/8\" hex, 0.875\" OD flanged (AndyMark am-4489)"},
  ROUNDED_HEX_0403_OD0875: {"shape": "ROUNDED_HEX", "bore": 0.403, "od": 0.875, "flange": 0.97, "width": 0.281, "label": "0.375\" rounded hex 0.875\" OD", "parts": "WCP-0784 / TTB-0028", "name": "3/8\" rounded hex, 0.875\" OD flanged (WCP-0784, TTB-0028)"},
  ROUNDED_HEX_0403_OD1000: {"shape": "ROUNDED_HEX", "bore": 0.403, "od": 1.0, "flange": 1.1, "width": 0.281, "label": "0.375\" rounded hex 1.0\" OD", "parts": "WCP-2061", "name": "3/8\" rounded hex, 1.0\" OD flanged (WCP-2061)"},
  ROUND_0375_OD0875: {"shape": "ROUND", "bore": 0.375, "od": 0.875, "flange": 0.969, "width": 0.281, "label": "0.375\" ID 0.875\" OD", "parts": "FR6ZZ / WCP-0779 / TTB-0008", "name": "3/8\" round, 0.875\" OD flanged (FR6ZZ, WCP-0779, TTB-0008)"},
  ROUND_0250_OD0625: {"shape": "ROUND", "bore": 0.25, "od": 0.625, "flange": 0.718, "width": 0.196, "label": "0.25\" ID 0.625\" OD", "parts": "FR4ZZ / WCP-0042", "name": "1/4\" round, 0.625\" OD flanged (FR4ZZ, WCP-0042)"},
  ROUND_0250_OD0875: {"shape": "ROUND", "bore": 0.25, "od": 0.875, "flange": 0.965, "width": 0.281, "label": "0.25\" ID 0.875\" OD", "parts": "WCP-2055", "name": "1/4\" round, 0.875\" OD flanged (WCP-2055)"},
  ROUND_0250_OD0500: {"shape": "ROUND", "bore": 0.25, "od": 0.5, "flange": 0.547, "width": 0.188, "label": "0.25\" ID 0.5\" OD", "parts": "WCP-0072", "name": "1/4\" round, 0.5\" OD flanged (WCP-0072)"},
  ROUND_0750_OD1375: {"shape": "ROUND", "bore": 0.75, "od": 1.375, "flange": 1.512, "width": 0.437, "label": "0.75\" ID 1.375\" OD", "parts": "WCP-0782", "name": "3/4\" round, 1.375\" OD flanged (WCP-0782)"},
  ROUND_0472_OD0945: {"shape": "ROUND", "bore": 0.472, "od": 0.945, "flange": 1.043, "width": 0.236, "label": "12mm ID 24mm OD", "parts": "WCP-1734", "name": "12 mm round, 24 mm OD flanged (WCP-1734)"},
  ROUND_0669_OD1024: {"shape": "ROUND", "bore": 0.669, "od": 1.024, "flange": 1.102, "width": 0.197, "label": "17mm ID 26mm OD", "parts": "WCP-2372", "name": "17 mm round, 26 mm OD flanged (WCP-2372)"},
  ROUND_1181_OD1653: {"shape": "ROUND", "bore": 1.181, "od": 1.653, "flange": 1.772, "width": 0.276, "label": "30mm ID 42mm OD", "parts": "WCP-0299", "name": "30 mm round, 42 mm OD flanged (WCP-0299)"},
  SPLINE_15T_OD1125: {"shape": "ROUND", "bore": 0.315, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "15T spline 1.125\" OD", "parts": "REV-21-3294", "name": "15T spline, 1.125\" OD flanged (REV-21-3294; round post)"},
  ROUND_0315_OD0875: {"shape": "ROUND", "bore": 0.315, "od": 0.875, "flange": 0.965, "width": 0.281, "label": "0.315\" ID 0.875\" OD", "parts": "WCP-2054", "name": "0.315\" round (8 mm), 0.875\" OD flanged (WCP-2054)"},
  ROUND_0315_OD0630: {"shape": "ROUND", "bore": 0.315, "od": 0.63, "flange": 0.709, "width": 0.197, "label": "8mm ID 16mm OD", "parts": "WCP-1508", "name": "8 mm round, 16 mm OD flanged (WCP-1508)"},
  ROUND_0302_OD0875: {"shape": "ROUND", "bore": 0.302, "od": 0.875, "flange": 0.969, "width": 0.281, "label": "0.302\" ID 0.875\" OD", "parts": "217-5830", "name": "0.302\" round (spline shaft), 0.875\" OD flanged (CTRE 217-5830)"},
  ROUND_0190_OD0875: {"shape": "ROUND", "bore": 0.19, "od": 0.875, "flange": 0.97, "width": 0.281, "label": "#10 ID 0.875\" OD", "parts": "REV-21-3199", "name": "#10 clearance, 0.875\" OD flanged (REV-21-3199)"},
  NEEDLE_0750_OD1000: {"shape": "ROUND", "bore": 0.75, "od": 1.0, "flange": 1.0, "width": 0.5, "label": "0.75\" needle 1.0\" OD", "parts": "REV-21-2386", "name": "3/4\" needle bearing, 1.0\" OD (REV-21-2386)"},
  VGROOVE_0375_OD1209: {"shape": "ROUND", "bore": 0.375, "od": 1.209, "flange": 1.209, "width": 0.437, "label": "0.375\" V-groove 1.209\" OD", "parts": "REV-29-1014", "name": "3/8\" V-groove bearing, 1.209\" OD (REV-29-1014)"},
  BUSHING_0541_OD0750: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 0.75, "flange": 0.85, "width": 0.313, "label": "13.75mm bushing 0.75\" OD", "parts": "REV-21-3900", "name": "1/2\" rounded hex bushing, 0.75\" OD flanged (REV-21-3900)"},
  BUSHING_0541_OD1000: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 1.0, "flange": 1.1, "width": 0.313, "label": "13.75mm bushing 1.0\" OD", "parts": "REV-21-3902", "name": "1/2\" rounded hex bushing, 1.0\" OD flanged (REV-21-3902)"},
  BUSHING_0541_OD1125: {"shape": "ROUNDED_HEX", "bore": 0.541, "od": 1.125, "flange": 1.225, "width": 0.313, "label": "13.75mm bushing 1.125\" OD", "parts": "REV-21-3903", "name": "1/2\" rounded hex bushing, 1.125\" OD flanged (REV-21-3903)"}
};
export const COLLARS = {
  REV_21_1912: {"shape": "HEX", "bore": 0.5, "od": 1.38, "trough": 1.38, "width": 0.56, "boreName": "1/2\" hex", "pn": "REV-21-1912", "post": true, "name": "REV-21-1912 (1/2\" hex, 2-piece plastic, 1.38\" OD)"},
  REV_21_1911: {"shape": "HEX", "bore": 0.5, "od": 1.38, "trough": 1.38, "width": 0.56, "boreName": "1/2\" hex", "pn": "REV-21-1911", "post": true, "name": "REV-21-1911 (1/2\" hex, 1-piece plastic, 1.38\" OD)"},
  REV_21_2900: {"shape": "HEX", "bore": 0.5, "od": 1.1, "trough": 1.25, "width": 0.25, "boreName": "1/2\" hex", "pn": "REV-21-2900", "post": true, "name": "REV-21-2900 (1/2\" hex, aluminum M3 clamp, 1.10\" OD)"},
  WCP_0799: {"shape": "HEX", "bore": 0.5, "od": 1, "trough": 1, "width": 0.25, "boreName": "1/2\" hex", "pn": "WCP-0799", "post": true, "name": "WCP-0799 (1/2\" hex, 1.0\" OD)"},
  WCP_0071: {"shape": "HEX", "bore": 0.5, "od": 1, "trough": 1, "width": 0.25, "boreName": "1/2\" hex", "pn": "WCP-0071", "post": true, "name": "WCP-0071 (1/2\" hex split, 1.0\" OD)"},
  WCP_0800: {"shape": "HEX", "bore": 0.5, "od": 1.125, "trough": 1.125, "width": 0.375, "boreName": "1/2\" hex", "pn": "WCP-0800", "post": true, "name": "WCP-0800 (1/2\" hex split, 1.125\" OD)"},
  WCP_0324: {"shape": "HEX", "bore": 0.5, "od": 1.125, "trough": 1.125, "width": 0.375, "boreName": "1/2\" hex", "pn": "WCP-0324", "post": true, "name": "WCP-0324 (1/2\" hex split, 1.125\" OD)"},
  WCP_0798: {"shape": "ROUND", "bore": 0.5, "od": 1, "trough": 1, "width": 0.25, "boreName": "1/2\" round", "pn": "WCP-0798", "post": true, "name": "WCP-0798 (1/2\" round, 1.0\" OD)"},
  WCP_0797: {"shape": "HEX", "bore": 0.375, "od": 0.875, "trough": 0.875, "width": 0.25, "boreName": "3/8\" hex", "pn": "WCP-0797", "post": true, "name": "WCP-0797 (3/8\" hex, 0.875\" OD)"},
  WCP_0796: {"shape": "ROUND", "bore": 0.375, "od": 0.875, "trough": 0.875, "width": 0.25, "boreName": "3/8\" round", "pn": "WCP-0796", "post": true, "name": "WCP-0796 (3/8\" round, 0.875\" OD)"},
  WCP_0795: {"shape": "ROUND", "bore": 0.315, "od": 0.708, "trough": 0.708, "width": 0.25, "boreName": "8mm round", "pn": "WCP-0795", "post": true, "name": "WCP-0795 (8 mm round, 0.708\" OD)"},
  WCP_1125: {"shape": "ROUND", "bore": 0.315, "od": 0.708, "trough": 0.708, "width": 0.25, "boreName": "SplineXS", "pn": "WCP-1125", "post": false, "name": "WCP-1125 (SplineXS split, 0.708\" OD (no bore-check post))"}
};
export const THREADS = {
  N4_40: {"label": "#4-40", "metric": false, "dia": 0.112, "socketD": 0.183, "socketH": 0.112, "buttonD": 0.213, "buttonH": 0.059, "flatD": 0.255, "flatH": 0.083, "insertHole": 0.156, "insertLen": 0.19},
  N6_32: {"label": "#6-32", "metric": false, "dia": 0.138, "socketD": 0.226, "socketH": 0.138, "buttonD": 0.262, "buttonH": 0.073, "flatD": 0.307, "flatH": 0.097, "insertHole": 0.187, "insertLen": 0.25},
  N8_32: {"label": "#8-32", "metric": false, "dia": 0.164, "socketD": 0.27, "socketH": 0.164, "buttonD": 0.312, "buttonH": 0.087, "flatD": 0.359, "flatH": 0.112, "insertHole": 0.219, "insertLen": 0.25},
  N10_24: {"label": "#10-24", "metric": false, "dia": 0.19, "socketD": 0.312, "socketH": 0.19, "buttonD": 0.361, "buttonH": 0.101, "flatD": 0.411, "flatH": 0.127, "insertHole": 0.25, "insertLen": 0.31},
  N10_32: {"label": "#10-32", "metric": false, "dia": 0.19, "socketD": 0.312, "socketH": 0.19, "buttonD": 0.361, "buttonH": 0.101, "flatD": 0.411, "flatH": 0.127, "insertHole": 0.25, "insertLen": 0.31},
  Q_20: {"label": "1/4-20", "metric": false, "dia": 0.25, "socketD": 0.375, "socketH": 0.25, "buttonD": 0.437, "buttonH": 0.132, "flatD": 0.531, "flatH": 0.161, "insertHole": 0.328, "insertLen": 0.375},
  M3: {"label": "M3", "metric": true, "dia": 3.0, "socketD": 5.5, "socketH": 3.0, "buttonD": 5.7, "buttonH": 1.65, "flatD": 6.72, "flatH": 1.86, "insertHole": 4.0, "insertLen": 5.8},
  M4: {"label": "M4", "metric": true, "dia": 4.0, "socketD": 7.0, "socketH": 4.0, "buttonD": 7.6, "buttonH": 2.2, "flatD": 8.96, "flatH": 2.48, "insertHole": 5.6, "insertLen": 8.2},
  M5: {"label": "M5", "metric": true, "dia": 5.0, "socketD": 8.5, "socketH": 5.0, "buttonD": 9.5, "buttonH": 2.75, "flatD": 11.2, "flatH": 3.1, "insertHole": 6.4, "insertLen": 9.5}
};
export const SPACERS = {
  HEX12_1_32: {"half": true, "len": 0.03125, "lenText": "1/32", "pn": "WCP-0786", "name": "1/2\" hex x 1/32\" (WCP-0786)"},
  HEX12_1_16: {"half": true, "len": 0.0625, "lenText": "1/16", "pn": "WCP-0787", "name": "1/2\" hex x 1/16\" (WCP-0787)"},
  HEX12_1_8: {"half": true, "len": 0.125, "lenText": "1/8", "pn": "WCP-0788", "name": "1/2\" hex x 1/8\" (WCP-0788)"},
  HEX12_1_4: {"half": true, "len": 0.25, "lenText": "1/4", "pn": "WCP-0789", "name": "1/2\" hex x 1/4\" (WCP-0789)"},
  HEX12_1_2: {"half": true, "len": 0.5, "lenText": "1/2", "pn": "WCP-0790", "name": "1/2\" hex x 1/2\" (WCP-0790)"},
  HEX12_1: {"half": true, "len": 1, "lenText": "1", "pn": "WCP-0791", "name": "1/2\" hex x 1\" (WCP-0791)"},
  HEX12_2: {"half": true, "len": 2, "lenText": "2", "pn": "WCP-0792", "name": "1/2\" hex x 2\" (WCP-0792)"},
  HEX38_1_32: {"half": false, "len": 0.03125, "lenText": "1/32", "pn": "WCP-0955", "name": "3/8\" hex x 1/32\" (WCP-0955)"},
  HEX38_1_16: {"half": false, "len": 0.0625, "lenText": "1/16", "pn": "WCP-0956", "name": "3/8\" hex x 1/16\" (WCP-0956)"},
  HEX38_1_8: {"half": false, "len": 0.125, "lenText": "1/8", "pn": "WCP-0957", "name": "3/8\" hex x 1/8\" (WCP-0957)"},
  HEX38_1_4: {"half": false, "len": 0.25, "lenText": "1/4", "pn": "WCP-0958", "name": "3/8\" hex x 1/4\" (WCP-0958)"},
  HEX38_1_2: {"half": false, "len": 0.5, "lenText": "1/2", "pn": "WCP-0959", "name": "3/8\" hex x 1/2\" (WCP-0959)"},
  HEX38_1: {"half": false, "len": 1, "lenText": "1", "pn": "WCP-0960", "name": "3/8\" hex x 1\" (WCP-0960)"},
  HEX38_2: {"half": false, "len": 2, "lenText": "2", "pn": "WCP-0961", "name": "3/8\" hex x 2\" (WCP-0961)"}
};
