# T05: Enemy chase, player damage and basic boss

Target: Unity 6000.3.17f1 URP. No editor-menu tools required.

## Before starting

T03 was confirmed working (WASD movement) and T04 was locally verified (left-click projectiles, 30 HP dummy disappears after 3 hits). Do not recreate those systems.

## Set up the player

1. Open `Battle_T03.unity` in Unity.
2. Select **Player** (Capsule) in Hierarchy.
3. **Add Component > Combat Health**, set `Max Health = 100`.
4. The existing Top Down Player Controller and Player Shooter remain attached.

## Turn training dummy into chasing enemy

1. Select **T04 Training Dummy** (Capsule).
2. Keep its `Combat Health` component at `Max Health = 30`.
3. **Add Component > Enemy Chase AI**.
4. Default values: moveSpeed 2.2; detectionRange 20; stoppingDistance 1.4; attackRange 1.7; attackDamage 10; attackCooldown 1.2.
5. Save the scene (Ctrl+S).
6. Play: dummy should chase the player, attack when close, and still die to 3 hits.
7. Open Console to observe player HP decreasing when hit.

## Optional simple boss, using the same script

1. Exit Play.
2. Duplicate the dummy (**Ctrl+D**), rename it `T05 Boss`.
3. Position it away from player, e.g. X=-5, Y=1.5, Z=5.
4. Scale it `(1.5, 1.5, 1.5)`. Note: scaling changes collider size.
5. Set `Combat Health > Max Health = 120`.
6. Set `Enemy Chase AI > Move Speed = 1.5`, `Attack Damage = 20`, `Attack Cooldown = 1.7`, `Stopping Distance = 2`, `Attack Range = 2.3`.
7. Save, Play. Boss is a stronger chase enemy, not a full boss pattern yet.

## Important scope / known limitations

- This is intentionally a **prototype** and moves directly along XZ; no obstacles/pathfinding, animations or knockback.
- Enemy needs no new InputActions or Rigidbody.
- Player death uses the existing `CombatHealth` behavior: when HP reaches 0, the Player GameObject is destroyed. A dedicated failure/results screen belongs to T06.
- Unity scene modifications occur locally and must be committed and pushed later.
- Not yet run in the user's local Unity Editor; confirm behavior before considering T05 completed.
