using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;
namespace CivilizationExchange
{
    public sealed class T12LocalSave:MonoBehaviour
    {
        [Serializable] private sealed class Bulletin
        {
            public int run,beforeFavor,afterFavor;
            public string category,title,body,effect,beforePrice,afterPrice;
        }
        [Serializable] private sealed class Data
        {
            public int version,wins,losses,shares,favor,policies,lastRun,lastIndex;
            public string cash,price,marketMessage,priceChange,favorChange,policy;
            public bool triggered,unread;
            public bool[] collection;
            public Bulletin[] news;
        }
        private T06GameFlow flow;
        private T09StockMarket market;
        private T10PresidentialFavor president;
        private T11NewsSystem news;
        private T07CollectibleManager collection;
        private string PathName=>Path.Combine(Application.persistentDataPath,"civilization-save-v1.json");
        public string Status{get;private set;}="No save yet";
        private bool ready;
        public void Initialize(T06GameFlow f,T09StockMarket m,T10PresidentialFavor p,T11NewsSystem n,T07CollectibleManager c)
        {flow=f;market=m;president=p;news=n;collection=c;ready=true;Load();}
        private static string Money(decimal v)=>v.ToString(CultureInfo.InvariantCulture);
        private static decimal Parse(string value)
        {
            if(!decimal.TryParse(value,NumberStyles.Number,CultureInfo.InvariantCulture,out decimal n)||n<0||n>100000000000000000000m)throw new FormatException("Invalid virtual currency");
            return n;
        }
        private Data Capture()
        {
            var rows=new List<Bulletin>();
            foreach(var n in news.History)rows.Add(new Bulletin{run=n.Run,category=n.Category,title=n.Title,body=n.Body,effect=n.Effect,beforePrice=Money(n.PriceBefore),afterPrice=Money(n.PriceAfter),beforeFavor=n.FavorBefore,afterFavor=n.FavorAfter});
            return new Data{version=1,wins=flow.Victories,losses=flow.Defeats,shares=market.Shares,cash=Money(market.Cash),price=Money(market.SharePrice),marketMessage=market.LastMessage,priceChange=market.LastPriceChangeText,favor=president.Favor,policies=president.PolicyEventCount,triggered=president.LastResultTriggeredPolicy,favorChange=president.LastFavorChange,policy=president.LastPolicyMessage,collection=collection.Export(),news=rows.ToArray(),lastRun=news.LastResolvedRun,lastIndex=news.LastTemplateIndex,unread=news.HasUnreadNews};
        }
        private void Apply(Data d)
        {
            if(d==null||d.version!=1||d.wins<0||d.losses<0||(long)d.wins+d.losses>int.MaxValue||d.shares<0||d.favor<0||d.favor>100||d.policies<0||d.collection==null||d.collection.Length!=6||d.news==null||d.news.Length>12||d.lastRun<0||d.lastRun>d.wins+d.losses)throw new FormatException("Invalid save");
            decimal cash=Parse(d.cash),price=Parse(d.price);if(price<=0)throw new FormatException("Invalid price");
            var rows=new List<T11NewsSystem.NewsRecord>();
            foreach(var n in d.news)
            {
                if(n==null||n.run<=0||n.run>d.lastRun||n.title==null)throw new FormatException("Invalid bulletin");
                rows.Add(new T11NewsSystem.NewsRecord{Run=n.run,Category=n.category,Title=n.title,Body=n.body,Effect=n.effect,PriceBefore=Parse(n.beforePrice),PriceAfter=Parse(n.afterPrice),FavorBefore=n.beforeFavor,FavorAfter=n.afterFavor});
            }
            market.Restore(cash,price,d.shares,d.marketMessage,d.priceChange);
            president.Restore(d.favor,d.policies,d.triggered,d.favorChange,d.policy);
            collection.Restore(d.collection);news.Restore(rows,d.lastRun,d.lastIndex,d.unread);flow.RestoreCounters(d.wins,d.losses);
        }
        private void Load()
        {
            if(!File.Exists(PathName)&&!File.Exists(PathName+".bak"))return;
            foreach(string path in new[]{PathName,PathName+".bak"})
            {
                if(!File.Exists(path))continue;
                try{Apply(JsonUtility.FromJson<Data>(File.ReadAllText(path)));Status=path==PathName?"Save loaded":"Backup recovered";return;}
                catch(Exception ex){Debug.LogWarning("[T12] Cannot load "+path+": "+ex.Message);}
            }
            Status="Invalid save - starting defaults";
        }
        public void Write()
        {
            if(!ready)return;
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                string tmp=PathName+".tmp";File.WriteAllText(tmp,JsonUtility.ToJson(Capture(),true));
                if(File.Exists(PathName))File.Replace(tmp,PathName,PathName+".bak");
                else File.Move(tmp,PathName);
                Status="Progress saved";
            }
            catch(Exception ex){Status="Save failed";Debug.LogWarning("[T12] "+ex.Message);}
        }
        public void Reset()
        {
            if(!ready)return;
            market.Restore(10000m,100m,0,null,null);president.Restore(50,0,false,null,null);
            news.Restore(null,0,-1,false);collection.Restore(null);flow.RestoreCounters(0,0);
            Write();
            if(Status=="Progress saved")
            {
                try{if(File.Exists(PathName+".bak"))File.Delete(PathName+".bak");}catch(Exception ex){Debug.LogWarning("[T12] Backup cleanup: "+ex.Message);}
                Status="Progress reset";
            }
        }
    }
}
