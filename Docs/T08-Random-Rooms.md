# T08 — Randomly sequenced prefab rooms (three normal + one boss)

## Room flow
- Office -> Start Mission -> T07 technology choice -> 4-room run.
- Exactly three normal rooms: **Combat**, **Tech**, **Event**, shuffled each run.
- Room four is always **Boss**.
- **Combat**: 2 enemies with chase/damage logic. Kill both to see NEXT ROOM.
- **Tech**: choose between two HP recovery amounts; then NEXT ROOM.
- **Event**: randomly generated two-option scenario; after picking NEXT ROOM.
- **Boss**: kill boss (120 HP) to see SUCCESS; only boss completion wins.
- Player HP dropping to zero at any room gives FAILED.
- T07 equipped item remains active through all rooms, clears on Office return.
- Returning to Office starts a new run with freshly randomized room order.

## Modular prefab support
T08RandomRoomMap.cs has optional public prefab slots for each room type:
combatRoomPrefab, techRoomPrefab, eventRoomPrefab, bossRoomPrefab.
Without assigning prefabs, it generates colored floor/wall modules from
Unity cubes and capsules at runtime. For real art later, attach this
component to a GameObject in Battle_T03, assign the 4 prefabs, and modify
T06GameFlow.Initialize to use that component if needed (T06 currently
reads the component on its runtime bootstrap GameObject).

**Current release uses generated placeholder room modules by default.**
This satisfies geometry modularity and shuffled room sequence but is not
a branching graph, door trigger-based traversal, authored room layouts,
or persistent prefabs saved under Assets/Prefabs. The NEXT ROOM GUI button
currently drives progression and teleports player to the next module.

## Test
1. Save/commit local edits. Rider feature/programming -> Git Update Project.
2. Unity open Battle_T03, verify 0 red Console errors.
3. Play, start mission, pick T07 chip.
4. Check Room 1/4; rooms differ across runs, and fourth is always Boss.
5. Combat room kill enemies; Tech/Event room choose action; NEXT ROOM.
6. Defeat final Boss -> SUCCESS; return Office; start another mission.
7. Verify the T07 chip remains equipped throughout a run; next run resets it.
8. Check failure (player HP 0 in a combat room) -> FAILED.

Unverified in the user's Unity Editor; needs actual Play mode validation.
