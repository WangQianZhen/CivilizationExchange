using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T05.1: Projectile collision supports targets overlapping the spawn point
    /// and swept movement. Damage is applied only to objects with CombatHealth,
    /// never to the owner. This is a workshop combat prototype.
    /// </summary>
    public sealed class CombatProjectile : MonoBehaviour
    {
        [Min(0.1f)] public float speed = 16f;
        [Min(0.1f)] public float lifetime = 2f;
        [Min(0.01f)] public float hitRadius = 0.20f;

        private Vector3 travelDirection;
        private Transform source;
        private float damage;
        private float remainingLife;
        private bool initialized;

        public void Initialize(Vector3 direction, Transform owner, float attackDamage)
        {
            travelDirection = direction.normalized;
            source = owner;
            damage = attackDamage;
            remainingLife = lifetime;
            initialized = true;
        }

        private bool IsOwner(Collider collider)
        {
            // Destroy(Collider) is deferred until the end of the frame.
            // Ignore this projectile's own primitive collider as well.
            if (collider.transform == transform) return true;
            return source != null &&
                (collider.transform == source || collider.transform.IsChildOf(source));
        }

        private bool TryDamage(Collider collider)
        {
            if (collider == null || IsOwner(collider)) return false;
            CombatHealth health = collider.GetComponentInParent<CombatHealth>();
            if (health == null) return false;

            // Prevent same-frame damage more than once.
            initialized = false;
            health.TakeDamage(damage);
            Debug.Log("[T05] Projectile hit " + health.name + " for " + damage);
            Destroy(gameObject);
            return true;
        }

        public static void ClearAll()
        {
            foreach(var shot in FindObjectsByType<CombatProjectile>(FindObjectsSortMode.None))
            { shot.initialized=false; Destroy(shot.gameObject); }
        }

        private void Update()
        {
            if (!initialized || Time.timeScale<=0f) return;
            if(source==null){Destroy(gameObject);return;}

            // Sweep queries can miss a collider when the projectile starts
            // already overlapping it, especially while enemies chase closely.
            Collider[] touching = Physics.OverlapSphere(
                transform.position, hitRadius, ~0, QueryTriggerInteraction.Ignore);
            foreach (Collider collider in touching)
            {
                if (TryDamage(collider)) return;
            }

            float distance = speed * Time.deltaTime;
            RaycastHit[] hits = Physics.SphereCastAll(
                transform.position, hitRadius, travelDirection, distance,
                ~0, QueryTriggerInteraction.Ignore);

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null || IsOwner(hit.collider)) continue;
                if (TryDamage(hit.collider)) return;

                // Ignore the ground while moving horizontally. Other solid
                // obstacles stop projectiles so they cannot pass through walls.
                if (hit.collider.gameObject.name == "ArenaFloor") continue;
                initialized = false;
                Destroy(gameObject);
                return;
            }

            transform.position += travelDirection * distance;
            remainingLife -= Time.deltaTime;
            if (remainingLife <= 0f)
            {
                initialized = false;
                Destroy(gameObject);
            }
        }
    }
}
