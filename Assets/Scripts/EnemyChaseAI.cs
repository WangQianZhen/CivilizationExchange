using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T05 prototype: automatically chase the player on a flat XZ arena and
    /// damage their CombatHealth while within attack range.
    /// Attach to the enemy Capsule (which should have a Collider).
    /// </summary>
    public sealed class EnemyChaseAI : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;
        
        [Header("Movement")]
        [Min(0f)] public float moveSpeed = 2.2f;
        [Min(0.1f)] public float detectionRange = 20f;
        [Min(0.1f)] public float stoppingDistance = 1.4f;
        [Min(0f)] public float turnSpeed = 720f;

        [Header("Attack")]
        [Min(0.1f)] public float attackRange = 1.7f;
        [Min(0.1f)] public float attackDamage = 10f;
        [Min(0.05f)] public float attackCooldown = 1.2f;

        private CombatHealth targetHealth;
        private float nextAttackAt;

        private void Start()
        {
            FindTarget();
        }

        private void FindTarget()
        {
            if (target == null)
            {
                TopDownPlayerController player =
                    FindFirstObjectByType<TopDownPlayerController>();
                if (player != null) target = player.transform;
            }

            targetHealth = target != null
                ? target.GetComponent<CombatHealth>()
                : null;
        }

        private void Update()
        {
            if (target == null || Time.deltaTime <= 0f) return;
            var self = GetComponent<CombatHealth>();
            if (self != null && self.CurrentHealth <= 0f) return;

            // A destroyed player object causes target to compare equal to null.
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            float distance = direction.magnitude;
            if (distance > detectionRange) return;

            if (distance > 0.01f)
            {
                Quaternion facing = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, facing, turnSpeed * Time.deltaTime);
            }

            if (distance > stoppingDistance)
            {
                float step = Mathf.Min(
                    moveSpeed * Time.deltaTime,
                    distance - stoppingDistance);
                Vector3 separation=Vector3.zero;
                foreach(var other in FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None))
                {
                    if(other==this || other.transform.parent!=transform.parent) continue;
                    Vector3 away=transform.position-other.transform.position;away.y=0;
                    float len=away.magnitude;
                    if(len<1.4f && len>.001f)separation+=away.normalized*(1.4f-len);
                }
                transform.position+=(direction.normalized+separation).normalized*step;
            }

            if (distance <= attackRange && Time.time >= nextAttackAt)
            {
                nextAttackAt = Time.time + attackCooldown;
                if (targetHealth != null)
                {
                    GetComponent<R04PawnMotion>()?.PlayAttack();
                    B01EnergyFx.Sweep(transform.position, direction, attackRange, transform.localScale.x>1.2f?Color.red:new Color(1f,.5f,.2f));
                    targetHealth.TakeDamage(attackDamage);
                    Debug.Log(name + " attacked Player for " + attackDamage);
                }
            }
        }
    }
}
