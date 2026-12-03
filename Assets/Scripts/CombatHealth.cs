using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>Minimal damageable target for the T04 combat prototype.</summary>
    public sealed class CombatHealth : MonoBehaviour
    {
        [Min(1f)] public float maxHealth = 30f;
        public float CurrentHealth { get; private set; }

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void ResetToMaximum()\n        {\n            CurrentHealth = maxHealth;\n        }\n\n        public void TakeDamage(float amount)
        {
            if (CurrentHealth <= 0f || amount <= 0f) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            Debug.Log(name + " HP: " + CurrentHealth + "/" + maxHealth);

            if (CurrentHealth <= 0f)
            {
                Debug.Log(name + " defeated!");
                Destroy(gameObject);
            }
        }
    }
}
