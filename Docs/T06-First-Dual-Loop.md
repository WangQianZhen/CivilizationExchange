# T06 — First playable dual-loop prototype

The T06 loop runs **inside Battle_T03** to avoid creating a separate
Office scene during the one-day workshop:

1. Press Play. Office screen appears (game is paused).
2. Click START MISSION to enter the T05 practice arena.
3. WASD moves; left-click/J shoots the normal enemy and the boss.
4. When all chase enemies are gone -> MISSION SUCCESS.
   If Player HP reaches 0 -> MISSION FAILED.
5. Click RETURN TO OFFICE, then START MISSION to play again.
6. The Office screen displays completed runs / wins / losses.

## Important limitations

- This is a **flow prototype** only. No actual stock prices, purchases,
  presidential favor, newspaper events or collectible selection yet.
- Office is a temporary OnGUI screen, not a Unity scene or artwork.
- T05BattleBootstrap builds/restores the training dummy and boss every run;
  everything resets in Play mode. This intentionally does not change
  Battle_T03.unity YAML.
- Player CombatHealth is now set to `destroyOnDeath=false` in T06,
  keeping the Player object available for the next run.
- The "Start Mission" button is in Game view, not Scene view.
- Unity Console and actual local Play-mode behavior have not been verified.
  Report any red errors and do not merge to develop before testing.
