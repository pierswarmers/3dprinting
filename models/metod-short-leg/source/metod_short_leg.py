"""CadQuery port of MetodShortLeg.fs, used to export STEP/STL/3MF in print orientation.

Same parameters and geometry as the Onshape FeatureScript feature. Edit PARAMS and run:
    python3 metod_short_leg.py [output_dir]
"""
import math
import sys
from pathlib import Path

import cadquery as cq

PARAMS = dict(
    minHeight=40.0, maxHeight=60.0,  # floor to top of flange (underside of the IKEA plate)
    flangeThickness=3.0, plugHeight=7.0,
    ovalLength=50.0, ovalWidth=31.0, rimWall=1.6, cupDepth=7.0, postRise=0.0, flangeLip=2.5, boreOffset=9.5, sleeveDiameter=33.0,
    pitch=3.0, threadMajor=26.0, threadDepth=1.1, crest=0.4, clearance=0.25,
    postBore=12.0, baseDiameter=50.0, baseThickness=8.0, grooveFloor=2.0, topGap=1.0,
)


def tooth_solid(rc, depth, crest, pitch, zs, turns):
    """Helical 45-degree trapezoid tooth built from ruled faces between four helices.

    (OCC sweeps along helices give unreliable booleans; ruled faces between helices of
    equal pitch and parametrisation are exact helicoids and boolean cleanly.)
    """
    hb = crest / 2 + depth + 0.1  # half width at base, 0.1 mm embedded in the core
    ht = crest / 2
    prof = [(rc - 0.1, -hb), (rc + depth, -ht), (rc + depth, ht), (rc - 0.1, hb)]
    edges = [cq.Wire.makeHelix(pitch, turns * pitch, r, center=cq.Vector(0, 0, zs + dz)).Edges()[0] for r, dz in prof]
    faces = [cq.Face.makeRuledSurface(edges[i], edges[(i + 1) % 4]) for i in range(4)]
    for end in ("startPoint", "endPoint"):
        faces.append(cq.Face.makeFromWires(cq.Wire.makePolygon([getattr(e, end)() for e in edges], close=True)))
    return cq.Solid.makeSolid(cq.Shell.makeShell(faces))


def thread_rod(r_core, depth, crest, pitch, z0, z1, off=0.0, top_chamfer=0.0):
    """Core cylinder plus a 45-degree trapezoid thread, trimmed to [z0, z1]."""
    rc = r_core + off
    r_tip = rc + depth
    zs = z0 - pitch
    turns = math.ceil((z1 - z0) / pitch) + 2
    tooth = tooth_solid(rc, depth, crest, pitch, zs, turns)
    core = cq.Solid.makeCylinder(rc, z1 - z0, cq.Vector(0, 0, z0))
    trim = cq.Workplane().add(cq.Solid.makeCylinder(r_tip + 1, z1 - z0 - top_chamfer, cq.Vector(0, 0, z0)))
    if top_chamfer > 0:
        cone = cq.Solid.makeCone(r_tip, r_tip - top_chamfer, top_chamfer, cq.Vector(0, 0, z1 - top_chamfer))
        trim = trim.union(cq.Workplane().add(cone))
    return cq.Workplane().add(tooth).intersect(trim).union(cq.Workplane().add(core))


def stadium(cx, L, W, z0, h):
    return cq.Workplane("XY").workplane(offset=z0).center(cx, 0).slot2D(L, W).extrude(h)


