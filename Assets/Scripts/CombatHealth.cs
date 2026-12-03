using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>Minimal damageable target for the T04 combat prototype.</summary>
    public sealed class CombatHealth : MonoBehaviour
    {
        [Min(1f)] public float maxHealth = 30f;
        public float CurrentHealth { get; private set; }
        public bool destroyOnDeath = true;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void ResetToMaximum()
        {
            CurrentHealth = maxHealth;
        }

        public void RestoreHealth(float amount)
        {
            if (CurrentHealth <= 0f || amount <= 0f) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            Debug.Log(name + " healed to " + CurrentHealth + "/" + maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (CurrentHealth <= 0f || amount <= 0f) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            Debug.Log(name + " HP: " + CurrentHealth + "/" + maxHealth);

            if (CurrentHealth <= 0f)
            {
                Debug.Log(name + " defeated!");
                if (destroyOnDeath)
                    Destroy(gameObject);
            }
        }
    }
}
