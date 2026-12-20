# DeWalt Finder

Keeps track of what is in 5 to 30 DeWalt Pro organizer boxes, finds a part by name, size or part number, and plans the 3D printed bins.

- **Find:** type in the search bar. It names the box and the place, like box 2, A3–A4.
- **Move bins:** shows every box at once. Drag a bin to any place in any box; if the place is taken, the two swap. Name a box there too.
- **Import list:** paste a parts list or open a CSV file ([sample](sample-list.csv)). The app sorts the parts, picks bins and places them. Parts it can't name get red bins.
- **Add purchases:** tops up the bins that already hold a part and makes bins for the rest.
- **Bins to print:** copies a code for the *DeWalt Box From App* feature in Onshape, which builds every bin of a box.

## On your computer

Needs [Node.js](https://nodejs.org) 20.11 or newer. Double-click `Start DeWalt Finder.cmd`, or run `node server.mjs --open`. Boxes are saved in `data/`, which is not uploaded. `Start with phone access.cmd` lets phones on the same Wi-Fi look, not change.

## Hosted on Vercel

The hosted copy keeps its own boxes in a private Vercel Blob store. It needs a Blob store connected to the project. There is no sign-in: anyone with the address can see and change the boxes. The store keeps a copy of the boxes from before each day's first change. To bring boxes over, use *Save a backup file* on one copy and *Open a backup file* on the other.

## Checks

`npm test` compares the bin counts with counts from Onshape and checks the list import, layout, purchases and search.
