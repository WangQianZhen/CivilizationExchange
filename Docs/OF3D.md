# OF3D Presidential Office
- Sync feature/programming, exit Play, then Tools > Civilization Exchange > Office > Generate Editable 3D Office.
- The first Resources/OF3D/Office.prefab is the runtime entry; a later generation creates a unique numbered copy, never overwrites. Edit the first prefab or deliberately replace it yourself after backing up.
- Missing prefab or missing required anchor names falls back to procedural layout. Preserve Spawn, PresidentAnchor, Station0..4 and Display0..5 as direct children.
- Player uses existing WASD and camera, E within 2.6 units, Escape closes the full-screen office panel. The original UI navigation remains available once a panel is open. Office is offset from the battle map, not a new scene.
- Prepare R03 pawn build assets for actual PresidentPawn in standalone build. Missing art shows a capsule. Archive uses existing hardware pickup geometry without the pickup ring.
- Flags are fictional geometric banners, not finished textured art. Low side walls preserve camera readability. Existing Office BGM is reused.
- Test compiler, five stations, player collision, no shooting in office, collection update, mission launch/return, save reload and build. No scene YAML or existing prefab was changed.
