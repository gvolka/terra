# Terra

Terra is a Unity project that fills a site with modular tiles using wave function collapse (WFC). The tiles are placed by the Tessera generator and then cut to the shape of the site.

## How WFC works

Think of the grid as a board where every cell starts out undecided: any tile could still go there.

1. Pick the cell with the fewest options left.
2. Collapse it: choose one of its possible tiles at random.
3. Pass it on: the neighbours drop any tile that can't sit next to the new one.
4. Repeat until every cell has a tile.

If a cell runs out of options, the generator steps back and tries a different choice.

The rules come from the tiles themselves. Each face of a tile is painted with a colour from the palette, and two tiles can only touch where their colours match. So you never write the rules by hand, you just paint the tiles.

## How to run

1. Open the project in Unity 2021.3.
2. Open `Assets/All/New.unity`.
3. Select the `Generator` object and press Generate in its inspector.
4. Press Play, then Space to cut the tiles to the site.
