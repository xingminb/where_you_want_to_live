using System.Collections.Generic;
using UnityEngine;
namespace Harbor
{
    public sealed partial class Neighborhood
    {
        readonly List<Transform> ripples=new List<Transform>();
        readonly List<Transform> leaves=new List<Transform>();
        readonly List<KeyValuePair<Transform,Vector3>> leavesCanopy=new List<KeyValuePair<Transform,Vector3>>();
        float windTime;
        Transform Leg(Transform parent,int side)
        {
            var hip=new GameObject("Hip").transform;
            hip.SetParent(parent,false);
            hip.localPosition=new Vector3(.135f*side,.55f,0);
            Shape(hip,new Vector3(0,-.225f,0),new Vector3(.225f,.51f,.22f),"34536C",true);
            Shape(hip,new Vector3(0,-.452f,.045f),new Vector3(.23f,.19f,.34f),"FAE7C5",true);
            return hip;
        }
        Transform Box(float x,float y,float z,float w,float h,float d,string tint,bool solid=false)
            =>Shape(root,new Vector3(x,y,z),new Vector3(w,h,d),tint,false,solid);
        void Decorate()
        {
            var rng=new System.Random(336);
            // Across the water: layered hills, apartment silhouettes and an arched footbridge.
            for(int i=-6;i<=6;i++)
            {
                float x=i*10;
                Shape(root,new Vector3(x,0,54+rng.Next(12)),new Vector3(29,14+rng.Next(14),22),"79A997",true);
                float h=3+rng.Next(10);
                Box(x,h/2,43,5,h,6,i%2==0?"F6DABC":"BCD4D7");
                for(int j=1;j<h;j+=2) Box(x,j,39.95f,4,.62f,.12f,"779CAA");
                for(int j=-1;j<=1;j++) Shape(root,new Vector3(x+j*3,15+rng.Next(2),38),new Vector3(8,3,5),"FFF7E5",true);
            }
            Box(0,-.5f,45,140,1,14,"80B879");
            for(int i=-8;i<=8;i++)
            {
                float x=-5+i*1.2f,y=.42f+1.25f*(1-i*i/64f);
                Box(x,y,23,1.23f,.25f,2,"C97352");
                Box(x,y+.54f,22,.09f,1.1f,.09f,"9E4937");
                Box(x,y+1,22,1.23f,.1f,.12f,"D96048");
                if(i%2==0) Box(x,(y-.3f)/2,23,.36f,y+.3f,1.7f,"795E51");
            }
            for(int i=0;i<68;i++)
                ripples.Add(Box(rng.Next(-29,30),-.118f,rng.Next(11,37),.5f+i%6*.44f,.012f,.09f,i%2==0?"A5E3D6":"86CDCB"));
            for(int i=-9;i<=9;i++)
            {
                float x=i*2.2f;
                bool crossing=Mathf.Abs(x-data.marketX)<2.2f;
                if(Mathf.Abs(x-data.marketX)>2) Box(x,.02f,0,1.2f,.012f,.09f,"FFEEC9");
                Box(x,.04f,10,2.2f,.12f,.36f,"EBCEA9");
                Box(x,.48f,9.96f,.1f,.96f,.1f,"547171");
                Box(x,.89f,9.96f,2.21f,.09f,.09f,"658285");
                if(crossing) continue;
                if(i%3==0)
                {
                    Box(x,1.42f,3,.1f,2.84f,.1f,"365859",true);
                    Box(x,2.9f,3,.39f,.48f,.39f,"FFE8AA");
                    Box(x,3.18f,3,.55f,.1f,.55f,"365859");
                }
                else
                {
                    Shape(root,new Vector3(x,.38f,3),new Vector3(1.4f,.86f,1),"64AD69",true,true);
                    for(int j=-1;j<=1;j++)
                        Shape(root,new Vector3(x+j*.31f,.72f,2.85f),Vector3.one*.22f,j==0?"FFCF61":"F98893",true);
                }
            }
            // Leave a walkable gap at the crossing.
            foreach(float side in new[]{-1f,1f})
            {
                Box(data.parkX+side*.78f,.23f,8.42f,.13f,.46f,.43f,"465C60");
                Box(data.parkX+side*.78f,.78f,8.66f,.1f,.64f,.12f,"465C60");
                Box(side*20.7f,.35f,0,.4f,.7f,21,"6DA172");
                for(int i=0;i<6;i++)
                {
                    float h=4+rng.Next(7);
                    Box(side*(22+i*1.2f),h/2,-12+i*4,5,h,3.8f,i%2==0?"F9C599":"F4DEBA");
                }
            }
            Box(data.parkX,.92f,8.68f,2,.27f,.1f,"AE7249");
            for(int i=0;i<32;i++)
                leaves.Add(Shape(root,new Vector3(0,0,0),new Vector3(.105f,.025f,.07f),i%2==0?"FFDBDE":"FFACB8",true));
            for(int i=-3;i<=3;i++)
            {
                float x=i*7;
                Box(x,3.5f,-16,6.8f,7,6,"F0CFAD");
                Box(x,7,-16,7,.45f,6.5f,"587580");
                for(int j=1;j<7;j+=2) Box(x,j,-12.95f,5.8f,.86f,.15f,"6297A5");
            }
        }
        public void Breeze()
        {
            windTime+=Time.deltaTime;
            foreach(var entry in leavesCanopy)
                entry.Key.localPosition=entry.Value+Vector3.right*(.075f*Mathf.Sin(1.7f*windTime+.3f*entry.Value.x));
            for(int i=0;i<ripples.Count;i++)
            {
                var p=ripples[i].localScale;
                p.x=(.5f+i%6*.44f)*(.72f+.28f*Mathf.Sin(windTime*1.6f+i));
                ripples[i].localScale=p;
            }
            for(int i=0;i<leaves.Count;i++)
            {
                float t=Mathf.Repeat(windTime*.16f+i*.137f,1);
                leaves[i].localPosition=new Vector3((i%4*9-13.5f)+Mathf.Sin(i+7*t)+t*2,
                    3.8f*(1-t),9.3f-t*(2+i%5));
                leaves[i].localRotation=Quaternion.Euler(720*t,450*t,i*23);
            }
        }
    }
}