def build(p, preview_height=None):
    P = p["pitch"]
    r_core = p["threadMajor"] / 2 - p["threadDepth"]
    stack = p["flangeThickness"]
    sleeve_len = p["minHeight"] - stack - p["grooveFloor"] - 0.5
    post_top = p["minHeight"] + p["plugHeight"] - p["cupDepth"] + p["postRise"] - p["topGap"]
    engagement = post_top - (p["maxHeight"] - stack - sleeve_len)
    print(f"sleeve {sleeve_len:.2f} mm, post top {post_top:.2f} mm, engagement at max {engagement:.2f} mm")

    # Foot
    R, T = p["baseDiameter"] / 2, p["baseThickness"]
    base = (cq.Workplane().add(cq.Solid.makeCone(R - 0.6, R, 0.6))
            .union(cq.Workplane().add(cq.Solid.makeCylinder(R, T - 1.6, cq.Vector(0, 0, 0.6))))
            .union(cq.Workplane().add(cq.Solid.makeCone(R, R - 1, 1, cq.Vector(0, 0, T - 1)))))
    groove_r = p["sleeveDiameter"] / 2 + 0.75
    base = base.cut(cq.Workplane().add(cq.Solid.makeCylinder(groove_r, T, cq.Vector(0, 0, p["grooveFloor"]))))
    for i in range(30):
        a = 2 * math.pi * i / 30
        base = base.cut(cq.Workplane().add(cq.Solid.makeCylinder(
            1.4, T + 2, cq.Vector((R + 0.4) * math.cos(a), (R + 0.4) * math.sin(a), -1))))
    foot = base.union(thread_rod(r_core, p["threadDepth"], p["crest"], P, 0, post_top, 0, 1))
    if p["postBore"] > 0:  # bore down from the post top, stopping at the base top so the footing stays solid
        foot = foot.cut(cq.Workplane().add(cq.Solid.makeCylinder(p["postBore"] / 2, post_top + 1 - T, cq.Vector(0, 0, T))))

    # Insert, modelled at the given height (default: min height)
    H = preview_height if preview_height is not None else p["minHeight"]
    zf = H - stack
    zb = zf - sleeve_len
    z_top = H + p["plugHeight"]
    z_floor = z_top - p["cupDepth"]
    rs = p["sleeveDiameter"] / 2
    ins = (cq.Workplane().add(cq.Solid.makeCone(rs - 0.6, rs, 0.6, cq.Vector(0, 0, zb)))
           .union(cq.Workplane().add(cq.Solid.makeCylinder(rs, zf + 0.01 - zb - 0.6, cq.Vector(0, 0, zb + 0.6))))
           .union(stadium(p["boreOffset"], p["ovalLength"] + 2 * p["flangeLip"], p["ovalWidth"] + 2 * p["flangeLip"], zf, p["flangeThickness"]))
           .union(stadium(p["boreOffset"], p["ovalLength"], p["ovalWidth"], zf + p["flangeThickness"] - 0.01, p["plugHeight"] + 0.01)))
    # Open oval cup: thin rim wall around a recessed floor, as on the IKEA insert
    ins = ins.cut(stadium(p["boreOffset"], p["ovalLength"] - 2 * p["rimWall"], p["ovalWidth"] - 2 * p["rimWall"], z_floor, p["cupDepth"] + 1))
    z_tap = math.floor((zb - 2 * P) / P) * P
    tap = thread_rod(r_core, p["threadDepth"], p["crest"], P, z_tap, z_floor + 2 * P, p["clearance"], 0)
    r_maj_i = p["threadMajor"] / 2 + p["clearance"]
    tap = tap.union(cq.Workplane().add(cq.Solid.makeCone(r_maj_i + 1, r_maj_i - 0.01, 1.01, cq.Vector(0, 0, zb - 0.01))))
    tap = tap.union(cq.Workplane().add(cq.Solid.makeCone(r_maj_i - 0.01, r_maj_i + 1, 1.01, cq.Vector(0, 0, z_floor - 1))))
    ins = ins.cut(tap)
    return foot, ins, z_top


def mesh_volume(shape):
    """Volume from a fine tessellation (OCC's own volume is inaccurate on the helicoid faces)."""
    vs, tris = shape.tessellate(0.01, 0.1)
    v = 0.0
    for a, b, c in tris:
        A, B, C = vs[a], vs[b], vs[c]
        v += A.dot(B.cross(C))
    return v / 6


