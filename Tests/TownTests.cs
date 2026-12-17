using Harbor;
using System;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Threading;
class TownTests{
 static int count;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);count++;Console.WriteLine("OK "+label);}
 static Simulation New(Record record){return new Simulation(record,(x,z)=>x>=0,new int[]{39,469,6,301,33,152,57,-228});}
 public static void Main(){
    var r=new Record();var sim=New(r);
    var rich=new Profile{cash=Simulation.Price,pension=650,pay=789};
    var p=sim.Join("owner",rich);
    var q=sim.Join("guest",new Profile());
    Check(r.Valid(),"new world");
    Check(sim.Join("guest",rich)==null,"duplicate session");
    sim.Move(q,new Intent{dz=-1},.1f);
    sim.Act(p,"buy",1);sim.Act(q,"rent",1);
    Check(p.owns&&p.money==0&&q.money==300000&&q.flat==0,"one buyer only");
    sim.Act(q,"rent",2);Check(q.money==232000&&q.until==30,"rent");
    sim.Act(p,"inside");Check(p.zone==1,"interior");
    sim.Act(p,"decor");sim.Act(p,"back");Check(p.zone==0&&p.decor==1,"decor persists");
    sim.Act(p,"sleep");Check(sim.T.day==1&&p.ready,"wait for guest");
    sim.Act(q,"sleep");Check(sim.T.day==2&&p.money==650&&q.money==236000,"unanimous rest and pension");
    p.x=3;p.z=-4;sim.Act(p,"fruit");Check(p.fruit==1&&p.money==330,"fruit");
    sim.Act(p,"job");sim.Act(p,"deliver");Check(p.delivery&&p.money==330,"delivery needs destination");
    p.x=11;p.z=7;sim.Act(p,"deliver");sim.Act(p,"deliver");Check(!p.delivery&&p.money==1119,"one payout");
    p.x=3;p.z=-4;sim.Act(p,"job");Check(!p.delivery,"job cap");
    p.x=-6;p.z=5;sim.Act(p,"talk");sim.Act(p,"talk");Check(p.fruit==1&&p.friend==1,"talk without gift");
    sim.Act(p,"gift");Check(p.fruit==0&&p.friend==3,"gift");
    sim.Act(p,"park");Check(p.zone==2&&p.z==1369,"real park arrival");
    for(int i=0;i<4;i++){p.x=sim.stops[2*i];p.z=sim.stops[2*i+1]+900;sim.Act(p,"stamp");}
    Check(p.stamps==15,"park stamps");sim.Act(p,"back");
    q.online=false;sim.Tick(1440);Check(q.until==31&&q.money==236000,"absent player freeze");
    Check(sim.Join("guest",rich)==q&&q.money==236000,"return restores resident");
    for(int i=0;i<29;i++)sim.Tick(1440);
    Check(q.flat==0&&p.flat==1&&p.owns,"rental expiry and ownership");
    var reload=New(r);Check(reload.T.Count==0&&reload.Join("owner",rich)==p&&p.stamps==15,"resume saved record");
    for(int i=0;i<9;i++)reload.Join("v"+i,rich);
    Check(reload.T.Count==10&&reload.Join("extra",rich)==null,"max ten");
    reload.T.Find(3).online=false;Check(reload.Join("extra",rich)!=null&&reload.T.Count==10,"vacancy");
    var other=New(new Record());Check(other.Join("owner",rich).flat==0,"world isolation");
    float before=p.x;reload.Move(p,new Intent{dx=float.NaN},.1f);Check(p.x==before,"invalid input");
    Check(!Simulation.Street(-9,-8)&&Simulation.Street(3,3),"walls and crossing");
    Check(LocalNet.Private(IPAddress.Loopback)&&!LocalNet.Private(IPAddress.Parse("8.8.8.8")),"LAN address policy");
    var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
    var clients=new List<Wire>();var hosts=new List<Wire>();
    for(int i=0;i<9;i++){
        var sock=new TcpClient();sock.Connect((IPEndPoint)listener.LocalEndpoint);
        var c=new Wire(sock);var h=new Wire(listener.AcceptTcpClient());
        clients.Add(c);hosts.Add(h);c.Send("你好"+i);c.Send("move");h.Send("world");
    }
    for(int i=0;i<9;i++){
        string a="",b="";
        for(int k=0;k<200&&(b==""||!a.EndsWith("move"));k++){
            hosts[i].Read(s=>a+=s);clients[i].Read(s=>b+=s);Thread.Sleep(1);
        }
        Check(a=="你好"+i+"move"&&b=="world","loopback guest "+(i+1));
        hosts[i].Dispose();clients[i].Dispose();
    }
    listener.Stop();Console.WriteLine(count+" tests passed");
 }
}
