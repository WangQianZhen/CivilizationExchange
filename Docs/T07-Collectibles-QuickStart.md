# T07 — Technology collectible choice (3 options)

This update integrates with the existing proven T06 gameplay loop inside
`Battle_T03`. No new scene or editor-menu tool required.

## Gameplay
1. Press Play -> OFFICE.
2. Click START MISSION -> **T07 choice** before enemies start moving.
3. Pick one:
   - Enhanced Chip: attack damage **+20%** (10 -> 12 at default).
   - Overclock Module: attack cooldown **-20%** (0.28 -> 0.224 s).
   - Motion Chip: movement speed **+20%** (5.5 -> 6.6 at default).
4. Battle resumes; Player can attack normal enemy and Boss.
5. On mission success, selected item is added to the OFFICE collection.
   On failure, selected item is lost.
6. Return to Office: chosen combat buff clears. Start another mission,
   choose a different item and verify stats do not accumulate.
7. Collection is only persisted **during this Play session**. T12 will add saving.

## Implementation
- `Assets/Scripts/T07CollectibleManager.cs`: temporary stat modifier and
  in-session unique collection ledger.
- `Assets/Scripts/T06GameFlow.cs`: Reward UI and state, collection summary,
  success/failure handling and stat reset.

## Verification / caveats
- Unity editor runtime has not been tested from this GitHub connection.
- Ensure `Battle_T03` is opened and no local T06 edits were left uncommitted
  before Update Project; merge conflicts should be resolved rather than reset.
- T07 uses OnGUI placeholders to match existing T06 prototype.
- No item chaining, randomization, rarity, favor points or visual icons yet.
- Damage/current cooldown/speed are adjustable through the inspector before play.
- Successful collectibles do not grant buffs in later runs; the record remains.
