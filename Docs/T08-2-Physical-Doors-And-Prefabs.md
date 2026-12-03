# T08.2 — physical doors, branching room selection, prefab socket stitching

## Current game flow
- Office -> START MISSION -> T07 technology choice.
- Three unique ordinary rooms: Combat, Tech, Event, **one of each**, with randomized first room.
- When a room is completed, the north-side doors unlock; **WASD walk to a door**.
- LEFT (green) leads to the first remaining room type; RIGHT (blue) leads to
  the second remaining room type, if one exists. The unused type is scheduled
  later in the same run.
- After all 3 normal rooms, LEFT leads to the final Boss room.
- Boss defeat -> SUCCESS; player HP zero -> FAILED.
- T07 item remains active through all 4 rooms and clears on Office return.

## Room prefabs and stitching
A scene-authored GameObject containing **T08RandomRoomMap** (only one in the
scene) may have these optional prefab references:
combatRoomPrefab, techRoomPrefab, eventRoomPrefab, bossRoomPrefab.

Each room prefab should have root scale (1,1,1), identity rotation, local
forward +Z, with these empty child marker transforms:

- `Entrance`: center of the south (-Z) doorway
- `ExitLeft`: north (+Z) doorway, toward -X
- `ExitRight`: north (+Z) doorway, toward +X
- `PlayerSpawn`: just inside the south entrance (Y at player height)
- `EnemySpawnA` and `EnemySpawnB`: ordinary enemy positions
- `BossSpawn`: boss position

**All sockets must be DIRECT CHILDREN of the prefab root** when possible,
and are resolved recursively by name if nested. For prefab alignment, the
runtime instantiates the next room and moves it so its `Entrance` socket
coincides with the selected exit socket of the previous room. Author both
door frames at matching widths and keep both rooms aligned along +Z.
The corridor/doorway gap is authored inside the room prefab.

Optional children named `DoorBlockLeft` and `DoorBlockRight` can block exits
until the room is cleared. The game activates/deactivates those GameObjects.
Prefab author should ensure the children contain Colliders and fit doorway holes.

If any of these prefabs or socket markers are missing, a fallback geometry
module or fallback socket position is used. With default fallback modules,
the floor and walls are generated from Unity cubes, with north-side left and
right doors, a center south entrance, and physical collider door blocks.
No new Unity scene or custom Editor menu is required.

## Test
1. Commit local changes, pull feature/programming, open Battle_T03.
2. Press Play -> Office -> START MISSION -> T07 choice.
3. Combat: kill both enemies; Tech/Event: choose an option.
4. Verify the ROOM COMPLETE banner appears and two physical doors unlock
   when two normal rooms remain. Move with WASD to the **north wall**,
   through green LEFT or blue RIGHT opening.
5. Confirm stepping through the selected door changes room type.
6. Complete 3 normal rooms; one door leads to Boss.
7. Boss defeat -> SUCCESS; failed encounter -> FAILED.
8. RETURN TO OFFICE -> next run has a new random first room.
9. Check no red Console errors.

## Known limitations
- The next module is spawned only when the player crosses an unlocked door,
  and player placement snaps just inside the new room to avoid wall collision.
  Geometry stays linked along the travel route; there is no preloaded visible
  entire branching dungeon.
- Only one route fork is meaningful in the 3-unique-room specification; later
  doors point to the remaining room or Boss.
- Art prefabs are not supplied with this commit. The art team should author
  reusable prefabs using the sockets above. Fallback modules provide a runnable
  substitute.
- No NavMesh, minimap, enemy pathfinding between rooms, or disk save yet.
- Actual Unity Editor compilation and play mode are not verified by GitHub push.
