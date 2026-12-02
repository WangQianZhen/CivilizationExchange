using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// Small projectile used by T04. Uses a swept sphere query so hits
    /// do not depend on Rigidbody timing.
    /// </summary>
    public sealed class CombatProjectile : MonoBehaviour
    {
        [Min(0.1f)] public float speed = 16f;
        [Min(0.1f)] public float lifetime = 2f;
        [Min(0.01f)] public float hitRadius = 0.13f;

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

        private void Update()
        {
            if (!initialized) return;

            float distance = speed * Time.deltaTime;
            RaycastHit[] hits = Physics.SphereCastAll(
                transform.position, hitRadius, travelDirection, distance,
                ~0, QueryTriggerInteraction.Ignore);

            float closest = float.MaxValue;
            Collider impacted = null;

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null) continue;
                if (source != null && hit.collider.transform.IsChildOf(source)) continue;
                if (hit.distance >= closest) continue;

                closest = hit.distance;
                impacted = hit.collider;
            }

            if (impacted != null)
            {
                CombatHealth health = impacted.GetComponentInParent<CombatHealth>();
                if (health != null) health.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            transform.position += travelDirection * distance;
            remainingLife -= Time.deltaTime;
            if (remainingLife <= 0f) Destroy(gameObject);
        }
    }
}
