using System.Collections.Generic;
using UnityEngine;
namespace CivilizationExchange
{
    public sealed class S01RunSkills : MonoBehaviour
    {
        private readonly int[] levels=new int[3];
        private static readonly string[] Names={"MULTI SHOT","BLAST CHIP","ORBIT CHIP"};
        private static readonly string[] Details={"Extra parallel energy paths","Periodic energy pulse","Orbiting energy chips"};
        private readonly List<GameObject> orbit=new List<GameObject>();
        private float tick;
        private int volleys;
        public int Level(int i)=>levels[i];
        public string Summary=>"Multi "+levels[0]+" | Blast "+levels[1]+" | Orbit "+levels[2];
        public string Description(int i)=>Names[i]+" Lv."+ (levels[i]+1)+"\n"+Details[i];
        public int[] Offer()
        {
            var list=new List<int>();for(int i=0;i<3;i++)if(levels[i]<3)list.Add(i);
            return list.ToArray();
        }
        public void Choose(int i)
        {
            if(i<0||i>=3||levels[i]>=3)return;
            levels[i]++;
            if(i==2)orbit.Add(B01EnergyFx.Chip(transform));
        }
        public void ResetRun()
        {
            System.Array.Clear(levels,0,levels.Length);tick=0;volleys=0;
            foreach(var g in orbit)if(g!=null){g.SetActive(false);Destroy(g);}orbit.Clear();
        }
        public void OnVolley()
        {
            if(levels[1]==0 || ++volleys%5!=0)return;
            float radius=2.5f+levels[1]*.5f;
            B01EnergyFx.Pulse(transform.position,radius,new Color(1f,.65f,.2f));
            ApplyPulse(transform.position,radius,6f*levels[1]);
        }
        private void ApplyPulse(Vector3 center,float radius,float value)
        {
            foreach(var enemy in FindObjectsByType<EnemyChaseAI>(FindObjectsSortMode.None))
            {
                Vector3 d=enemy.transform.position-center;d.y=0;
                if(d.sqrMagnitude>radius*radius)continue;
                var hp=enemy.GetComponent<CombatHealth>();if(hp!=null&&hp.CurrentHealth>0)hp.TakeDamage(value);
            }
        }
        private void Update()
        {
            var controller=GetComponent<TopDownPlayerController>();
            if(controller==null||!controller.enabled||Time.deltaTime<=0)return;
            tick+=Time.deltaTime;bool apply=tick>=.5f;if(apply)tick=0;
            for(int i=0;i<orbit.Count;i++)
            {
                float a=Time.time*3f+i*Mathf.PI*2f/orbit.Count;
                orbit[i].transform.localPosition=new Vector3(Mathf.Cos(a)*1.5f,0,Mathf.Sin(a)*1.5f);
                if(apply)ApplyPulse(orbit[i].transform.position,.65f,4f);
            }
        }
    }
}
