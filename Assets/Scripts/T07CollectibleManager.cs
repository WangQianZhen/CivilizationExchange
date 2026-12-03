using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T07: choose one of three temporary tech collectibles per run.
    /// Successful runs also unlock that item's collection record in Office.
    /// No disk save yet (T12).
    /// </summary>
    public sealed class T07CollectibleManager : MonoBehaviour
    {
        private static readonly string[] ItemNames =
        {
            "Enhanced Chip", "Overclock Module", "Motion Chip"
        };

        private TopDownPlayerController controller;
        private PlayerShooter shooter;

        private float baseDamage;
        private float baseCooldown;
        private float baseMoveSpeed;
        private readonly bool[] collected = new bool[3];
        private int selectedIndex = -1;

        public string CurrentItemName =>
            selectedIndex >= 0 ? ItemNames[selectedIndex] : "None";

        public string CollectionSummary
        {
            get
            {
                string names = "";
                for (int i = 0; i < collected.Length; i++)
                {
                    if (!collected[i]) continue;
                    if (names.Length > 0) names += ", ";
                    names += ItemNames[i];
                }
                return names.Length > 0 ? names : "None yet";
            }
        }

        public void Initialize(TopDownPlayerController player, PlayerShooter attack)
        {
            controller = player;
            shooter = attack;
            baseMoveSpeed = controller.moveSpeed;
            baseDamage = shooter.attackDamage;
            baseCooldown = shooter.attackCooldown;
        }

        public void ResetRunEffects()
        {
            if (controller == null || shooter == null) return;

            controller.moveSpeed = baseMoveSpeed;
            shooter.attackDamage = baseDamage;
            shooter.attackCooldown = baseCooldown;
            selectedIndex = -1;
        }

        public void ChooseForRun(int index)
        {
            if (index < 0 || index >= ItemNames.Length ||
                selectedIndex >= 0 || controller == null || shooter == null)
                return;

            // Reapply from baseline to avoid bonuses stacking between runs.
            controller.moveSpeed = baseMoveSpeed;
            shooter.attackDamage = baseDamage;
            shooter.attackCooldown = baseCooldown;

            selectedIndex = index;
            switch (index)
            {
                case 0:
                    shooter.attackDamage = baseDamage * 1.2f;
                    break;
                case 1:
                    shooter.attackCooldown = baseCooldown * 0.8f;
                    break;
                case 2:
                    controller.moveSpeed = baseMoveSpeed * 1.2f;
                    break;
            }

            Debug.Log("[T07] Selected " + CurrentItemName +
                ": Damage=" + shooter.attackDamage.ToString("0.##") +
                ", Cooldown=" + shooter.attackCooldown.ToString("0.###") +
                ", Speed=" + controller.moveSpeed.ToString("0.##"));
        }

        public void FinalizeRun(bool won)
        {
            if (won && selectedIndex >= 0)
            {
                collected[selectedIndex] = true;
                Debug.Log("[T07] Collected permanently for this Play session: " +
                    CurrentItemName);
            }
            else if (!won)
            {
                Debug.Log("[T07] Mission failed; no collectible recorded.");
            }
        }
    }
}
