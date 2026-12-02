# T04 Combat prototype

Unity 6000.3.17f1 / URP / Input System.

## Quick start

1. In Rider, commit your local T03 changes (notably the missing `#endif` fix and `Battle_T03.unity`) and push to `feature/programming`.
2. Pull the latest `feature/programming` branch. The same `#endif` fix also exists remotely.
3. In Unity, open `Assets/Scenes/Battle_T03.unity`.
4. Unity menu: **Civilization Exchange > Add T04 Combat to Current Scene**.
5. Save the scene (Ctrl+S).
6. Press Play. Use WASD to move, point mouse toward the purple/white training dummy (Capsule), and **hold left-click** to fire.
7. Check the Console. Each hit deals 10 damage; the 30 HP dummy disappears after three hits.

## Scripts

- `PlayerShooter.cs`: mouse attack and cooldown.
- `CombatProjectile.cs`: spherecast-based projectile movement and collision.
- `CombatHealth.cs`: simple health, damage, death.
- `CET04CombatSetup.cs`: non-destructive setup menu, does not modify existing scenes in Git.

## Scope

- Minimal stationary dummy: enemy chase AI belongs to T05.
- No art assets, economy, boss, UI health bar or skill system.
- The Unity editor/gameplay tests have not yet been run; test on the user's local editor.
- Changes to the scene created through the Unity menu are local until committed and pushed.
