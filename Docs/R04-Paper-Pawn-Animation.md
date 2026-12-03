# R04 Paper pawn animation
No scene edits. R03.1 visual-only integration remains intact.
- Idle breathing and round-eye blink, movement hop and sway, shot recoil,
  enemy attack tilt, damage flash and wobble, spawn squash/stretch.
- Enemy death removes gameplay actor immediately and leaves a short
  non-colliding paper fall/shrink under its room. Player defeat uses
  unscaled time during result pause; next mission resets its pose.
- Player and normal enemy only. Boss art/animation is R05; slash VFX
  and enemy count changes are B01. No damage/cooldown/stat changes.
- No transparency fade: shrink is used to avoid changing URP material
  render modes. No new art generation needed.
- Test Play mode after pulling. Check both victory and defeat, restart,
  room transitions, no red Console errors, no orphan enemy visuals.
Unity compilation and visual behavior require local acceptance.
