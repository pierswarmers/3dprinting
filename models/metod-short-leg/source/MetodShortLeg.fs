FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// METOD short plinth leg: replacement threaded insert + foot for the IKEA METOD
// cabinet leg mounting plate. The foot carries an external-threaded post that screws
// up into the insert, so the post can rise into the insert's oval plug inside the
// plate. That is what lets the leg go down to ~40 mm while keeping thread engagement.
// z = 0 is the floor. Heights are measured from the floor to the TOP OF THE FLANGE
// (the underside of the IKEA plate), so the cabinet sits one plate thickness higher.

const LEN = { (millimeter) : [0.1, 10, 500] } as LengthBoundSpec;

annotation { "Feature Type Name" : "MetodShortLeg" }
export const metodShortLeg = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Min height (floor to flange top)" }
        isLength(definition.minHeight, LEN);
        annotation { "Name" : "Max height (floor to flange top)" }
        isLength(definition.maxHeight, LEN);
        annotation { "Name" : "Preview height" }
        isLength(definition.previewHeight, LEN);

        annotation { "Name" : "Flange thickness" }
        isLength(definition.flangeThickness, LEN);
        annotation { "Name" : "Oval plug height (into plate)" }
        isLength(definition.plugHeight, LEN);
        annotation { "Name" : "Oval plug length" }
        isLength(definition.ovalLength, LEN);
        annotation { "Name" : "Oval plug width" }
        isLength(definition.ovalWidth, LEN);
        annotation { "Name" : "Cup rim wall thickness" }
        isLength(definition.rimWall, LEN);
        annotation { "Name" : "Cup depth (rim top to floor)" }
        isLength(definition.cupDepth, LEN);
        annotation { "Name" : "Post rise into cup at min height" }
        isLength(definition.postRise, { (millimeter) : [0, 0, 500] } as LengthBoundSpec);
        annotation { "Name" : "Flange lip width" }
        isLength(definition.flangeLip, LEN);
        annotation { "Name" : "Bore offset from oval centre" }
        isLength(definition.boreOffset, LEN);
        annotation { "Name" : "Sleeve outer diameter" }
        isLength(definition.sleeveDiameter, LEN);

        annotation { "Name" : "Thread pitch" }
        isLength(definition.pitch, LEN);
        annotation { "Name" : "Thread major diameter (post)" }
        isLength(definition.threadMajor, LEN);
        annotation { "Name" : "Thread depth" }
        isLength(definition.threadDepth, LEN);
        annotation { "Name" : "Thread crest flat" }
        isLength(definition.crest, LEN);
        annotation { "Name" : "Radial clearance" }
        isLength(definition.clearance, LEN);

        annotation { "Name" : "Bore diameter in post above the base (0 = solid)" }
        isLength(definition.postBore, { (millimeter) : [0, 12, 500] } as LengthBoundSpec);
        annotation { "Name" : "Base diameter" }
        isLength(definition.baseDiameter, LEN);
        annotation { "Name" : "Base thickness" }
        isLength(definition.baseThickness, LEN);
        annotation { "Name" : "Groove floor thickness" }
        isLength(definition.grooveFloor, LEN);
        annotation { "Name" : "Gap above post top" }
        isLength(definition.topGap, LEN);
    }
    {
        buildLeg(context, id, definition);
    }, {
            minHeight : 40 * millimeter, maxHeight : 60 * millimeter, previewHeight : 50 * millimeter,
            flangeThickness : 3 * millimeter, plugHeight : 7 * millimeter,
            ovalLength : 50 * millimeter, ovalWidth : 31 * millimeter, rimWall : 1.6 * millimeter, cupDepth : 7 * millimeter, postRise : 0 * millimeter, flangeLip : 2.5 * millimeter,
            boreOffset : 9.5 * millimeter, sleeveDiameter : 33 * millimeter,
            pitch : 3 * millimeter, threadMajor : 26 * millimeter, threadDepth : 1.1 * millimeter,
            crest : 0.4 * millimeter, clearance : 0.25 * millimeter,
            postBore : 12 * millimeter, baseDiameter : 50 * millimeter, baseThickness : 8 * millimeter, grooveFloor : 2 * millimeter, topGap : 1 * millimeter
        });

