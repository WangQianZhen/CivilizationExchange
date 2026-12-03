using System.Collections.Generic;
using UnityEngine;

namespace CivilizationExchange
{
    // Visual-only animation. Never moves the actor root or its collider.
    public sealed class R04PawnMotion : MonoBehaviour
    {
        private Transform model;
        private bool player, boss, defeated;
        private float AttackDuration => boss ? .38f : .18f;
        private float HitDuration => boss ? .32f : .22f;
        private float SpawnDuration => boss ? .8f : .4f;
        private Vector3 basePosition, baseScale, previous;
        private float clock, attack, hit, spawn, defeatTime, moving;
        private float blinkAt = 2.5f;
        private readonly List<Transform> eyes = new List<Transform>();
        private readonly List<Vector3> eyeScales = new List<Vector3>();
        private Renderer[] renderers;
        private MaterialPropertyBlock block;
        private bool flashing;

        public void Initialize(Transform visual, bool isPlayer, bool isBoss = false)
        {
            model = visual;
            player = isPlayer;
            boss = isBoss;
            basePosition = model.localPosition;
            baseScale = model.localScale;
            previous = transform.position;
            renderers = model.GetComponentsInChildren<Renderer>(true);
            block = new MaterialPropertyBlock();
            foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
            {
                if (!child.name.StartsWith("RoundEye") && !child.name.StartsWith("Pupil")) continue;
                eyes.Add(child);
                eyeScales.Add(child.localScale);
            }
            if (!player) PlaySpawn();
        }

        public void PlayAttack() { if (!defeated) attack = AttackDuration; }
        public void PlayHit() { if (!defeated) hit = HitDuration; }
        public void PlaySpawn() { if (!defeated) spawn = SpawnDuration; }

        public void ResetPose()
        {
            defeated = false;
            attack = hit = spawn = defeatTime = moving = clock = 0f;
            blinkAt = 2.5f;
            previous = transform.position;
            if (model == null) return;
            model.localPosition = basePosition;
            model.localScale = baseScale;
            SetFlash(false);
            SetBlink(1f);
        }

        public void PlayDefeat(bool destroyActor)
        {
            if (defeated || model == null) return;
            defeated = true;
            defeatTime = 0f;
            SetFlash(false);
            SetBlink(1f);
            if (destroyActor)
            {
                // Keep the visual briefly under the room, not under the
                // immediately destroyed gameplay actor. Room cleanup still owns it.
                Transform detached = model;
                detached.SetParent(transform.parent, true);
                detached.gameObject.AddComponent<R04PaperDefeat>().Begin(boss);
                model = null;
            }
        }

        private void SetBlink(float factor)
        {
            for (int i = 0; i < eyes.Count; i++)
                if (eyes[i] != null)
                {
                    Vector3 s = eyeScales[i];
                    s.y *= factor;
                    eyes[i].localScale = s;
                }
        }

        private void SetFlash(bool on)
        {
            if (flashing == on || renderers == null) return;
            flashing = on;
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null) continue;
                for (int i = 0; i < renderer.sharedMaterials.Length; i++)
                {
                    renderer.GetPropertyBlock(block, i);
                    if (on)
                    {
                        block.SetColor("_BaseColor", new Color(1f,.33f,.28f));
                        renderer.SetPropertyBlock(block, i);
                    }
                    else
                    {
                        // These R02 visual-only instances have no preexisting
                        // per-material overrides. Shared art assets stay intact.
                        renderer.SetPropertyBlock(null, i);
                    }
                    block.Clear();
                }
            }
        }

        public void RenderPose(Quaternion facing)
        {
            if (model == null) return;
            if (defeated)
            {
                // The result screen pauses gameplay immediately. Only the
                // paper fall advances on unscaled time.
                defeatTime = Mathf.Min(.55f, defeatTime + Time.unscaledDeltaTime);
                float p = Mathf.SmoothStep(0f,1f,defeatTime/.55f);
                model.localPosition = basePosition;
                model.localScale = baseScale;
                model.rotation = facing * Quaternion.Euler(88f*p,0f,20f*p);
                return;
            }

            float dt = Time.deltaTime;
            Vector3 displacement = transform.position - previous;
            displacement.y = 0;
            previous = transform.position;
            if (dt > 0f)
            {
                // Ignore teleports between rooms.
                float speed = displacement.magnitude > 2f ? 0f : displacement.magnitude / dt;
                moving = Mathf.MoveTowards(moving, speed > .15f ? 1f : 0f, dt*9f);
                clock += dt;
                attack = Mathf.Max(0, attack-dt);
                hit = Mathf.Max(0, hit-dt);
                spawn = Mathf.Max(0, spawn-dt);
                if (clock > blinkAt + .14f) blinkAt = clock + 2.6f;
            }
            float wave = Mathf.Sin(clock * (boss ? 7f : player ? 12f : 15f));
            float idle = Mathf.Sin(clock*(boss ? 1.8f : 3f))*(boss ? .075f : .045f)*(1f-moving);
            float hop = Mathf.Abs(wave)*(boss ? .18f : .25f)*moving;
            float recoil = Mathf.Sin(Mathf.PI * attack/AttackDuration);
            float shake = Mathf.Sin(hit*(boss ? 65f : 90f))*(hit/HitDuration)*(boss ? .22f : .13f);
            float entry = 1f-spawn/SpawnDuration;
            float stretch = spawn > 0f ? Mathf.Lerp(.30f,1f,entry) + Mathf.Sin(entry*Mathf.PI)*.40f : 1f;
            model.localPosition = basePosition + Vector3.up*(hop + (spawn>0f ? .32f*Mathf.Sin(entry*Mathf.PI) : 0f));
            if (boss && spawn > 0f)
            {
                // Visual-only drop, then brief squash and recovery.
                float drop = Mathf.Clamp01(entry / .65f);
                float landing = Mathf.Clamp01((entry-.65f)/.35f);
                model.localPosition = basePosition + Vector3.up * (1.1f*(1f-drop*drop));
                stretch = entry < .65f ? 1f : 1f-.25f*Mathf.Sin(landing*Mathf.PI);
            }
            float bounceStretch = wave * (boss ? .045f : .085f) * moving;
            float squash = (boss ? .17f : .12f) * recoil;
            model.localScale = Vector3.Scale(baseScale,new Vector3(1f-idle-bounceStretch+squash, (1f+idle+bounceStretch-squash)*stretch, 1f));
            // Recoil is a stylized paper pose, not a gameplay direction change.
            model.rotation = facing * Quaternion.Euler((boss ? 38f : player ? -22f : 28f)*recoil,0f, wave*(boss ? 8f : 12f)*moving+shake*90f);
            model.position += facing * Vector3.right * shake;
            model.position += facing * Vector3.forward * ((boss ? .20f : player ? -.16f : .14f)*recoil);
            SetFlash(hit > .08f);
            float blink = clock >= blinkAt && clock < blinkAt+.14f
                ? Mathf.Max(.08f,Mathf.Abs((clock-blinkAt)/.07f-1f)) : 1f;
            SetBlink(blink);
        }
    }
}
