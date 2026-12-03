using UnityEngine;
namespace CivilizationExchange
{
    public sealed class T07CollectibleManager : MonoBehaviour
    {
        public static readonly string[] ItemNames={"CPU","GPU","RAM","SSD","AI CHIP","SERVER"};
        private readonly bool[] collected=new bool[6];
        private TopDownPlayerController controller;
        private PlayerShooter shooter;
        private float baseDamage,baseCooldown,baseMoveSpeed;
        public int Count {get {int n=0;foreach(bool x in collected)if(x)n++;return n;}}
        public bool IsCollected(int i)=>i>=0&&i<6&&collected[i];
        public string CollectionSummary
        {
            get {string s="";for(int i=0;i<6;i++)if(collected[i])s+=(s.Length>0?", ":"")+ItemNames[i];return Count+"/6 — "+(s.Length>0?s:"None yet");}
        }
        public void Initialize(TopDownPlayerController player,PlayerShooter attack)
        {controller=player;shooter=attack;baseMoveSpeed=player.moveSpeed;baseDamage=attack.attackDamage;baseCooldown=attack.attackCooldown;}
        public void ResetRunEffects()
        {if(controller==null||shooter==null)return;controller.moveSpeed=baseMoveSpeed;shooter.attackDamage=baseDamage;shooter.attackCooldown=baseCooldown;}
        public int ChooseSpawn()
        {
            var missing=new System.Collections.Generic.List<int>();
            for(int i=0;i<6;i++)if(!collected[i])missing.Add(i);
            return missing.Count==0?Random.Range(0,6):missing[Random.Range(0,missing.Count)];
        }
        public bool Collect(int i)
        {if(i<0||i>=6)return false;bool fresh=!collected[i];collected[i]=true;Debug.Log("[S03] Picked up "+ItemNames[i]+(fresh?" (NEW)":" (duplicate)"));return fresh;}
        public bool[] Export()=> (bool[])collected.Clone();
        public void Restore(bool[] values)
        {for(int i=0;i<6;i++)collected[i]=values!=null&&i<values.Length&&values[i];}
    }
}
