# T05.1 — Fix left-click projectile damage

This update targets an issue observed after T05: AI chase and Player HP worked, but
left-click shots could not damage nearby enemies, so VICTORY was unreachable.

## Changes
- CombatProjectile checks immediate overlap before movement (chasing enemies can
  be inside the projectile spawn location) and swept hits afterward.
- PlayerShooter aims at the CombatHealth collider under the pointer, then falls
  back to the original floor-plane aim.
- Hit logging: `[T05] Projectile hit <name> for 10`.

## Try in Unity
1. Save/commit any local edits to the Battle_T03 scene before pulling.
2. Rider `feature/programming` > Git > Update Project (Merge).
3. Open `Battle_T03`, confirm the Player still has one enabled PlayerShooter.
4. Press Play. **Aim with the mouse directly over a Capsule enemy and hold left-click.**
5. Observe Console `[T05] Projectile hit ...`, then `HP: 20/30` etc.
6. Defeat both enemies for `T05 TEST: VICTORY`.
7. Ensure obsolete `SimpleCombatTest` is removed from Player to prevent Tag errors.

The scripts have been committed but not executed inside the user's local Unity editor.
No scene files were overwritten.
