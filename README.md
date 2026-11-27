# 3D Printing

A collection of 3D-generated prints by Piers.

Every creation is stored in two places: in this repo, and in Onshape.
Designs target a **Bambu Lab A1** printer (build volume 256 × 256 × 256 mm).

## Layout

Each creation lives in its own folder under `models/`:

```
models/
  <creation-name>/
    README.md      # what it is, Onshape link, print settings, notes
    *.stl / *.3mf  # printable files
    source/        # CAD or generator source (STEP, FeatureScript, OpenSCAD...)
    images/        # photos and renders
```

Start a new creation by copying `models/_template/`.

Large binary files (STL, 3MF, STEP, images) are stored with Git LFS.
Run `git lfs install` once before cloning or committing.
