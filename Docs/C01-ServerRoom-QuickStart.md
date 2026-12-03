# C01 — Runtime server-room prototype (Unity 6 URP)

## What this update does
- New `C01ServerRoomBuilder.cs` produces a runtime room model from Unity Cube
  primitives and URP/Lit materials. This is **not yet a saved prefab asset**.
- T08RandomRoomMap can create the C01 prototype whenever an optional art-room
  prefab slot is empty. The public `useC01Prototype` checkbox defaults to true.
- `useC01Prototype = false` restores the exact previous gray fallback rooms.
- Existing authored prefabs take priority over the prototype.
- No changes to Battle_T03.unity or the player's scene.
- The prototype covers all room kinds, with three 22x22 normal rooms and
  a 30x30 Boss room, while retaining T08.2 entrance / exit socket semantics.
- C01 does not add E-key interaction. That remains C03; Tech/Event still
  use their existing immediate choice UI until then.

## Common visual rules
- Dark blue-gray metal floor and walls, steel trim, cyan-lit machine racks.
- Minimal lighting: cyan entry/room practical lights, amber event room,
  violet Boss computational core.
- Machine racks and central terminal are intentionally non-colliding for
  this first visual pass: the current chasing enemies do not have obstacle
  pathfinding. The floor, walls and locked doors retain colliders.
- One set of URP materials reused across rooms in memory.

## C01 Unity acceptance
1. Commit local work, pull feature/programming via Rider.
2. Open Battle_T03 in Unity 6000.3.17f1 and enter Play.
3. OFFICE → MISSIONS → START MISSION → choose collectible.
4. Verify the first room now uses a dark machine-room floor and metal
   walls, with visible server cabinets and cyan accents.
5. Walk through the exits to Tech / Event and then Boss; inspect their
   room styles and confirm the Boss room is visibly larger.
6. Make sure all three normal rooms, doors, Boss, room choices,
   news/stock/favor/collection and return to OFFICE still function.
7. No red Console errors or pink materials.
8. Test collider behavior: walls and locked doors stop the player.
   Racks are VISUAL ONLY by design; they do not block player/enemies.
9. If the optional map component is visible in the scene Inspector,
   turn OFF useC01Prototype and verify previous gray fallback returns.

## Future
- C02: turn the prototype combat layout into a proper reusable art Prefab.
- C03: Tech/Event terminal proximity and E-key interaction.
- C04: final Boss room art and camera/visibility test.
- C05: socket alignment validation for authored Prefabs.
- C06: navigation, collision, end-to-end acceptance and polish.

## Important
Prefab reference fields (`combatRoomPrefab` etc.) still override C01.
C01 does not create committed .prefab assets; the geometry is instantiated
when Play starts. This safeguards the existing tested scene.
