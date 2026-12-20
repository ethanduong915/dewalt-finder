// One small line drawing per category, 24 x 24, drawn in the text colour.
const hex = r => `<path d="M${[0, 1, 2, 3, 4, 5].map(i => (12 + r * Math.cos(i * Math.PI / 3)).toFixed(1) + " " + (12 + r * Math.sin(i * Math.PI / 3)).toFixed(1)).join("L")}Z"/>`;
const ring = r => `<circle cx="12" cy="12" r="${r}"/>`;
const SHANK = 'M7 10h14v4H7M11 10v4M14 10v4M17 10v4"/>';
const DRAWINGS = {
  "Socket head bolts": '<path d="M2 7.5h5v9H2z' + SHANK,
  "Button head bolts": '<path d="M7 7v10C3.5 16.5 2 14.5 2 12s1.5-4.5 5-5z' + SHANK,
  "Flat head bolts": '<path d="M2 6v12l5-4v-4z' + SHANK,
  "Pan head bolts": '<path d="M7 7v10H4.5A2.5 2.5 0 0 1 2 14.5v-5A2.5 2.5 0 0 1 4.5 7z' + SHANK,
  "Hex head bolts": '<path d="M2 6.5h5v11H2zM2 10h5M2 14h5' + SHANK,
  "Other bolts": '<path d="M2 7.5h5v9H2z' + SHANK,
  "Set screws": '<path d="M4 9h16v6H4zM8 9v6M12 9v6M16 9v6"/>',
  "Nuts": hex(10) + ring(4.5),
  "Washers": ring(9.5) + ring(4.5),
  "Rivets": '<path d="M5 8h14c0-3.5-3-5-7-5s-7 1.5-7 5zM9 8v13h6V8"/>',
  "Threaded inserts": '<path d="M7 3h10v18H7zM7 8h10M7 12h10M7 16h10M10 3v18M14 3v18"/>',
  "Standoffs": '<path d="M5 8h14v8H5zM2 10.5h3M2 13.5h3M19 10.5h3M19 13.5h3M5 12h14"/>',
  "Spacers": ring(9.5) + hex(5),
  "Bearings": ring(10) + ring(4) + '<circle cx="12" cy="5" r="1.6"/><circle cx="12" cy="19" r="1.6"/><circle cx="5" cy="12" r="1.6"/><circle cx="19" cy="12" r="1.6"/>',
  "Shafts & collars": ring(9.5) + ring(5) + '<path d="M12 2.5V7M9 2.9v4.8"/>',
  "Gears": ring(7) + ring(2.5) + '<path d="M12 1.5V5M12 19v3.5M1.5 12H5M19 12h3.5M4.6 4.6 7 7M17 17l2.4 2.4M19.4 4.6 17 7M7 17l-2.4 2.4"/>',
  "Sprockets & chain": '<rect x="1.5" y="8.5" width="11" height="7" rx="3.5"/><rect x="11.5" y="8.5" width="11" height="7" rx="3.5"/><circle cx="5" cy="12" r="1"/><circle cx="19" cy="12" r="1"/>',
  "Belts & pulleys": '<circle cx="6.5" cy="12" r="3"/><circle cx="17.5" cy="12" r="3"/><path d="M6.5 6.5h11a5.5 5.5 0 0 1 0 11h-11a5.5 5.5 0 0 1 0-11z"/>',
  "Wheels": ring(10) + ring(6.5) + ring(1.8) + '<path d="M12 5.5v4.7M12 13.8v4.7M5.5 12h4.7M13.8 12h4.7"/>',
  "Motors & servos": '<rect x="3" y="6" width="14" height="12" rx="2"/><path d="M17 10.5h5v3h-5M6.5 6v12M9.5 6v12"/>',
  "Electronics": '<rect x="5" y="5" width="14" height="14" rx="1.5"/><rect x="9" y="9" width="6" height="6"/><path d="M9 2v3M15 2v3M9 19v3M15 19v3M2 9h3M2 15h3M19 9h3M19 15h3"/>',
  "Sensors": '<circle cx="12" cy="15" r="3"/><path d="M7.5 10.5a6.4 6.4 0 0 1 9 0M4.5 7.5a10.6 10.6 0 0 1 15 0M12 18v3"/>',
  "Connectors & wire": '<path d="M8 8h8v5a4 4 0 0 1-8 0zM10 3v5M14 3v5M12 17c0 4 6 1 7 4"/>',
  "Pneumatics": '<rect x="2" y="7" width="13" height="10" rx="1"/><path d="M8 7v10M8 12h14M19 9.5v5M4 7V4M13 7V4"/>',
  "Springs & magnets": '<path d="M5 4v8a7 7 0 0 0 14 0V4h-4.5v8a2.5 2.5 0 0 1-5 0V4zM5 8h4.5M14.5 8H19"/>',
  "Tape, glue & ties": ring(9) + ring(4) + '<path d="M12 21h9.5v-3"/>',
  "Tools": '<path d="M14.5 6.5a4.5 4.5 0 0 1 6-4.2l-2.8 2.8 1.2 1.2L21.7 3.5a4.5 4.5 0 0 1-6 5.8L7 18a2.1 2.1 0 0 1-3-3z"/>',
  "Brackets & plates": '<path d="M4 3h6v11h11v6H4zM7 7v.01M7 11v.01M12 17v.01M17 17v.01"/>',
  "Not sorted": ring(10) + '<path d="M9 9.3a3 3 0 1 1 4.2 2.7c-.8.4-1.2 1-1.2 2M12 17v.01"/>',
  "Other parts": '<path d="M3 8l9-5 9 5v8l-9 5-9-5zM3 8l9 5 9-5M12 13v8"/>',
};
export const icon = group => `<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">${DRAWINGS[group] ?? DRAWINGS["Other parts"]}</svg>`;
