using System;
using System.Collections.Generic;
using UnityEngine;
namespace Harbor {
    [Serializable] public class ParkMesh{public float[] points;public int[] indices;}
    [Serializable] public class ParkData{
        public ParkMesh road,lake,land;
        public int[] stops,trees;
        public string walk;
        byte[] bits;
        public bool Walkable(float x,float z){
            int a=Mathf.RoundToInt(x)+270,b=Mathf.RoundToInt(z)+320;
            if(a<0||a>=700||b<0||b>=900)return false;
            if(bits==null)bits=Convert.FromBase64String(walk);
            int i=b*700+a;return (bits[i>>3]&(1<<(i&7)))!=0;
        }
    }
    public sealed partial class Neighborhood {
        public ParkData Park {get;private set;}
        readonly List<Mesh> meshes=new List<Mesh>();
        Transform rug,flowers;
        readonly Trail trail=new Trail();
        readonly Transform[] guides=new Transform[12];
        void Guide(Citizen p){
            int target=-1;
            if(p.zone==2)for(int i=0;i<4;i++)if((p.stamps&(1<<i))==0){target=i;break;}
            int here=-1;
            if(target>=0){
                trail.Target(Trail.Index(Park.stops[2*target],Park.stops[2*target+1]),Park.Walkable);
                here=Trail.Index(p.x,p.z-900);
            }
            for(int i=0;i<guides.Length;i++){
                if(here==trail.goal)here=-1;
                here=trail.Next(here);
                var marker=guides[i];
                if(here<0){if(marker.gameObject.activeSelf)marker.gameObject.SetActive(false);continue;}
                if(!marker.gameObject.activeSelf)marker.gameObject.SetActive(true);
                marker.position=new Vector3(Trail.X(here),.095f+.058f*Mathf.Sin(4*windTime-.55f*i),900+Trail.Z(here));
            }
        }
        Transform[] rain=new Transform[100];
        int season=-1;
        void Surface(string name,ParkMesh data,float height,string tint){
            var t=Joint(root,name,Vector3.zero);
            var vs=new Vector3[data.points.Length/2];
            for(int i=0;i<vs.Length;i++)vs[i]=new Vector3(data.points[i*2],height,data.points[i*2+1]+900);
            var m=new Mesh{name=name,vertices=vs,triangles=data.indices};
            m.RecalculateNormals();m.RecalculateBounds();meshes.Add(m);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
            var mat=new Material(shader);ColorUtility.TryParseHtmlString("#"+tint,out var color);
            mat.color=color;palette[name]=mat;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
        void BuildExtras(){
            Park=JsonUtility.FromJson<ParkData>(Resources.Load<TextAsset>("Ohori").text);
            Surface("Park",Park.land,-.06f,"97C678");
            Surface("Pond",Park.lake,-.033f,"56B6B7");
            Surface("Path",Park.road,0,"EFCB99");
            Box(55,-.55f,960,1300,.5f,1500,"79A87D");
            for(int i=0;i<Park.trees.Length;i+=2){
                float x=Park.trees[i],z=900+Park.trees[i+1];
                Box(x,1.6f,z,.45f,3.2f,.45f,"82624B");
                Shape(root,new Vector3(x,3.8f,z),Vector3.one*(3+i%5*.44f),i%8==0?"FFAEC4":i%3==0?"67A278":"68AE78",true);
            }
            for(int i=0;i<4;i++){
                float x=Park.stops[2*i]+1.35f,z=900+Park.stops[2*i+1];
                Box(x,1,z,.16f,2,.16f,"875B40");
                Box(x,1.87f,z,.98f,.8f,.22f,"BD4C32");
                Shape(root,new Vector3(x,2.64f,z),Vector3.one*.68f,"FFCB72",true);
            }
            for(int i=0;i<guides.Length;i++)guides[i]=Shape(root,Vector3.down*8,new Vector3(.27f,.16f,.27f),"FF8838",true);
            // The apartment is fully separated from the street and the real park.
            Box(100,-.16f,0,10,.32f,8,"E6B77F");
            Box(100,1.6f,4,10,3.2f,.16f,"FFE8CA");
            Box(95,1.6f,0,.15f,3.2f,8,"F5CA9E");
            Box(100,1.9f,3.87f,4,1.76f,.1f,"86CAEB");
            for(int i=-1;i<=1;i++)Box(100+i*1.33f,1.9f,3.8f,.07f,1.8f,.09f,"FFF9D9");
            Box(96.6f,.32f,2.45f,2,.64f,2.8f,"855644");
            Box(96.6f,.68f,2.45f,2,.23f,2.79f,"F6E9C3");
            Box(96.6f,.84f,1.98f,2,.12f,1.83f,"6EADB4");
            Box(103.5f,.42f,2.52f,2,.84f,1.2f,"AB6943");
            Box(103.5f,.91f,2.52f,2.2f,.14f,1.4f,"ECB775");
            flowers=Joint(root,"Bouquet",new Vector3(103.5f,1,2.52f));
            Shape(flowers,Vector3.up*.2f,new Vector3(.42f,.5f,.42f),"95C8B0",true);
            for(int i=0;i<6;i++)Shape(flowers,new Vector3(.18f*Mathf.Sin(i),.54f+i*.02f,.18f*Mathf.Cos(i)),Vector3.one*.24f,i%2==0?"FF7985":"FFF398",true);
            rug=Box(100,.024f,0,4,.04f,3,"70AD85");
            Box(-16,1.2f,6,.15f,2.4f,.15f,"6E5238");
            Box(-16,2,6,1.4f,.57f,.19f,"218379");
            for(int i=0;i<rain.Length;i++)rain[i]=Box(0,-20,0,.019f,.29f,.019f,"BDDBEE");
        }
        public void Climate(Town t,Citizen player){
            Guide(player);
            bool indoor=player.zone==1,wet=t.Weather==2&&!indoor;
            float daylight=Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Sin((t.minute-360)*Mathf.PI/720)+.18f)*2));
            float lum=indoor?1:daylight;
            sun.intensity=.16f+lum*(wet?.44f:1.06f);
            sun.transform.rotation=Quaternion.Euler(18+Mathf.Max(0,Mathf.Sin((t.minute-360)*Mathf.PI/720))*49,-70+t.minute*.08f,0);
            sun.color=Color.Lerp(new Color(1,.57f,.35f),new Color(1,.96f,.84f),Mathf.Clamp01(1-Mathf.Abs(t.minute-720)/340f));
            RenderSettings.ambientLight=Color.Lerp(new Color(.29f,.33f,.54f),new Color(.79f,.81f,.85f),lum);
            Color sky=Color.Lerp(new Color(.075f,.135f,.26f),wet?new Color(.55f,.64f,.72f):new Color(.64f,.85f,.96f),lum);
            RenderSettings.fogColor=sky;
            RenderSettings.fogStartDistance=player.zone==2?55:22;
            RenderSettings.fogEndDistance=player.zone==2?(wet?160:460):89;
            if(season!=t.Season){
                season=t.Season;
                string[] shades={"FFAEC4","6BBB78","F59B47","C4DADE"};
                ColorUtility.TryParseHtmlString("#"+shades[season],out var color);palette["FFAEC4"].color=color;
            }
            for(int i=0;i<rain.Length;i++){
                var drop=rain[i];
                if(wet)drop.position=Player.position+new Vector3(i*37%19-9,Mathf.Repeat(i*1.35f-windTime*9,10),i*7%17-8);
                else if(drop.position.y>=0)drop.position=Vector3.down*20;
            }
            if(indoor){
                rug.GetComponent<Renderer>().sharedMaterial=palette[player.decor==0?"70AD85":player.decor==1?"F6E9C3":"86CAEB"];
                flowers.gameObject.SetActive(player.stamps==15);
            }
        }
    }
}
