using System;
using System.Collections.Generic;
namespace Harbor
{
    [Serializable] public class Profile {
        public string name="小晴";
        public int age=62,cash=300000,pension=4000,pay=6500,look=0;
        public bool Valid() => !string.IsNullOrWhiteSpace(name)&&name.Length<=12&&age>=50&&age<=95&&cash>=0&&cash<=999999999&&pension>=0&&pension<=999999&&pay>=0&&pay<=999999&&look>=0&&look<3;
    }
    [Serializable] public class Citizen {
        public Profile bio;
        public int id,flat,until,fruit,lastJob,lastTalk,lastGift,friend,stamps,zone,decor;
        public long money;
        public float x=-9,z=-3,yaw=60;
        public bool owns,online,ready,delivery;
        public string note="";
        public int noteId;
        public void Tell(string text){note=text; noteId++;}
    }
    [Serializable] public class Town {
        public int day=1,minute=480,version=10;
        public string world;
        public List<Citizen> people=new List<Citizen>();
        public int Count {get {int n=0;foreach(var p in people) if(p.online)n++;return n;}}
        public Citizen Find(int id)=>people.Find(p=>p.id==id);
        public Citizen Occupant(int flat)=>people.Find(p=>p.flat==flat);
        public int Weather=>((day-1)*7+(day-1)/4)%5;
        public int Season=>((day-1)/30)%4;
        // A single clock determines the location on every machine, including during a trip.
        static readonly int[] times={0,350,360,370,576,587,595,600,944,948,956,960,1440};
        static readonly float[] east={7,7,0,-6,-6,3,3,6,6,3,3,7,7};
        static readonly float[] north={6,6,5,5,5,5,-3,-3,-3,-3,6,6,6};
        float Position(float[] a){
            for(int i=1;i<times.Length;i++)if(minute<=times[i])
                return a[i-1]+(a[i]-a[i-1])*(minute-times[i-1])/(times[i]-times[i-1]);
            return a[0];
        }
        public float NpcX=>Position(east);
        public float NpcZ=>Position(north);
    }
    [Serializable] public class Record {
        public Town town=new Town();
        public List<string> keys=new List<string>();
        public bool Valid(){
            if(town==null||town.version!=10||town.people==null||keys==null||town.people.Count!=keys.Count||keys.Count==0||town.day<1||town.minute<0||town.minute>=1440)return false;
            var flats=new HashSet<int>();
            for(int i=0;i<keys.Count;i++){
                var p=town.people[i];
                if(p==null||p.id!=i+1||p.bio==null||!p.bio.Valid()||p.money<0||p.flat<0||p.flat>12||p.zone<0||p.zone>2||!(Math.Abs(p.x)<500&&Math.Abs(p.z)<1600)||string.IsNullOrEmpty(keys[i])||(p.flat>0&&!flats.Add(p.flat)))return false;
            }
            return true;
        }
    }
    [Serializable] public class Intent {
        public string action;
        public int number;
        public float dx,dz;
        public bool run;
    }
    public sealed class Simulation {
        public readonly Record file;
        public Town T=>file.town;
        readonly Func<float,float,bool> path;
        public readonly int[] stops;
        public const int Rent=68000,Price=12800000;
        public Simulation(Record r,Func<float,float,bool> allowed,int[] sites){
            file=r; path=allowed; stops=sites;
            foreach(var p in T.people){p.online=false;p.ready=false;}
        }
        public Citizen Join(string key,Profile profile){
            if(T.Count>=10||string.IsNullOrEmpty(key)||key.Length>80)return null;
            int i=file.keys.IndexOf(key);
            Citizen p;
            if(i<0){
                if(profile==null||!profile.Valid()||file.keys.Count>=256)return null;
                p=new Citizen{bio=profile,money=profile.cash,id=file.keys.Count+1,x=-9+(T.Count%5)*1.04f,z=-3+(T.Count/5)*1.2f};
                T.people.Add(p); file.keys.Add(key);
            }else p=T.people[i];
            if(p.online)return null;
            p.online=true;p.ready=false;p.Tell("欢迎回到湖畔 · M 打开生活手册");
            return p;
        }
        public static bool Near(Citizen p,float x,float z,float r=2.25f)=> (x-p.x)*(x-p.x)+(z-p.z)*(z-p.z)<=r*r;
        public static string Nearby(Town t,Citizen p,int[] sites){
            if(p.zone==1)return "room";
            if(p.zone==2){
                for(int i=0;i<4;i++)if(Near(p,sites[i*2],sites[2*i+1]+900,5))return "stamp";
                return "walk";
            }
            if(Near(p,t.NpcX,t.NpcZ,1.65f))return "friend";
            if(Near(p,-9,-5))return "home";
            if(Near(p,3,-5))return "shop";
            if(Near(p,11,7.7f))return "bench";
            if(Near(p,-15,6))return "gate";
            return "";
        }
        public static bool Street(float x,float z){
            if(Math.Abs(x)>18.9f||z>8.9f||z< -9.9f)return false;
            float side=Math.Min(Math.Abs(x+9),Math.Abs(x-3));
            if(side<3.81f&&z< -5.68f)return false;
            if(side>.78f&&side<3.31f&&z< -4.90f)return false;
            if(Math.Abs(x-11)<1.32f&&Math.Abs(z-8.42f)<.55f)return false;
            int j=(int)Math.Round(x/2.2f);
            float a=j*2.2f;
            if(Math.Abs(a-3)>=2.2f&&Math.Abs(x-a)<(j%3==0?.4f:1f)&&Math.Abs(z-3)<.8f)return false;
            return true;
        }
        bool Allowed(Citizen p,float x,float z){
            if(p.zone==2)return path(x,z-900);
            if(p.zone==1)return Math.Abs(x-100)<4.6f&&Math.Abs(z)<3.6f&&!(x<98&&z>1)&&!(x>102&&z>1);
            return Street(x,z);
        }
        public void Move(Citizen p,Intent input,float dt){
            if(p==null||!p.online||input==null||p.ready)return;
            float x=input.dx,z=input.dz;
            if(!(Math.Abs(x)<=1.01f&&Math.Abs(z)<=1.01f)||x*x+z*z<.001f)return;
            float d=(input.run?4.8f:2.1f)*Math.Min(.1f,Math.Max(0,dt))/(float)Math.Max(1,Math.Sqrt(x*x+z*z));
            if(Allowed(p,p.x+x*d,p.z))p.x+=x*d;
            if(Allowed(p,p.x,p.z+z*d))p.z+=z*d;
            p.yaw=(float)(Math.Atan2(x,z)*180/Math.PI);
        }
        public void Tick(int minutes){
            if(minutes<0||minutes>1440)throw new ArgumentException();
            T.minute+=minutes;
            if(T.minute>=1440){T.minute-=1440;Dawn();}
        }
        void Dawn(){
            T.day++;
            foreach(var p in T.people){
                p.ready=false;
                if(!p.online){if(!p.owns&&p.flat!=0)p.until++;continue;}
                p.money+=p.bio.pension;
                bool expired=!p.owns&&p.flat>0&&T.day>p.until;
                if(expired){p.flat=0;if(p.zone==1)StreetReturn(p);}
                p.Tell("第 "+T.day+" 天 · 退休金 +¥"+p.bio.pension.ToString("N0")+(expired?" · 租期结束":""));
            }
        }
        static void StreetReturn(Citizen p){p.x=p.zone==2?-15:-9;p.z=p.zone==2?6:-3;p.zone=0;}
        public void Act(Citizen p,string a,int n=0){
            if(p==null||!p.online)return;
            var at=Nearby(T,p,stops);
            if(a=="sleep"){
                p.ready=!p.ready;
                foreach(var c in T.people)if(c.online&&!c.ready){p.Tell(p.ready?"等待大家休息 · 可取消":"已取消休息");return;}
                T.minute=480;Dawn();return;
            }
            if(p.ready)return;
            if(a=="back"&&p.zone!=0){StreetReturn(p);return;}
            if(a=="park"&&p.zone==0){p.zone=2;p.x=stops[0];p.z=900+stops[1];p.yaw=180;p.Tell("沿步道寻找四座印章台 · M 查看路线");return;}
            if(a=="stamp"&&at=="stamp"){
                for(int i=0;i<4;i++)if(Near(p,stops[i*2],900+stops[i*2+1],5)){
                    p.stamps|=1<<i;p.Tell(p.stamps==15?"四枚印章集齐 · 解锁纪念花束":"已收集此处印章");return;
                }
            }
            if(a=="inside"&&p.zone==0&&p.flat>0){p.zone=1;p.x=100;p.z=-2;p.yaw=0;return;}
            if(a=="decor"&&p.zone==1){p.decor=(p.decor+1)%3;return;}
            if(at=="home"&&(a=="buy"||a=="rent")&&n>=1&&n<=12){
                if(p.flat!=0){p.Tell("已有住所");return;}
                if(T.Occupant(n)!=null){p.Tell("房源已被选走，请换一间");return;}
                int cost=a=="buy"?Price:Rent;
                if(p.money<cost){p.Tell("还差 ¥"+(cost-p.money).ToString("N0"));return;}
                p.money-=cost;p.flat=n;p.owns=a=="buy";p.until=p.owns?0:T.day+29;
                p.Tell("欢迎入住 · "+n+" 号公寓");return;
            }
            if(at=="shop"&&a=="fruit"){
                if(p.money<320||p.fruit>=99){p.Tell("余额不足或背包已满");return;}
                p.fruit++;p.money-=320;p.Tell("蜜柑 +1 · ¥320");return;
            }
            if(at=="shop"&&a=="job"){
                if(p.lastJob==T.day||p.delivery){p.Tell("今日已接过配送");return;}
                p.delivery=true;p.Tell("将店里的水果送到湖边长椅");return;
            }
            if(at=="bench"&&a=="deliver"&&p.delivery){
                p.delivery=false;p.lastJob=T.day;p.money+=p.bio.pay;p.Tell("配送完成 · +¥"+p.bio.pay.ToString("N0"));return;
            }
            if(at=="bench"&&a=="sit"&&T.Count==1){Tick(30);p.Tell("听了半小时的湖风");return;}
            if(at=="friend"&&a=="talk"){
                if(p.lastTalk!=T.day){p.friend++;p.lastTalk=T.day;}
                p.Tell(p.friend<3?"美和 · 去公园的路在西边。":p.friend<7?"美和 · 明天也一起散步吧！":"美和 · 老朋友，等你好久啦。");return;
            }
            if(at=="friend"&&a=="gift"&&p.fruit>0&&p.lastGift!=T.day){
                p.lastGift=T.day;p.fruit--;p.friend+=2;p.Tell("美和收下蜜柑 · 好感 +2");return;
            }
            p.Tell("现在无法执行，请检查位置或今日进度");
        }
    }
}