// Builds both parts. d holds the parameters listed in the feature above.
export function buildLeg(context is Context, id is Id, d is map)
{
    const mm = millimeter;
    const P = d.pitch;
    const rCore = d.threadMajor / 2 - d.threadDepth;

    // Derived heights (z = 0 is the floor)
    const stack = d.flangeThickness;                                          // flange top to flange underside
    const sleeveLen = d.minHeight - stack - d.grooveFloor - 0.5 * mm;          // insert bottoms out in the groove at min height
    const postTop = d.minHeight + d.plugHeight - d.cupDepth + d.postRise - d.topGap; // post top at min height (below the cup floor unless postRise > 0)
    const engagementAtMax = postTop - (d.maxHeight - stack - sleeveLen);
    reportFeatureInfo(context, id, "Sleeve " ~ roundToPrecision(sleeveLen / mm, 2) ~ " mm, post top " ~
        roundToPrecision(postTop / mm, 2) ~ " mm, thread engagement at max height " ~
        roundToPrecision(engagementAtMax / mm, 2) ~ " mm");
    if (sleeveLen < 5 * mm)
        throw regenError("Min height too small for this plate stack");
    if (engagementAtMax < 2 * P)
        reportFeatureWarning(context, id, "Less than 2 thread turns engaged at max height");

    // ---------------- FOOT ----------------
    const fid = id + "base";
    const R = d.baseDiameter / 2;
    const T = d.baseThickness;
    fCone(context, fid + "b1", { "bottomCenter" : vector(0, 0, 0) * mm, "topCenter" : vector(0, 0, 0.6) * mm, "bottomRadius" : R - 0.6 * mm, "topRadius" : R });
    fCylinder(context, fid + "b2", { "bottomCenter" : vector(0, 0, 0.6) * mm, "topCenter" : vector(0, 0, 1) * (T - 1 * mm), "radius" : R });
    fCone(context, fid + "b3", { "bottomCenter" : vector(0, 0, 1) * (T - 1 * mm), "topCenter" : vector(0, 0, 1) * T, "bottomRadius" : R, "topRadius" : R - 1 * mm });
    opBoolean(context, id + "baseUnion", { "tools" : qCreatedBy(fid, EntityType.BODY), "operationType" : BooleanOperationType.UNION });

    // Groove that lets the insert sleeve drop below the base top, plus grip notches round the rim
    const cid = id + "footCut";
    const grooveR = d.sleeveDiameter / 2 + 0.75 * mm;
    fCylinder(context, cid + "groove", { "bottomCenter" : vector(0, 0, 1) * d.grooveFloor, "topCenter" : vector(0, 0, 1) * (T + 1 * mm), "radius" : grooveR });
    const nNotch = 30;
    for (var i = 0; i < nNotch; i += 1)
    {
        const a = i * 360 * degree / nNotch;
        fCylinder(context, cid + ("notch" ~ i), { "bottomCenter" : vector((R + 0.4 * mm) * cos(a), (R + 0.4 * mm) * sin(a), -1 * mm),
                    "topCenter" : vector((R + 0.4 * mm) * cos(a), (R + 0.4 * mm) * sin(a), T + 1 * mm), "radius" : 1.4 * mm });
    }
    opBoolean(context, id + "footCutOp", { "tools" : qCreatedBy(cid, EntityType.BODY), "targets" : qCreatedBy(fid, EntityType.BODY),
                "operationType" : BooleanOperationType.SUBTRACTION });
    // Threaded post rises from the floor through the groove
    threadRod(context, id + "post", rCore, d.threadDepth, d.crest, P, 0 * mm, postTop, 0 * mm, 1 * mm);
    const foot = qUnion([qCreatedBy(fid, EntityType.BODY), qCreatedBy(id + "post", EntityType.BODY)]);
    opBoolean(context, id + "footUnion", { "tools" : foot, "operationType" : BooleanOperationType.UNION });
    // Bore down the post from its top, stopping at the top of the base so the footing stays solid
    if (d.postBore > 0 * mm)
    {
        if (d.postBore > 2 * rCore - 6 * mm)
            throw regenError("Post bore leaves less than 3 mm of wall");
        fCylinder(context, id + "bore", { "bottomCenter" : vector(0, 0, 1) * T, "topCenter" : vector(0, 0, 1) * (postTop + 1 * mm), "radius" : d.postBore / 2 });
        opBoolean(context, id + "boreCut", { "tools" : qCreatedBy(id + "bore", EntityType.BODY), "targets" : foot, "operationType" : BooleanOperationType.SUBTRACTION });
    }
    setProperty(context, { "entities" : foot, "propertyType" : PropertyType.NAME, "value" : "Foot" });

    // ---------------- INSERT ----------------
    const iid = id + "insert";
    const H = d.previewHeight;
    const zf = H - stack;                        // flange underside
    const zb = zf - sleeveLen;                   // sleeve bottom
    const zTop = H + d.plugHeight;               // cup rim top
    const zFloor = zTop - d.cupDepth;                 // cup floor
    const rs = d.sleeveDiameter / 2;
    fCone(context, iid + "s1", { "bottomCenter" : vector(0, 0, 1) * zb, "topCenter" : vector(0, 0, 1) * (zb + 0.6 * mm), "bottomRadius" : rs - 0.6 * mm, "topRadius" : rs });
    fCylinder(context, iid + "s2", { "bottomCenter" : vector(0, 0, 1) * (zb + 0.6 * mm), "topCenter" : vector(0, 0, 1) * (zf + 0.01 * mm), "radius" : rs });
    stadium(context, iid + "flange", d.boreOffset, d.ovalLength + 2 * d.flangeLip, d.ovalWidth + 2 * d.flangeLip, zf, d.flangeThickness);
    stadium(context, iid + "plug", d.boreOffset, d.ovalLength, d.ovalWidth, zf + d.flangeThickness - 0.01 * mm, d.plugHeight + 0.01 * mm);
    opBoolean(context, id + "insertUnion", { "tools" : qCreatedBy(iid, EntityType.BODY), "operationType" : BooleanOperationType.UNION });

    // Open oval cup: thin rim wall around a recessed floor, as on the IKEA insert
    stadium(context, id + "cup", d.boreOffset, d.ovalLength - 2 * d.rimWall, d.ovalWidth - 2 * d.rimWall, zFloor, d.cupDepth + 1 * mm);
    opBoolean(context, id + "cupCut", { "tools" : qCreatedBy(id + "cup", EntityType.BODY), "targets" : qCreatedBy(iid, EntityType.BODY),
                "operationType" : BooleanOperationType.SUBTRACTION });

    // Internal thread: subtract a clearance-offset copy of the post thread, plus entry countersinks
    const tid = id + "tap";
    // Start the tap on a whole pitch so the preview shows the threads meshed at any height
    const zTap = floor((zb - 2 * P) / P) * P;
    threadRod(context, tid + "rod", rCore, d.threadDepth, d.crest, P, zTap, zFloor + 2 * P, d.clearance, 0 * mm);
    const rMajI = d.threadMajor / 2 + d.clearance;
    fCone(context, tid + "csBot", { "bottomCenter" : vector(0, 0, 1) * (zb - 0.01 * mm), "topCenter" : vector(0, 0, 1) * (zb + 1 * mm), "bottomRadius" : rMajI + 1 * mm, "topRadius" : rMajI - 0.01 * mm });
    fCone(context, tid + "csTop", { "bottomCenter" : vector(0, 0, 1) * (zFloor - 1 * mm), "topCenter" : vector(0, 0, 1) * (zFloor + 0.01 * mm), "bottomRadius" : rMajI - 0.01 * mm, "topRadius" : rMajI + 1 * mm });
    opBoolean(context, id + "insertCut", { "tools" : qCreatedBy(tid, EntityType.BODY), "targets" : qCreatedBy(iid, EntityType.BODY),
                "operationType" : BooleanOperationType.SUBTRACTION });
    setProperty(context, { "entities" : qCreatedBy(iid, EntityType.BODY), "propertyType" : PropertyType.NAME, "value" : "Insert" });
}

