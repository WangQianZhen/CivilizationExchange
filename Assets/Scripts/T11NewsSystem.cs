using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>T11: simulated news on mission settlement; once per run.</summary>
    public sealed class T11NewsSystem : MonoBehaviour
    {
        public struct NewsRecord
        {
            public int Run;
            public string Category, Title, Body, Effect;
            public decimal PriceBefore, PriceAfter;
            public int FavorBefore, FavorAfter;
        }
        private struct Template
        {
            public string Category, Title, Body;
            public decimal PriceFactor;
            public int FavorDelta;
            public Template(string category, string title, string body,
                decimal priceFactor, int favorDelta)
            {
                Category = category; Title = title; Body = body;
                PriceFactor = priceFactor; FavorDelta = favorDelta;
            }
        }

        private static readonly Template[] Pool =
        {
            new Template("TECH", "AI CHIP BREAKTHROUGH",
                "Aether Dynamics unveils a fictional computing breakthrough.", 1.08m, 0),
            new Template("TECH", "MODEL SAFETY REVIEW",
                "Regulators temporarily review a fictional AI product.", 0.93m, 0),
            new Template("MARKET", "AUTOMATION INVESTMENT WAVE",
                "Virtual investors increase demand for AI equities.", 1.06m, 0),
            new Template("MARKET", "SELLING PRESSURE",
                "Analysts report weaker sentiment toward automation.", 0.94m, 0),
            new Template("POLITICS", "PRESIDENT PRAISES AI",
                "The president voices support for technology investment.", 1.03m, 5),
            new Template("POLITICS", "PUBLIC POLICY HEARING",
                "A hearing raises questions about AI industry oversight.", 0.97m, -5),
            new Template("POLITICS", "INFRASTRUCTURE GRANT",
                "A new fictional technology grant is announced.", 1.05m, 5),
            new Template("MARKET", "EXPORT ORDERS DELAYED",
                "Aether Dynamics reports postponed supply contracts.", 0.95m, -5)
        };

        private readonly List<NewsRecord> history = new List<NewsRecord>();
        private int lastRun, lastIndex = -1;
        private bool unread;

        public bool HasNews => history.Count > 0;
        public bool HasUnreadNews => unread;
        public int Count => history.Count;
        public NewsRecord Latest => history.Count > 0 ? history[0] : default(NewsRecord);
        public IReadOnlyList<NewsRecord> History => history;

        public bool ResolveForRun(int run, T09StockMarket market, T10PresidentialFavor favor)
        {
            if (run <= lastRun || run <= 0 || market == null || favor == null)
                return false;
            int index = Random.Range(0, Pool.Length);
            if (index == lastIndex)
                index = (index + Random.Range(1, Pool.Length)) % Pool.Length;
            lastIndex = index;
            Template item = Pool[index];
            decimal oldPrice = market.SharePrice;
            int oldFavor = favor.Favor;

            market.ApplyNewsImpact(item.PriceFactor, item.Title);
            if (item.FavorDelta != 0)
                favor.ApplyNewsChange(item.FavorDelta, market);
            string percent = ((item.PriceFactor - 1m) * 100m)
                .ToString("+0;-0;0", CultureInfo.InvariantCulture) + "%";
            NewsRecord record = new NewsRecord
            {
                Run = run,
                Category = item.Category,
                Title = item.Title,
                Body = item.Body,
                Effect = "Stock " + percent + " / Favor " +
                    (item.FavorDelta > 0 ? "+" : "") + item.FavorDelta,
                PriceBefore = oldPrice,
                PriceAfter = market.SharePrice,
                FavorBefore = oldFavor,
                FavorAfter = favor.Favor
            };
            history.Insert(0, record);
            if (history.Count > 12) history.RemoveAt(history.Count - 1);
            lastRun = run;
            unread = true;
            Debug.Log("[T11] Run " + run + " | " + record.Title +
                " | " + record.Effect);
            return true;
        }

        public int LastTemplateIndex=>lastIndex;
        public int LastResolvedRun=>lastRun;
        public void Restore(IEnumerable<NewsRecord> records,int run,int index,bool isUnread)
        {
            history.Clear();
            if(records!=null)foreach(var record in records){if(history.Count>=12)break;history.Add(record);}
            lastRun=Mathf.Max(0,run);lastIndex=index>=0&&index<Pool.Length?index:-1;unread=isUnread&&history.Count>0;
        }
        public void MarkRead() { unread = false; }
    }
}
