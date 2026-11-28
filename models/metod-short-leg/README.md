# METOD short plinth leg

Replacement threaded parts for the IKEA METOD cabinet leg. They clip into the **existing IKEA mounting plate** and make the leg adjustable from **40 mm to 57 mm** total height (floor to cabinet underside), instead of the stock 70 mm minimum.

- **Onshape:** [MetodShortLeg Part Studio](https://cad.onshape.com/documents/54f6ca03dc2d0d3bd4234634/w/f95daf786a7e2c39bb8e4ce8/e/cd96236ca71b6406c325344e) (custom FeatureScript feature `MetodShortLeg`, every dimension is a feature parameter)
- **Printer:** Bambu Lab A1 (max 256 × 256 × 256 mm)
- **Overall size:** foot Ø50 × 27 mm, insert 55 × 36 × 32.5 mm

![Section at 40 and 57 mm](images/section-min-max.png)

## Parts

| Part | Replaces | File |
|---|---|---|
| Foot | The round-based foot tube | `metod-short-leg-foot.stl` / `.step` |
| Insert | The oval-topped threaded insert that clips into the plate | `metod-short-leg-insert.stl` / `.step` |
| Both, laid out on one plate | | `metod-short-leg-plate.3mf` |

The STL/3MF files are already in print orientation.

## How it gets shorter

The original has an externally threaded insert screwing *down into* a foot tube, so the tube can never be shorter than the thread, and the leg bottoms out at 70 mm.

This version flips that around. The foot is a solid threaded **post** and the insert has the **internal** thread, running all the way up to the floor of the oval cup. At 40 mm the post rises up to just under the cup floor (level with the flange top), leaving the cup itself empty, and the insert's sleeve drops into a groove in the foot's base. That recovers the height while still keeping thread engagement:

| Total height | Thread engagement |
|---|---|
| 40 mm (min, insert bottoms out in the groove) | 24.5 mm |
| 48 mm | 16.5 mm (5.5 turns) |
| 57 mm (max) | 7.5 mm (2.5 turns) |

One full turn of the foot = 3 mm of height. Don't go above 57 mm; the feature warns if you change parameters and engagement drops under 2 turns. If the plate turns out to leave the space above the bore empty, set `postRise` to 6 mm: the post then rises into the cup and the range goes back to 60 mm with 10.5 mm engaged.

## Print settings

| Setting | Value |
|---|---|
| Material | **PETG** (PLA works but creeps under constant load, especially near a dishwasher or oven) |
| Nozzle | 0.4 mm |
| Layer height | 0.2 mm (0.16 mm gives slightly smoother threads) |
| Wall loops | 6 |
| Top / bottom shell layers | 6 / 6 |
| Infill | 60% gyroid |
| Supports | None |
| Plate | Textured PEI |
| Orientation | Foot: base down. Insert: cup rim down on the bed, sleeve pointing up |

Both parts print with the screw axis vertical, so the cabinet's weight squeezes the layers together and never pulls them apart. The 45° thread flanks print without supports. The insert's flange is a 2.5 mm overhang ring, and the flange/cup floor bridges about 28 mm across the inside of the rim. The A1 handles both without supports. If the bridge sags, enable supports for that part only.

Strength check (PETG, rough numbers): the post core is Ø21.8 mm solid (about 370 mm² of cross-section), and the thread shear area at the 57 mm setting is roughly 270 mm². Either one holds several kN, against a typical loaded base cabinet at well under 1 kN per leg.

## Assembly

1. Push the insert's oval cup up into the plate's oval socket, the same way the original insert sits. The bore is off-centre in the oval, same as the original, so the leg ends up in the stock position.
2. Screw the foot up into the insert until it bottoms out (40 mm), then unscrew to level the cabinet.

## Assumptions to check before printing a full set

Measured from photos with a tape measure, so treat these as best estimates. They are all parameters in the Onshape feature and in `source/metod_short_leg.py`:

| Parameter | Value | How it was set |
|---|---|---|
| Oval plug length × width | 50 × 31 mm | Photo with the original insert next to the 31 mm foot tube |
| Flange lip / thickness | 2.5 / 3 mm | Side photo: thin strip under the plate |
| Bore offset from oval centre | 9.5 mm | Top view of the original insert |
| Plate thickness above flange | 12 mm | Side photo, scaled to the stated 70 mm minimum height |
| Oval cup height into the plate | 7 mm | Visible height of the original's oval cup above its flange |
| Cup rim wall / cup depth | 1.6 mm / 7 mm | Thin rim; the inside is recessed down to the flange top, matching the original |
| Thread | 24 mm major, 3 mm pitch, 45° flanks, 0.25 mm radial clearance | New thread, not compatible with the IKEA parts |

**Print the insert first** and test-fit it in the plate. If the oval is loose or tight, change `ovalLength` / `ovalWidth`. If the cup doesn't seat fully, reduce `plugHeight`. If the cup still doesn't mate with the plate, change `rimWall` or `cupDepth`. The post top follows both automatically. If the threads bind, raise `clearance` to 0.3–0.35 mm.

## Source

- `source/MetodShortLeg.fs`: Onshape FeatureScript feature (the master model). Insert a "MetodShortLeg" feature in a Part Studio; it builds both parts, with the insert shown at the "Preview height".
- `source/metod_short_leg.py`: CadQuery port with the same parameters, used to export the STEP/STL/3MF in print orientation and to check there is no interference at min, mid and max height. Run `python3 source/metod_short_leg.py .` from this folder.

## Notes

- The threads are a new design and won't fit the original IKEA foot or insert. Print both parts.
- The top of the insert is an open oval cup with a thin rim, like the IKEA part, so it mates with the plate's socket. The threaded bore opens into the cup floor.
- Photos of the original part are in `images/`.
