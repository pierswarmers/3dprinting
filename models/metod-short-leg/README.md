# METOD short plinth leg

Replacement threaded parts for the IKEA METOD cabinet leg. They clip into the **existing IKEA mounting plate** and make the leg adjustable from **40 mm to 60 mm**, measured from the floor to the top of the insert's flange (the underside of the plate). The stock leg can't go below 70 mm.

- **Onshape:** [MetodShortLeg Part Studio](https://cad.onshape.com/documents/54f6ca03dc2d0d3bd4234634/w/c7f894f9a2400f7facf57ee1/e/cd96236ca71b6406c325344e) (custom FeatureScript feature `MetodShortLeg`, every dimension is a feature parameter)
- **Printer:** Bambu Lab A1 (max 256 × 256 × 256 mm)
- **Overall size:** foot Ø50 × 39 mm, insert 55 × 36 × 44.5 mm

![Section at 40 and 60 mm](images/section-40-60.png)

## Parts

| Part | Replaces | File |
|---|---|---|
| Foot | The round-based foot tube | `metod-short-leg-foot.stl` / `.step` |
| Insert | The oval-topped threaded insert that clips into the plate | `metod-short-leg-insert.stl` / `.step` |
| Both, laid out on one plate | | `metod-short-leg-plate.3mf` |

The STL/3MF files are already in print orientation.

## How it gets shorter

The original has an externally threaded insert screwing *down into* a foot tube, so the tube can never be shorter than the thread.

This version flips that around. The foot is a Ø26 mm threaded **post** with a Ø12 mm bore down its centre, stopping at the top of the base so the footing stays solid and the insert has the **internal** thread, running all the way up to the floor of the oval cup, which sits level with the flange top. At 40 mm the post comes up to just under the cup floor, leaving the cup itself empty, and the insert's sleeve drops into a groove in the foot's base:

| Height (floor to flange top) | Thread engagement |
|---|---|
| 40 mm (min, insert bottoms out in the groove) | 36.5 mm |
| 50 mm | 26.5 mm |
| 60 mm (max) | 16.5 mm (5.5 turns) |

One full turn of the foot = 3 mm of height. The feature warns if a parameter change drops engagement at max height under 2 turns.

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

Both parts print with the screw axis vertical, so the cabinet's weight squeezes the layers together and never pulls them apart. The 45° thread flanks print without supports. The flange is a 2.5 mm overhang ring, and the cup floor bridges about 28 mm across the inside of the rim. The A1 handles both without supports. If the bridge sags, enable supports for that part only.

Strength check (PETG, rough numbers): the post is a Ø23.8 mm core with a Ø12 mm bore (about 330 mm² of cross-section, 5.9 mm wall under the thread), and the thread shear area at 60 mm is roughly 600 mm². Either one holds several kN, against a typical loaded base cabinet at well under 1 kN per leg.

## Assembly

1. Push the insert's oval cup up into the plate's oval socket, the same way the original insert sits. The bore is off-centre in the oval, same as the original, so the leg ends up in the stock position.
2. Screw the foot up into the insert until it bottoms out (40 mm), then unscrew to level the cabinet.

## Assumptions to check before printing a full set

Measured from photos with a tape measure, so treat these as best estimates. They are all parameters in the Onshape feature and in `source/metod_short_leg.py`:

| Parameter | Value | How it was set |
|---|---|---|
| Oval cup length × width | 50 × 31 mm | Photo with the original insert next to the 31 mm foot tube |
| Flange lip / thickness | 2.5 / 3 mm | Side photo: thin strip under the plate |
| Bore offset from oval centre | 9.5 mm | Top view of the original insert |
| Cup rim height above flange | 7 mm | Visible height of the original's oval cup above its flange |
| Cup rim wall / cup depth | 1.6 mm / 7 mm | Thin rim; the inside is recessed down to the flange top, matching the original |
| Thread | 26 mm major, 3 mm pitch, 45° flanks, 0.25 mm radial clearance | New thread, not compatible with the IKEA parts |
| Insert sleeve outer diameter | 33 mm | Keeps a 3.25 mm wall around the 26 mm thread |

**Print the insert first** and test-fit it in the plate. If the oval is loose or tight, change `ovalLength` / `ovalWidth`. If the cup doesn't seat fully, reduce `plugHeight`. If the cup still doesn't mate with the plate, change `rimWall` or `cupDepth`. The post top follows them automatically. `postBore` sets the bore in the foot's post (0 makes the post solid). If the threads bind, raise `clearance` to 0.3–0.35 mm. `postRise` lets the post rise into the cup, if the plate leaves room above the bore and you ever need more range.

## Source

- `source/MetodShortLeg.fs`: Onshape FeatureScript feature (the master model). Insert a "MetodShortLeg" feature in a Part Studio; it builds both parts, with the insert shown at the "Preview height".
- `source/metod_short_leg.py`: CadQuery port with the same parameters, used to export the STEP/STL/3MF in print orientation and to check there is no interference at min, mid and max height. Run `python3 source/metod_short_leg.py .` from this folder.

## Notes

- The threads are a new design and won't fit the original IKEA foot or insert. Print both parts.
- The top of the insert is an open oval cup with a thin rim, like the IKEA part, so it mates with the plate's socket. The threaded bore opens into the cup floor.
- Photos of the original part are in `images/`.
