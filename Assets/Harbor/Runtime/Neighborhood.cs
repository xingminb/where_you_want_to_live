using System.Collections.Generic;
using UnityEngine;

namespace Harbor
{
    // All positions are local metres. +Z faces the lake.
    public sealed partial class Neighborhood
    {
        readonly Transform root;
        readonly Shader shader;
        readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        public readonly Dictionary<Place, Vector3> Stops = new Dictionary<Place, Vector3>();
        public readonly Transform Player;
        readonly Transform neighbor;
        Light sun;
        readonly District data;



        Transform Shape(Transform parent, Vector3 position, Vector3 size, string hex,
            bool round = false, bool solid = false)
        {
            var part = GameObject.CreatePrimitive(round ? PrimitiveType.Sphere : PrimitiveType.Cube);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            if (!solid) part.GetComponent<Collider>().enabled = false;
            if (round && position.y>2 && position.z>9 && position.z<10)
                leavesCanopy.Add(new KeyValuePair<Transform,Vector3>(part.transform,position));
            if (!palette.TryGetValue(hex, out var mat))
            {
                ColorUtility.TryParseHtmlString("#" + hex, out Color color);
                mat = new Material(shader) { color = color };
                palette.Add(hex, mat);
            }
            part.GetComponent<Renderer>().sharedMaterial = mat;
            return part.transform;
        }

        public Neighborhood(Transform parent, District area)
        {
            data = area;
            root = parent;
            shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null ?
                Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
            var keep=Resources.Load<Material>("WalkLit");
            if (keep && UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null) shader=keep.shader;
            if (!shader) throw new System.InvalidOperationException("Missing scene shader");
            Shape(root,new Vector3(0,-.15f,-.5f),new Vector3(42,.3f,22),"90C67F",false,true);
            Shape(root,new Vector3(0,0,0),new Vector3(42,.016f,4),"78818A");
            Shape(root,new Vector3(0,0,-4),new Vector3(42,.02f,4),"F3DBC1");
            Shape(root,new Vector3(0,0,6),new Vector3(42,.02f,4),"F9DFA8");
            Shape(root,new Vector3(0,-.24f,26),new Vector3(110,.22f,32),"5BBCBC");
            for (int i=-3;i<=3;i++)
                Shape(root,new Vector3(area.marketX,.016f,i*.55f),new Vector3(2.7f,.01f,.31f),"FFF8E0");
            Decorate();
            Building(area.homeX,false);
            Building(area.marketX,true);
            for (int i=-4;i<=4;i++)
            {
                float x = 4.5f*i;
                Shape(root,new Vector3(x,1.4f,9.55f),new Vector3(.25f,2.8f,.25f),"976040",false,true);
                for (int j=-1;j<=1;j++)
                    Shape(root,new Vector3(x+j*.84f,3.3f-.46f*Mathf.Abs(j),9.55f),
                        Vector3.one*2.6f,i%2==0?"FFAEC4":"68AE78",true);
            }
            Stops.Add(Place.Home,new Vector3(area.homeX,0,-5));
            Stops.Add(Place.Market,new Vector3(area.marketX,0,-5));
            Stops.Add(Place.Lake,new Vector3(area.parkX,0,7.7f));
            Shape(root,new Vector3(area.parkX,.46f,8.42f),new Vector3(2,.12f,.48f),"A16C4E",false,true);
            Player = Actor("Traveler",0);
            neighbor = Actor("Miwa",3);
            neighbor.position = new Vector3(-6,0,5);
            sun = new GameObject("Daylight").AddComponent<Light>();
            sun.transform.SetParent(root);
            BuildExtras();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48,-35,0);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength=.58f;
            sun.color=new Color(1,.95f,.84f);
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=22;
            RenderSettings.fogEndDistance=89;
            RenderSettings.fogColor=new Color(.75f,.88f,.94f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.75f,.76f,.81f);
        }

        void Building(float x, bool market)
        {
            Shape(root,new Vector3(x,3,-9),new Vector3(7,6,6),market?"F3B686":"FFE8CA",false,true);
            Shape(root,new Vector3(x,6,-9),new Vector3(7.5f,.45f,6.5f),"557581");
            Shape(root,new Vector3(x,1.2f,-5.96f),new Vector3(1.45f,2.4f,.12f),"5A7776");
            for (int i=-2;i<=2;i++)
                Shape(root,new Vector3(x+i*1.32f,4.3f,-5.96f),new Vector3(.95f,1.45f,.12f),"76B7C7");
            for (int i=-5;i<=5;i++)
                Shape(root,new Vector3(x+i*.62f,2.75f,-5.47f),new Vector3(.62f,.25f,1.1f),
                    i%2==0?"FFF7D9":market?"EB7052":"67B396");
            for(int side=-1;side<=1;side+=2)
            {
                float cx=x+side*2.05f;
                Shape(root,new Vector3(cx,1.44f,-5.94f),new Vector3(2.1f,1.6f,.1f),"42848C");
                Shape(root,new Vector3(cx,1.44f,-5.87f),new Vector3(.08f,1.6f,.08f),"FFF2CF");
                Shape(root,new Vector3(cx,.63f,-5.84f),new Vector3(2.23f,.1f,.26f),"FFF2CF");
                Shape(root,new Vector3(cx,.27f,-5.49f),new Vector3(1.9f,.49f,.56f),"AA714B",false,true);
                for(int f=0;f<8;f++)
                    Shape(root,new Vector3(cx-.8f+f*.23f,.59f,-5.48f),Vector3.one*.28f,market?"FFAA36":f%2==0?"F99182":"73B36E",true);
            }
            Shape(root,new Vector3(x,3.14f,-5.85f),new Vector3(6.9f,.16f,.3f),"FFF1CA");
            if (!market) return;
            for (int i=0;i<6;i++)
                Shape(root,new Vector3(x-2.8f+i*.34f,.33f,-5.42f),Vector3.one*.42f,"F59431",true);
        }

        public void Dispose()
        {
            foreach(var mesh in meshes)Object.Destroy(mesh);
            foreach (var mat in palette.Values) Object.Destroy(mat);
        }
    }
}
