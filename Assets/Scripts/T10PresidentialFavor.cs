using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T10: fictional presidential favor and deterministic boundary events.
    /// Trigger exactly once per mission settlement, then reset favor to 50.
    /// The policy-price shock is applied by T09StockMarket.
    /// </summary>
    public sealed class T10PresidentialFavor : MonoBehaviour
    {
        public const int StartingFavor = 50;
        public const int FavorDelta = 15;

        public int Favor { get; private set; } = StartingFavor;
        public int PolicyEventCount { get; private set; }
        public bool LastResultTriggeredPolicy { get; private set; }

        public string CurrentStatus
        {
            get
            {
                if (Favor >= 80) return "HIGH - Presidential volatility";
                if (Favor <= 20) return "LOW - Industry instability";
                return "STABLE";
            }
        }

        public string LastFavorChange { get; private set; } =
            "Favor: 50/100 (starting neutral)";
        public string LastPolicyMessage { get; private set; } =
            "No exceptional policy announced.";

        public void Restore(int favor,int events,bool triggered,string change,string policy)
        {
            Favor=Mathf.Clamp(favor,0,100);PolicyEventCount=Mathf.Max(0,events);LastResultTriggeredPolicy=triggered;
            LastFavorChange=change??"Favor: 50/100 (starting neutral)";
            LastPolicyMessage=policy??"No exceptional policy announced.";
        }

        public void ApplyMissionResult(bool success, T09StockMarket market)
        {
            int previous = Favor;
            int delta = success ? FavorDelta : -FavorDelta;
            Favor = Mathf.Clamp(previous + delta, 0, 100);
            LastResultTriggeredPolicy = false;

            LastFavorChange = "Presidential favor " +
                (success ? "+" : "-") + FavorDelta +
                ": " + previous + " -> " + Favor;
            LastPolicyMessage = "No exceptional policy announced.";

            if (Favor >= 100)
            {
                // In this satirical world, excessive favor leads to a bad
                // policy announcement, not an unconditional player reward.
                TriggerPolicy(
                    "PRESIDENTIAL POLICY SHOCK: AI sector -20%",
                    0.80m, market);
            }
            else if (Favor <= 0)
            {
                TriggerPolicy(
                    "INDUSTRY CRISIS: AI sector -35%",
                    0.65m, market);
            }

            Debug.Log("[T10] " + LastFavorChange);
        }

        public void ApplyNewsChange(int delta, T09StockMarket market)
        {
            if (delta == 0) return;
            int before = Favor;
            Favor = Mathf.Clamp(Favor + delta, 0, 100);
            LastFavorChange += " | NEWS " + (delta > 0 ? "+" : "") +
                delta + ": " + before + " -> " + Favor;
            if (Favor >= 100)
                TriggerPolicy("PRESIDENTIAL POLICY SHOCK: AI sector -20%",
                    0.80m, market);
            else if (Favor <= 0)
                TriggerPolicy("INDUSTRY CRISIS: AI sector -35%",
                    0.65m, market);
        }

        private void TriggerPolicy(string description, decimal priceFactor,
            T09StockMarket market)
        {
            LastResultTriggeredPolicy = true;
            PolicyEventCount++;
            LastPolicyMessage = description;

            if (market != null)
                market.ApplyPolicyShock(priceFactor, description);

            Favor = StartingFavor;
            LastFavorChange += " | CRITICAL EVENT -> favor reset to 50";
            Debug.Log("[T10] " + LastPolicyMessage + "; " + LastFavorChange);
        }
    }
}
