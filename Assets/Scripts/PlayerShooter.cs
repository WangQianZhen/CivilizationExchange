using UnityEngine;
using UnityEngine.InputSystem;

namespace CivilizationExchange
{
    /// <summary>
    /// T05.2: Mouse-left and J-key attack with visible shot diagnostic.
    /// Projectiles fire even when the mouse ray misses the arena.
    /// </summary>
    public sealed class PlayerShooter : MonoBehaviour
    {
        [Min(0.01f)] public float attackCooldown = 0.28f;
        [Min(0.1f)] public float attackDamage = 10f;
        [Min(0.1f)] public float spawnForwardOffset = 0.85f;
        [Min(0.1f)] public float spawnHeight = 0.45f;
        public Camera worldCamera;

        public int ShotsFired { get; private set; }
        public string LastShotInput { get; private set; } = "None";

        private float nextAttackTime;

        private void Update()
        {
            bool mouseAttack = Mouse.current != null && Mouse.current.leftButton.isPressed;
            bool keyboardAttack = Keyboard.current != null && Keyboard.current.jKey.isPressed;

            if (!mouseAttack && !keyboardAttack) return;
            if (Time.time < nextAttackTime) return;

            if (worldCamera == null) worldCamera = Camera.main;

            Vector3 direction = transform.forward;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.001f) direction = Vector3.forward;

            if (mouseAttack && worldCamera != null)
            {
                Ray ray = worldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
                RaycastHit[] hits = Physics.RaycastAll(
                    ray, 200f, ~0, QueryTriggerInteraction.Ignore);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

                CombatHealth aimedEnemy = null;
                foreach (RaycastHit hit in hits)
                {
                    if (hit.collider == null) continue;
                    CombatHealth health = hit.collider.GetComponentInParent<CombatHealth>();
                    if (health != null && health.transform != transform &&
                        !health.transform.IsChildOf(transform))
                    {
                        aimedEnemy = health;
                        break;
                    }
                }

                Vector3 aimPoint;
                bool hasAimPoint = false;
                if (aimedEnemy != null)
                {
                    aimPoint = aimedEnemy.transform.position;
                    hasAimPoint = true;
                }
                else
                {
                    Plane plane = new Plane(Vector3.up, transform.position);
                    if (plane.Raycast(ray, out float distance) && distance > 0f)
                    {
                        aimPoint = ray.GetPoint(distance);
                        hasAimPoint = true;
                    }
                    else aimPoint = Vector3.zero;
                }

                if (hasAimPoint)
                {
                    Vector3 mouseDirection = aimPoint - transform.position;
                    mouseDirection.y = 0f;
                    if (mouseDirection.sqrMagnitude > 0.001f)
                        direction = mouseDirection;
                }
            }

            direction.Normalize();
            nextAttackTime = Time.time + attackCooldown;

            S01RunSkills skills = GetComponent<S01RunSkills>();
            int count = 1 + (skills != null ? skills.Level(0) : 0);
            for(int i=0;i<count;i++)
            {
            float offset=(i-(count-1)*.5f)*.35f;
            Vector3 side=Vector3.Cross(Vector3.up,direction);
            GameObject shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "T05 Projectile";
            shot.transform.localScale = Vector3.one * 0.28f;
            shot.transform.position = transform.position +
                Vector3.up * spawnHeight + direction * spawnForwardOffset + side*offset;

            Collider primitiveCollider = shot.GetComponent<Collider>();
            if (primitiveCollider != null) { primitiveCollider.enabled=false; Destroy(primitiveCollider); }

            CombatProjectile projectile = shot.AddComponent<CombatProjectile>();
            projectile.Initialize(direction, transform, attackDamage);

            }
            T13Audio.Cue("Shot");
            if(skills!=null)skills.OnVolley();
            GetComponent<R04PawnMotion>()?.PlayAttack();
            ShotsFired++;
            LastShotInput = mouseAttack ? "Mouse Left" : "Keyboard J";
            if (ShotsFired <= 3)
                Debug.Log("[T05] Shot fired #" + ShotsFired + " (" + LastShotInput + ")");
        }
    }
}
