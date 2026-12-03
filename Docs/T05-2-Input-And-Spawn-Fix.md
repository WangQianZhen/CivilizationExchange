# T05.2 — Shooting input + missing enemy fix

This version targets two observed symptoms: the Unity Console logged
`[T05] T04 Training Dummy is missing`, and mouse-left could not shoot.

## Behavior
- On entering `Battle_T03` in Play mode, T05BattleBootstrap verifies Player's
  PlayerShooter exists and is enabled, attaches if needed.
- If `T04 Training Dummy` is absent it recreates a Capsule with 30 HP + EnemyChaseAI.
- Boss with 120 HP is created if absent.
- Left click **or J** fires. Aiming falls back to the Player's facing direction
  when the mouse ray misses the floor.
- On-screen debug overlay shows **Shots fired**, mouse detected and last input.
- The test is scene-specific and runtime-only (does not overwrite Unity scene).
- Test from the **Game** tab, not Scene; click Game tab to focus.

## Diagnostic
- If **J works but mouse-left does not**, the issue is input focus/mouse capture.
- If neither works but WASD works, confirm on-screen Last attack, and Unity Console.
- If Shots fired increases but enemies don't lose HP, test collision in CombatProjectile.
- The win UI shows VICTORY when all chasing enemies are defeated and Player survives.

The GitHub source is committed but still requires local Unity Play-mode testing.
