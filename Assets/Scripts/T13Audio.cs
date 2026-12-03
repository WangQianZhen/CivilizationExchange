using UnityEngine;
using System.Collections.Generic;
namespace CivilizationExchange
{
    // Original synthesized placeholders. Optional Resources/T13Audio clips override them.
    public sealed class T13Audio:MonoBehaviour
    {
        private static T13Audio instance;
        private AudioSource music,fx;
        private readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        private readonly List<AudioClip> generated=new List<AudioClip>();
        private float lastSweep=-10,lastPulse=-10;
        private void Awake()
        {
            instance=this;
            music=gameObject.AddComponent<AudioSource>();music.loop=true;music.playOnAwake=false;music.volume=.15f;music.spatialBlend=0;
            fx=gameObject.AddComponent<AudioSource>();fx.playOnAwake=false;fx.volume=.32f;fx.spatialBlend=0;
        }
        public static void Music(bool battle)
        {
            if(instance==null)return;
            var a=instance;var clip=a.Get(battle?"Battle":"Office",true);
            if(a.music.clip==clip&&a.music.isPlaying)return;
            a.music.clip=clip;a.music.Play();
        }
        public static void StopMusic(){if(instance!=null)instance.music.Stop();}
        public static void Cue(string name)
        {
            if(instance==null)return;
            var a=instance;
            if(name=="Sweep"){if(Time.unscaledTime-a.lastSweep<.09f)return;a.lastSweep=Time.unscaledTime;}
            if(name=="Pulse"){if(Time.unscaledTime-a.lastPulse<.10f)return;a.lastPulse=Time.unscaledTime;}
            a.fx.PlayOneShot(a.Get(name,false));
        }
        private AudioClip Get(string name,bool loop)
        {
            if(clips.TryGetValue(name,out var cached))return cached;
            var clip=Resources.Load<AudioClip>("T13Audio/"+name);
            if(clip==null)
            {
                const int rate=22050;
                float length=loop?8f:name=="Success"||name=="Failed"?.8f:.18f;
                int count=Mathf.RoundToInt(rate*length);float[] data=new float[count];
                float pitch=name=="Pickup"?660:name=="Select"?440:name=="Success"?523:name=="Failed"?165:name=="Sweep"?110:name=="Pulse"?82:240;
                for(int i=0;i<count;i++)
                {
                    float t=i/(float)rate;
                    if(loop)
                    {
                        float beat=t*(name=="Battle"?3f:1.5f);
                        float env=Mathf.Exp(-4f*(beat-Mathf.Floor(beat)));
                        float fade=Mathf.Min(1f,Mathf.Min(t,length-t)*12f);
                        data[i]=fade*(.13f*Mathf.Sin(2*Mathf.PI*55*t)+.07f*env*Mathf.Sin(2*Mathf.PI*(name=="Battle"?110:82.5f)*t));
                    }
                    else
                    {
                        float progress=t/length;
                        float env=Mathf.Min(1f,t*100f)*(1f-progress)*(1f-progress);
                        data[i]=.45f*env*Mathf.Sin(2*Mathf.PI*pitch*t*(name=="Failed"?1f-progress*.3f:1f+progress*.35f));
                    }
                }
                clip=AudioClip.Create("T13 "+name,count,1,rate,false);clip.SetData(data,0);generated.Add(clip);
            }
            clips[name]=clip;return clip;
        }
        private void OnDestroy(){if(instance==this)instance=null;foreach(var c in generated)if(c!=null)Destroy(c);}
    }
}
