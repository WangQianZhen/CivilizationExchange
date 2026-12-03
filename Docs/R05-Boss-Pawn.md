# R05 Boss pawn integration
Use existing R02 BossPawn prefab, automatically located in Editor. For builds rerun Tools > Civilization Exchange > R03 > Prepare Pawn Build Assets to add BossPawn without overwriting existing copies.
Existing 1.5x actor scale and collider retained. R02 inner 1.7x scale compensated once to reach approximately 1.7x normal visual height. Red ground ring, slower heavy sway, stronger attack tilt and hit wobble, visual drop and squash on entry, 1.15s paper defeat.
Existing gameplay stats, room progression and scene files unchanged. Visual drop does not delay AI activation; attack timing unchanged. Boss may visually extend beyond its collider. Test actual readability and hit alignment in Unity.
No camera shake or slash effects in this step. B01 handles additional enemy effects.
