# C02 — Editable Combat Room Prefab and randomized larger racks

## Main changes
- C01 now produces **6 large server racks** in ordinary rooms and
  **7 large racks** in Boss rooms; positions/rotations/scales vary each
  runtime build. Racks are 35–80% wider, 16–41% taller and 18–55% deeper.
- They remain decorative (no colliders) due to current direct-chase AI.
- A new Unity Editor tool generates a **real editable .prefab** using
  a stable design seed, together with saved URP Material assets.
- New menu: `Tools > Civilization Exchange > C02 >
  Generate Editable Combat Room Prefab`.
- Creates `Assets/Resources/C02Rooms/CombatRoom.prefab` the first time,
  plus matching material assets under `Assets/Art/C02Materials/`.
- C02 automatic loading is enabled by default in `T08RandomRoomMap`
  if `combatRoomPrefab` is empty and generated `CombatRoom.prefab`
  exists. A manually assigned combatRoomPrefab always takes precedence.
- If the asset is missing, the C01 random runtime generator takes over.
- The tool does not touch `Battle_T03.unity`, nor any existing prefab.
  Re-running it creates `CombatRoom 1.prefab` etc., which must be manually
  selected if you want to use a revision.

## How to use
1. Update the `feature/programming` branch and open Unity 6 project.
2. After compilation finishes, use the C02 menu item once **outside Play**.
3. Select the generated CombatRoom.prefab in Project and double-click
   to enter Prefab Mode.
4. Edit/move/rotate `Large Rack 1` through `Large Rack 6` (child
   GameObjects), walls, lights and materials as desired. Keep root scale 1.
5. Keep direct-child sockets named `Entrance`, `ExitLeft`,
   `ExitRight`, `PlayerSpawn`, `EnemySpawnA`, `EnemySpawnB`,
   `BossSpawn`, `DoorBlockLeft`, `DoorBlockRight`.
6. Open Battle_T03 and Play. The Combat room uses the saved prefab
   automatically; Tech/Event/Boss still use randomized C01 runtime rooms.
7. Complete a four-room run and verify physical doors and Boss.

## Important limitations
- The serialized C02 CombatRoom uses one editable fixed rack layout.
  In C01 fallback (Tech/Event/Boss) racks remain randomized on each build.
  More Combat prefab variants can be made manually later and used via
  room type / variant selection (not implemented in C02).
- No new E-key terminal interaction yet (C03).
- Collisions on large racks are intentionally disabled; enabling them
  without navigation support might strand simple chasing enemies.
- Prefab material files use a copied set per generated revision to avoid
  accidentally modifying other variants.
- Unity compile and Play tests still require validation locally.
