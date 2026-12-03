using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace CivilizationExchange
{
    // Actual completed-run closing prices; no fabricated trend.
    public sealed class CEMarketChart:MaskableGraphic
    {
        private readonly List<float> values=new List<float>();
        public void SetPrices(T11NewsSystem news,decimal current)
        {
            var next=new List<float>();
            if(news!=null)for(int i=news.History.Count-1;i>=0;i--)next.Add((float)news.History[i].PriceAfter);
            if(next.Count==0||next[next.Count-1]!=(float)current)next.Add((float)current);
            bool same=next.Count==values.Count;
            if(same)for(int i=0;i<next.Count;i++)if(next[i]!=values[i]){same=false;break;}
            if(same)return;values.Clear();values.AddRange(next);SetVerticesDirty();
        }
        private void Segment(VertexHelper vh,Vector2 a,Vector2 b,float width,Color c)
        {
            var d=(b-a).normalized;var n=new Vector2(-d.y,d.x)*width*.5f;int i=vh.currentVertCount;
            vh.AddVert(a+n,c,Vector2.zero);vh.AddVert(a-n,c,Vector2.zero);vh.AddVert(b-n,c,Vector2.zero);vh.AddVert(b+n,c,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;
            for(int i=0;i<5;i++){float y=Mathf.Lerp(r.yMin,r.yMax,i/4f);Segment(vh,new Vector2(r.xMin,y),new Vector2(r.xMax,y),1,CEUITheme.Edge);}
            if(values.Count==0)return;
            float low=Mathf.Min(values.ToArray()),high=Mathf.Max(values.ToArray());float pad=Mathf.Max(.01f,(high-low)*.12f);low-=pad;high+=pad;
            Vector2 Point(int i)=>new Vector2(Mathf.Lerp(r.xMin+5,r.xMax-5,values.Count==1?.5f:i/(float)(values.Count-1)),Mathf.Lerp(r.yMin+8,r.yMax-8,Mathf.InverseLerp(low,high,values[i])));
            Color c=values[values.Count-1]>=values[0]?CEUITheme.Green:CEUITheme.Red;
            for(int i=1;i<values.Count;i++)Segment(vh,Point(i-1),Point(i),3,c);
            for(int i=0;i<values.Count;i++){var p=Point(i);Segment(vh,p-Vector2.right*3,p+Vector2.right*3,6,c);}
        }
    }
}
