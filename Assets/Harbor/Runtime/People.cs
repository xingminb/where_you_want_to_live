using UnityEngine;
using System.Collections.Generic;
namespace Harbor {
    public sealed partial class Neighborhood {
        sealed class Rig {
            public Transform body,head,armA,armB,legA,legB,eyes;
            public float stride;
            public int style;
        }
        readonly Dictionary<Transform,Rig> rigs=new Dictionary<Transform,Rig>();
        readonly Dictionary<int,Transform> friends=new Dictionary<int,Transform>();
        static readonly string[] coats={"DD693C","346879","BB5976","568470"};
        static readonly string[] hairs={"604536","CEC4B2","413339","463532"};
        Transform Joint(Transform parent,string title,Vector3 pos){
            var t=new GameObject(title).transform;t.SetParent(parent,false);t.localPosition=pos;return t;
        }
        Transform Actor(string label,int style){
            var t=Joint(root,label,Vector3.zero);Dress(t,style);return t;
        }
        void Dress(Transform t,int style){
            if(rigs.TryGetValue(t,out var old)){
                if(style==old.style)return;
                old.body.gameObject.SetActive(false);Object.Destroy(old.body.gameObject);
            }
            var r=new Rig{style=style};
            rigs[t]=r;
            string coat=coats[style],hair=hairs[style],skin="F3B78B",cream="FFF0D2";
            var torso=r.body=Joint(t,"Outfit",Vector3.zero);
            r.legA=Leg(torso,-1);r.legB=Leg(torso,1);
            Shape(torso,new Vector3(0,.799f,0),new Vector3(.58f,.675f,.456f),coat,true);
            Shape(torso,new Vector3(0,1.064f,0),new Vector3(.554f,.16f,.465f),cream,true);
            Shape(torso,new Vector3(0,.835f,.224f),new Vector3(.023f,.39f,.017f),cream);
            Shape(torso,new Vector3(0,.817f,-.247f),new Vector3(.49f,.51f,.24f),"30665E",true);
            Shape(torso,new Vector3(0,.75f,-.344f),new Vector3(.35f,.235f,.105f),"70AD85",true);
            Shape(torso,new Vector3(0,.82f,-.399f),Vector3.one*.055f,"FDC376",true);
            var h=r.head=Joint(torso,"Head",new Vector3(0,1.358f,0));
            r.eyes=Joint(h,"Eyes",new Vector3(0,0,.328f));
            Shape(h,Vector3.zero,new Vector3(.79f,.734f,.73f),skin,true);
            Shape(h,new Vector3(0,.096f,-.093f),new Vector3(.842f,.722f,.729f),hair,true);
            for(int i=-1;i<=1;i+=2){
                var a=Joint(torso,"Sleeve",new Vector3(.289f*i,.997f,0));
                if(i<0)r.armA=a;else r.armB=a;
                Shape(a,new Vector3(0,-.174f,0),new Vector3(.172f,.445f,.195f),coat,true);
                Shape(a,new Vector3(0,-.346f,0),new Vector3(.15f,.091f,.171f),cream,true);
                Shape(a,new Vector3(0,-.42f,.018f),new Vector3(.135f,.158f,.148f),skin,true);
                Shape(h,new Vector3(.385f*i,-.024f,-.02f),new Vector3(.095f,.156f,.105f),skin,true);
                Shape(h,new Vector3(.233f*i,-.08f,.29f),new Vector3(.106f,.05f,.033f),"EB8D78",true);
                Shape(r.eyes,new Vector3(.145f*i,0,.013f),new Vector3(.06f,.086f,.034f),"342932",true);
                Shape(r.eyes,new Vector3(.145f*i-.008f,.018f,.03f),Vector3.one*.018f,"FFFFFF",true);
                Shape(h,new Vector3(.145f*i,.091f,.323f),new Vector3(.102f,.024f,.027f),hair,true);
                Shape(h,new Vector3(.035f*i,-.124f,.344f),new Vector3(.082f,.018f,.019f),"8F4434",true).localRotation=Quaternion.Euler(0,0,17*i);
                Shape(h,new Vector3(.326f*i,.129f,.107f),new Vector3(.152f,.34f,.256f),hair,true);
            }
            for(int j=-2;j<=2;j++)Shape(h,new Vector3(j*.111f,.226f+j*.013f,.225f-.02f*j*j),
                new Vector3(.208f,.2f,.204f),hair,true);
            if(style==0||style==3){
                Shape(h,new Vector3(0,.324f,-.025f),new Vector3(1.035f,.075f,1),cream,true);
                Shape(h,new Vector3(0,.42f,-.025f),new Vector3(.752f,.3f,.72f),"F9CD80",true);
                Shape(h,new Vector3(0,.38f,-.025f),new Vector3(.779f,.108f,.748f),coat,true);
            }else if(style==1){
                Shape(h,new Vector3(0,.33f,-.065f),new Vector3(.867f,.368f,.825f),"234D69",true);
                Shape(h,new Vector3(0,.253f,-.008f),new Vector3(.894f,.16f,.844f),"4B8395",true);
            }else{
                Shape(h,new Vector3(0,.4f,-.25f),Vector3.one*.396f,hair,true);
                Shape(h,new Vector3(.168f,.38f,-.175f),Vector3.one*.155f,"F6AD7B",true);
            }
        }
        void Pose(Transform t,float speed){
            var r=rigs[t];r.stride+=Time.deltaTime*speed*3.2f;
            float amount=Mathf.Clamp01(speed*.45f);
            float swing=Mathf.Sin(r.stride)*Mathf.Min(38,speed*12);
            r.legA.localRotation=Quaternion.Euler(swing,0,0);
            r.legB.localRotation=Quaternion.Euler(-swing,0,0);
            r.armA.localRotation=Quaternion.Euler(-swing*.86f,0,-8);
            r.armB.localRotation=Quaternion.Euler(swing*.86f,0,8);
            r.body.localPosition=Vector3.up*(.011f+.01f*Mathf.Sin(windTime*2.4f)+.029f*amount*Mathf.Abs(Mathf.Sin(r.stride)));
            r.head.localRotation=Quaternion.Euler(0,Mathf.Sin(windTime)*4*(1-amount),Mathf.Sin(r.stride)*amount*3);
            r.eyes.localScale=new Vector3(1,Mathf.Repeat(windTime+t.position.x*.03f,4)<.105f?.09f:1,1);
        }
        public void Preview(int look){
            Dress(Player,look);Player.position=new Vector3(-8,0,-3);Player.rotation=Quaternion.Euler(0,18+Mathf.Sin(windTime*.7f)*12,0);Pose(Player,0);
        }
        void PlaceActor(Transform t,Citizen p,bool snap){
            Dress(t,p.bio.look);
            Vector3 pos=new Vector3(p.x,0,p.z);
            float delta=Vector3.Distance(pos,t.position);
            if(delta>3||snap)t.position=pos;
            else t.position=Vector3.Lerp(t.position,pos,1-Mathf.Exp(-24*Time.deltaTime));
            t.rotation=Quaternion.Slerp(t.rotation,Quaternion.Euler(0,p.yaw,0),1-Mathf.Exp(-16*Time.deltaTime));
            Pose(t,snap?0:Mathf.Min(5,delta*19));
        }
        public void Show(Town town,Citizen me,bool snap){
            PlaceActor(Player,me,snap);
            var destination=new Vector3(town.NpcX,0,town.NpcZ);
            Vector3 travel=destination-neighbor.position;
            bool walking=!snap&&travel.magnitude>.01f&&travel.magnitude<4;
            if(walking)neighbor.forward=travel.normalized;
            neighbor.position=walking?Vector3.MoveTowards(neighbor.position,destination,Time.deltaTime*1.75f):destination;
            var toward=Player.position-neighbor.position;
            if(!walking&&toward.sqrMagnitude>.01f&&toward.sqrMagnitude<18)neighbor.forward=toward;
            Pose(neighbor,walking?1.75f:0);
            foreach(var pair in friends)pair.Value.gameObject.SetActive(false);
            foreach(var p in town.people)if(p.id!=me.id&&p.online&&p.zone==me.zone&&p.zone!=1){
                if(!friends.TryGetValue(p.id,out var t))friends[p.id]=t=Actor("Visitor",p.bio.look);
                t.gameObject.SetActive(true);PlaceActor(t,p,false);
            }
            Climate(town,me);
        }
    }
}
