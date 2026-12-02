using UnityEngine;
using UnityEngine.InputSystem;

namespace CivilizationExchange
{
    /// <summary>Click-to-shoot prototype; requires the new Input System.</summary>
    public sealed class PlayerShooter : MonoBehaviour
    {
        [Min(0.01f)] public float attackCooldown = 0.28f;
        [Min(0.1f)] public float attackDamage = 10f;
        [Min(0.1f)] public float spawnForwardOffset = 0.85f;
        [Min(0.1f)] public float spawnHeight = 0.45f;
        public Camera worldCamera;

        private float nextAttackTime;

        private void Update()
        {
            if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
                return;
            if (Time.time < nextAttackTime) return;

            if (worldCamera == null) worldCamera = Camera.main;
            if (worldCamera == null) return;

            Ray ray = worldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane aimPlane = new Plane(Vector3.up, transform.position);
            if (!aimPlane.Raycast(ray, out float hitDistance)) return;

            Vector3 target = ray.GetPoint(hitDistance);
            Vector3 direction = target - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.001f) return;
            direction.Normalize();

            nextAttackTime = Time.time + attackCooldown;
            GameObject shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "T04 Projectile";
            shot.transform.localScale = Vector3.one * 0.28f;
            shot.transform.position = transform.position +
                Vector3.up * spawnHeight + direction * spawnForwardOffset;

            // Cast-based collision is handled by CombatProjectile, not this collider.
            Collider primitiveCollider = shot.GetComponent<Collider>();
            if (primitiveCollider != null) Destroy(primitiveCollider);

            CombatProjectile projectile = shot.AddComponent<CombatProjectile>();
            projectile.Initialize(direction, transform, attackDamage);
        }
    }
}