// Extruded stadium (slot) centred at (cx, 0), length L along X, width W, from z0 up by h
function stadium(context is Context, id is Id, cx is ValueWithUnits, L is ValueWithUnits, W is ValueWithUnits, z0 is ValueWithUnits, h is ValueWithUnits)
{
    const r = W / 2;
    const a = L / 2 - r;
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(0 * millimeter, 0 * millimeter, z0), vector(0, 0, 1), vector(1, 0, 0)) });
    skLineSegment(sk, "l1", { "start" : vector(cx - a, -r), "end" : vector(cx + a, -r) });
    skArc(sk, "a1", { "start" : vector(cx + a, -r), "mid" : vector(cx + a + r, 0 * millimeter), "end" : vector(cx + a, r) });
    skLineSegment(sk, "l2", { "start" : vector(cx + a, r), "end" : vector(cx - a, r) });
    skArc(sk, "a2", { "start" : vector(cx - a, r), "mid" : vector(cx - a - r, 0 * millimeter), "end" : vector(cx - a, -r) });
    skSolve(sk);
    opExtrude(context, id + "ext", { "entities" : qSketchRegion(id + "sk"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : h });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk") });
}

// Threaded rod along Z from z0 to z1 with a 45-degree trapezoid thread.
// off = radial offset applied to the whole profile (clearance for a tap tool).
// topChamfer = 45-degree chamfer at the top end of the crest.
function threadRod(context is Context, id is Id, rCore is ValueWithUnits, depth is ValueWithUnits, crest is ValueWithUnits,
    pitch is ValueWithUnits, z0 is ValueWithUnits, z1 is ValueWithUnits, off is ValueWithUnits, topChamfer is ValueWithUnits)
{
    const mm = millimeter;
    const rc = rCore + off;
    const rTip = rc + depth;
    const zs = z0 - pitch;
    const turns = ceil((z1 - z0) / pitch) + 2;

    opHelix(context, id + "helix", { "direction" : vector(0, 0, 1), "axisStart" : vector(0 * mm, 0 * mm, zs),
                "startPoint" : vector(rc, 0 * mm, zs), "interval" : [0, turns], "clockwise" : true,
                "helicalPitch" : pitch, "spiralPitch" : 0 * mm });

    // Profile in the XZ plane (sketch x = world X, sketch y = world Z)
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(0, 0, 0) * mm, vector(0, -1, 0), vector(1, 0, 0)) });
    const hb = crest / 2 + depth + 0.1 * mm; // half width at base (45 deg flanks, 0.1 mm embedded)
    const ht = crest / 2;
    skPolyline(sk, "tooth", { "points" : [vector(rc - 0.1 * mm, zs - hb), vector(rTip, zs - ht), vector(rTip, zs + ht), vector(rc - 0.1 * mm, zs + hb), vector(rc - 0.1 * mm, zs - hb)] });
    skSolve(sk);
    opSweep(context, id + "sweep", { "profiles" : qSketchRegion(id + "sk"), "path" : qCreatedBy(id + "helix", EntityType.EDGE) });
    opDeleteBodies(context, id + "delAux", { "entities" : qUnion([qCreatedBy(id + "sk"), qCreatedBy(id + "helix")]) });

    fCylinder(context, id + "core", { "bottomCenter" : vector(0 * mm, 0 * mm, z0), "topCenter" : vector(0 * mm, 0 * mm, z1), "radius" : rc });
    opBoolean(context, id + "join", { "tools" : qUnion([qCreatedBy(id + "sweep", EntityType.BODY), qCreatedBy(id + "core", EntityType.BODY)]),
                "operationType" : BooleanOperationType.UNION });

    // Trim to [z0, z1] with an optional 45-degree chamfer at the top
    const zc = z1 - topChamfer;
    const tr = id + "trim";
    fCylinder(context, tr + "cyl", { "bottomCenter" : vector(0 * mm, 0 * mm, z0), "topCenter" : vector(0 * mm, 0 * mm, zc), "radius" : rTip + 1 * mm });
    if (topChamfer > 0 * mm)
    {
        fCone(context, tr + "cone", { "bottomCenter" : vector(0 * mm, 0 * mm, zc), "topCenter" : vector(0 * mm, 0 * mm, z1), "bottomRadius" : rTip, "topRadius" : rTip - topChamfer });
        opBoolean(context, id + "trimJoin", { "tools" : qCreatedBy(tr, EntityType.BODY), "operationType" : BooleanOperationType.UNION });
    }
    opBoolean(context, id + "clip", { "tools" : qUnion([qCreatedBy(tr, EntityType.BODY), qCreatedBy(id + "sweep", EntityType.BODY), qCreatedBy(id + "core", EntityType.BODY)]),
                "operationType" : BooleanOperationType.INTERSECTION });
}