def write_3mf(path, named_shapes):
    """Minimal 3MF with one object per part (opens in Bambu Studio as separate objects)."""
    import zipfile
    objs, items = [], []
    for n, (name, shape, (px, py)) in enumerate(named_shapes, start=1):
        # Centre each mesh on its own origin and place it with the build transform,
        # so slicers keep the parts apart instead of re-centring them on top of each other.
        bb = shape.BoundingBox()
        shape = shape.translate(cq.Vector(-(bb.xmin + bb.xmax) / 2, -(bb.ymin + bb.ymax) / 2, -bb.zmin))
        vs, tris = shape.tessellate(0.01, 0.1)
        # Tessellation is per face, so shared edges get duplicate vertices: weld them,
        # otherwise slicers report every face edge as open.
        index, verts, remap = {}, [], []
        for p in vs:
            key = (round(p.x, 4), round(p.y, 4), round(p.z, 4))
            if key not in index:
                index[key] = len(verts)
                verts.append(key)
            remap.append(index[key])
        tris = [(remap[a], remap[b], remap[c]) for a, b, c in tris]
        tris = [t for t in tris if len(set(t)) == 3]
        v = "".join(f'<vertex x="{x:.4f}" y="{y:.4f}" z="{z:.4f}"/>' for x, y, z in verts)
        t = "".join(f'<triangle v1="{a}" v2="{b}" v3="{c}"/>' for a, b, c in tris)
        objs.append(f'<object id="{n}" name="{name}" type="model"><mesh><vertices>{v}</vertices>'
                    f'<triangles>{t}</triangles></mesh></object>')
        items.append(f'<item objectid="{n}" transform="1 0 0 0 1 0 0 0 1 {px} {py} 0"/>')
    model = ('<?xml version="1.0" encoding="UTF-8"?><model unit="millimeter" xml:lang="en-US" '
             'xmlns="http://schemas.microsoft.com/3dmanufacturing/core/2015/02">'
             f'<resources>{"".join(objs)}</resources><build>{"".join(items)}</build></model>')
    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED) as z:
        z.writestr("[Content_Types].xml", '<?xml version="1.0" encoding="UTF-8"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
                   '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
                   '<Default Extension="model" ContentType="application/vnd.ms-package.3dmanufacturing-3dmodel+xml"/></Types>')
        z.writestr("_rels/.rels", '<?xml version="1.0" encoding="UTF-8"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">'
                   '<Relationship Target="/3D/3dmodel.model" Id="rel0" Type="http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel"/></Relationships>')
        z.writestr("3D/3dmodel.model", model)


def main(out_dir):
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    foot, ins, z_top = build(PARAMS)
    # Print orientation: foot base-down as modelled; insert flipped so the flat plug top is on the bed
    ins_print = ins.rotate((0, 0, 0), (1, 0, 0), 180).translate((0, 0, z_top))
    for name, shape in (("foot", foot), ("insert", ins_print)):
        bb = shape.val().BoundingBox()
        print(name, "volume %.0f mm3" % mesh_volume(shape.val()), "bbox z %.2f..%.2f" % (bb.zmin, bb.zmax),
              "valid", shape.val().isValid())
        cq.exporters.export(shape, str(out / f"metod-short-leg-{name}.step"))
        cq.exporters.export(shape, str(out / f"metod-short-leg-{name}.stl"), tolerance=0.01, angularTolerance=0.1)
    # One 3MF plate with both parts side by side
    write_3mf(out / "metod-short-leg-plate.3mf",
              [("Foot", foot.val(), (88, 128)), ("Insert", ins_print.val(), (168, 128))])  # 80 mm apart on the A1 plate
    # Assembled check at min, mid and max height
    for h in (PARAMS["minHeight"], (PARAMS["minHeight"] + PARAMS["maxHeight"]) / 2, PARAMS["maxHeight"]):
        f, i, _ = build(PARAMS, h)
        x = f.intersect(i)
        clash = sum(mesh_volume(v) for v in x.vals())
        print(f"height {h:.0f} mm: interference volume {clash:.4f} mm3")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).resolve().parent.parent)
