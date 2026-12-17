using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using UnityEngine;
namespace Harbor {
    [Serializable] public class Packet {
        public string key,code,error;
        public Profile profile;
        public Intent intent;
        public Town state;
        public int id;
        public int occupied;
    }
    public sealed class Room : IDisposable {
        public Simulation sim;
        public Town State {get;private set;}
        public Citizen Me=>State?.Find(myId);
        public bool Guest=>sim==null;
        public string code="",error="",address="";
        public bool Hosting=>server!=null;
        int myId,occupied;
        public bool Taken(int flat)=>Guest?(occupied&(1<<flat))!=0:State.Occupant(flat)!=null;
        bool previousBackground=Application.runInBackground;
        TcpListener server;
        TcpClient connecting;
        IAsyncResult pending;
        Wire host;
        List<Wire> visitors=new List<Wire>();
        Packet hello;
        string path;
        float tick,timeOut,nextSend,saveAt;
        public string diskError="";
        public static string PathAt(bool lan,int slot)=>Path.Combine(Application.persistentDataPath,"Fukuoka10",(lan?"Room":"Solo")+slot+".json");
        public static bool Has(string file)=>File.Exists(file)||File.Exists(file+".bak");
        public static Record Restore(string file){
            foreach(string f in new[]{file,file+".bak"})try{
                if(!File.Exists(f))continue;
                var r=JsonUtility.FromJson<Record>(File.ReadAllText(f));
                if(r!=null&&r.Valid())return r;
            }catch(Exception){}
            throw new IOException("存档无法读取，请保留原文件");
        }
        public void Open(bool lan,int slot,Profile profile,ParkData park){
            path=PathAt(lan,slot);
            var r=Has(path)?Restore(path):new Record();
            if(r.keys.Count==0)r.town.world=Guid.NewGuid().ToString("N");
            sim=new Simulation(r,park.Walkable,park.stops);
            State=sim.T;
            var lead=sim.Join("owner",profile);
            if(lead==null)throw new InvalidOperationException("无法建立角色");
            myId=lead.id;
            if(lan){
                code=UnityEngine.Random.Range(100000,1000000).ToString();
                foreach(var ip in Dns.GetHostAddresses(Dns.GetHostName()))
                    if(LocalNet.Private(ip)&&!IPAddress.IsLoopback(ip))address+=ip+" ";
                if(address=="")address="127.0.0.1 (本机)";
                server=new TcpListener(IPAddress.Any,LocalNet.Port);
                server.Start(10);
                Application.runInBackground=true;
            }
            Save();
        }
        public void Connect(string ip,string pin,Profile profile){
            if(!IPAddress.TryParse(ip,out var dest)||!LocalNet.Private(dest)||pin.Length!=6)throw new ArgumentException("请填写局域网 IPv4 地址和六位房间码");
            string key=PlayerPrefs.GetString("FW10Identity","");
            if(key==""){key=Guid.NewGuid().ToString("N");PlayerPrefs.SetString("FW10Identity",key);PlayerPrefs.Save();}
            hello=new Packet{key=key,code=pin,profile=profile};
            connecting=new TcpClient(AddressFamily.InterNetwork);
            pending=connecting.BeginConnect(dest,LocalNet.Port,null,null);
            timeOut=Time.realtimeSinceStartup+10;
            Application.runInBackground=true;
        }
        public static void WriteRecord(string file,Record record){
            if(!record.Valid())throw new InvalidDataException();
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file+".tmp",JsonUtility.ToJson(record));
            if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");
            else File.Move(file+".tmp",file);
        }
        public bool Save(){
            if(Guest)return false;
            try{
                WriteRecord(path,sim.file);
                diskError="";saveAt=Time.realtimeSinceStartup+20;return true;
            }catch(Exception e){diskError="保存失败 · "+e.Message;saveAt=Time.realtimeSinceStartup+5;return false;}
        }
        public void Do(string action,int number=0){
            if(Guest)host?.Send(JsonUtility.ToJson(new Packet{intent=new Intent{action=action,number=number}}));
            else {sim.Act(Me,action,number);Save();}
        }
        void Incoming(Wire w,string line){
            if(line.Length>1500){w.Dispose();return;}
            var msg=JsonUtility.FromJson<Packet>(line);
            w.last=Time.realtimeSinceStartup;
            if(w.actor==null){
                if(msg.code!=code||msg.key==null||msg.key.Length!=32||msg.profile==null){
                    w.Send(JsonUtility.ToJson(new Packet{error="房间码错误或版本不符"}));w.Dispose();return;
                }
                w.actor=sim.Join("guest-"+msg.key,msg.profile);
                if(w.actor==null){w.Send(JsonUtility.ToJson(new Packet{error="房间已满、身份重复或角色无效"}));w.Dispose();return;}
                Save();
            }else if(msg.intent!=null){
                if(string.IsNullOrEmpty(msg.intent.action))w.control=msg.intent;
                else {sim.Act(w.actor,msg.intent.action,msg.intent.number);saveAt=Math.Min(saveAt,w.last+1);}
            }
        }
        public void Step(Intent input,float dt){
            float now=Time.realtimeSinceStartup;
            if(Guest){
                if(now>timeOut){error="连接超时，请检查房主地址与网络";return;}
                if(pending!=null){
                    if(!pending.IsCompleted)return;
                    connecting.EndConnect(pending);pending=null;host=new Wire(connecting);
                    host.Send(JsonUtility.ToJson(hello));
                }
                host.Read(line=>{
                    var m=JsonUtility.FromJson<Packet>(line);
                    if(!string.IsNullOrEmpty(m.error)){error=m.error;return;}
                    State=m.state;myId=m.id;occupied=m.occupied;timeOut=now+12;
                    if(Me==null)error="角色同步失败";
                });
                if(host.closed&&error=="")error="与房主的连接已结束";
                if(now>=nextSend&&Me!=null){host.Send(JsonUtility.ToJson(new Packet{intent=input}));nextSend=now+.045f;}
                return;
            }
            tick+=dt;
            while(tick>=1){tick-=1;sim.Tick(1);}
            sim.Move(Me,input,dt);
            if(Hosting){
                if(server.Pending()){
                    var c=server.AcceptTcpClient();
                    if(visitors.Count>=14||!LocalNet.Private(((IPEndPoint)c.Client.RemoteEndPoint).Address))c.Close();
                    else visitors.Add(new Wire(c){last=now});
                }
                foreach(var w in visitors){
                    w.Read(s=>Incoming(w,s));
                    if(now-w.last>10)w.Dispose();
                    if(w.closed||w.actor==null)continue;
                    if(now-w.last<.3f)sim.Move(w.actor,w.control,dt);
                }
                visitors.RemoveAll(w=>w.closed);
                if(now>=nextSend){
                    var snapshot=new Town{day=State.day,minute=State.minute,world=State.world,people=State.people.FindAll(p=>p.online)};
                    int occupiedNow=0;foreach(var c in State.people)if(c.flat>0)occupiedNow|=1<<c.flat;
                    foreach(var w in visitors)if(w.actor!=null)w.Send(JsonUtility.ToJson(new Packet{state=snapshot,id=w.actor.id,occupied=occupiedNow}));
                    nextSend=now+.05f;
                }
            }
            if(now>=saveAt)Save();
        }
        public void Dispose(){
            foreach(var w in visitors){if(w.actor!=null)w.Send(JsonUtility.ToJson(new Packet{error="房主已关闭房间"}));w.Dispose();}
            Application.runInBackground=previousBackground;
            server?.Stop();host?.Dispose();connecting?.Close();
        }
    }
}
