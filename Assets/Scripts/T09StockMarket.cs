using System;
using System.Globalization;
using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// T09: One fictional company, integer share purchases/sales, and
    /// mission-driven price changes. Stored in memory for the Play session.
    /// No real market data, money, currency exchange, or brokerage access.
    /// </summary>
    public sealed class T09StockMarket : MonoBehaviour
    {
        public string CompanyName => "Aether Dynamics";
        public decimal Cash { get; private set; } = 10000m;
        public decimal SharePrice { get; private set; } = 100m;
        public int Shares { get; private set; }
        public decimal HoldingsValue => SharePrice * Shares;
        public decimal NetWorth => Cash + HoldingsValue;

        public string CashText => Money(Cash);
        public string PriceText => Money(SharePrice);
        public string NetWorthText => Money(NetWorth);
        public string LastMessage { get; private set; } =
            "Choose a share quantity, then BUY or SELL.";
        public string LastPriceChangeText { get; private set; } =
            "No mission price change yet.";

        public void Restore(decimal cash,decimal price,int shares,string message,string change)
        {
            Cash=Math.Max(0m,cash);SharePrice=Math.Max(.01m,price);Shares=Math.Max(0,shares);
            LastMessage=message??"Choose a share quantity, then BUY or SELL.";
            LastPriceChangeText=change??"No mission price change yet.";
        }

        private static string Money(decimal amount) =>
            amount.ToString("N2", CultureInfo.InvariantCulture);

        public bool Buy(int quantity)
        {
            if (quantity <= 0)
            {
                ReportInvalidQuantity();
                return false;
            }

            if (quantity > int.MaxValue - Shares)
            {
                LastMessage = "BUY denied: share count limit reached.";
                return false;
            }

            decimal cost = SharePrice * quantity;
            if (cost > Cash)
            {
                LastMessage = "BUY denied: insufficient cash.";
                return false;
            }

            Cash -= cost;
            Shares += quantity;
            LastMessage = "Bought " + quantity + " share(s) for $" + Money(cost) + ".";
            Debug.Log("[T09] " + LastMessage);
            return true;
        }

        public bool Sell(int quantity)
        {
            if (quantity <= 0)
            {
                ReportInvalidQuantity();
                return false;
            }
            if (quantity > Shares)
            {
                LastMessage = "SELL denied: insufficient shares.";
                return false;
            }

            decimal proceeds = SharePrice * quantity;
            Shares -= quantity;
            Cash += proceeds;
            LastMessage = "Sold " + quantity + " share(s) for $" + Money(proceeds) + ".";
            Debug.Log("[T09] " + LastMessage);
            return true;
        }

        public void ReportInvalidQuantity()
        {
            LastMessage = "Enter a positive whole number of shares.";
        }

        public void ApplyNewsImpact(decimal multiplier, string headline)
        {
            if (multiplier <= 0m || multiplier > 2m) return;
            decimal before = SharePrice;
            SharePrice = Math.Max(0.01m, Math.Round(before * multiplier,
                2, MidpointRounding.AwayFromZero));
            LastPriceChangeText += " | NEWS: $" + Money(before) +
                " -> $" + Money(SharePrice);
            LastMessage = "NEWS: " + headline;
            Debug.Log("[T11] " + headline + ": $" + Money(before) +
                " -> $" + Money(SharePrice));
        }

        public void ApplyPolicyShock(decimal multiplier, string description)
        {
            // A single, additional price adjustment after normal mission
            // settlement. This is virtual currency and not a real market.
            if (multiplier <= 0m || multiplier > 1m)
                return;

            decimal oldPrice = SharePrice;
            SharePrice = Math.Max(0.01m,
                Math.Round(SharePrice * multiplier, 2,
                    MidpointRounding.AwayFromZero));

            LastPriceChangeText += " | POLICY: $" + Money(oldPrice) +
                " -> $" + Money(SharePrice);
            LastMessage = description;
            Debug.Log("[T09/T10] " + description + "; $" +
                Money(oldPrice) + " -> $" + Money(SharePrice));
        }

        public void ApplyMissionResult(bool success)
        {
            decimal oldPrice = SharePrice;
            decimal multiplier = success ? 1.10m : 0.90m;

            // Round to cents and preserve a nonzero share price.
            SharePrice = Math.Max(0.01m,
                Math.Round(oldPrice * multiplier, 2, MidpointRounding.AwayFromZero));
            LastPriceChangeText = (success ? "SUCCESS: +10% " : "FAILED: -10% ") +
                "$" + Money(oldPrice) + " -> $" + Money(SharePrice);
            LastMessage = LastPriceChangeText;
            Debug.Log("[T09] " + LastPriceChangeText +
                "; shares=" + Shares + "; net worth=$" + NetWorthText);
        }
    }
}
