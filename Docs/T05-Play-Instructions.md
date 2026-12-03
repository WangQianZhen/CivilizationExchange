# T05 — Player HP, chase enemy, simple Boss (auto-setup)

Unity 6000.3.17f1, URP, new Input System.

### Start

1. In Rider, **save/commit your local Unity scene changes** before updating the branch. Update `feature/programming` (Git > Update Project).
2. In Unity, open the saved `Assets/Scenes/Battle_T03.unity`.
3. Wait for compilation and ensure Console shows **0 C# errors**.
4. Press Play. No `Civilization Exchange` editor menu is needed.

### What happens automatically

Only in scene named `Battle_T03`, the runtime helper:
- Adds a `CombatHealth` component with **100 HP** to Player if missing.
- Adds `EnemyChaseAI` to `T04 Training Dummy` if missing.
- Spawns `T05 Boss` with **120 HP**, slower chase and stronger melee damage.
- Shows a small overlay with Player HP, enemy count and victory/defeat.
- Uses the existing `PlayerShooter` and `CombatProjectile`; no Tag=Enemy required.

### Test

- WASD moves, left click fires projectiles.
- Training Dummy pursues Player and attacks when within range.
- Boss pursues and has 120 HP; 10 damage per hit means about 12 projectile hits.
- After defeating both, the screen says **T05 TEST: VICTORY**.
- If Player HP reaches zero, **T05 TEST: DEFEAT**.

### Scope / caveats

- The setup exists **only during Play Mode**: it does not save AI components or Boss into scene YAML. This is intentional to avoid touching your T04 scene.
- To keep the setup for other scenes later, build permanent prefabs and a battle manager in T06.
- This is prototype AI: direct chase on XZ, no obstacle avoidance, animations or boss phases.
- A permanent result screen and retry flow belong to T06.
- This code has not been run in your local Unity Editor. Test there before marking T05 done.
- If `SimpleCombatTest` is still attached, remove that obsolete test component to avoid missing `Enemy` tag errors.
