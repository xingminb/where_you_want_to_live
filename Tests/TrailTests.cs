using System;
using Harbor;
using System.IO;
class TrailTests{
 static void Main(string[] args){
    string data=File.ReadAllText(args[0]);
    string k="\"walk\":\"";int from=data.IndexOf(k)+k.Length;
    var mask=Convert.FromBase64String(data.Substring(from,data.IndexOf('"',from)-from));
    var route=new Trail();
    var goals=new[]{Trail.Index(39,469),Trail.Index(6,301),Trail.Index(33,152),Trail.Index(57,-228)};
    for(int i=1;i<goals.Length;i++){
        route.Target(goals[i],(x,z)=>{int n=Trail.Index(x,z);return n>=0&&(mask[n>>3]&(1<<(n&7)))!=0;});
        int point=goals[i-1],length=0;
        while(point!=route.goal&&length<5000){
            point=route.Next(point);if(point<0)throw new Exception("disconnected");length++;
        }
        if(length>=5000)throw new Exception("loop");
        Console.WriteLine("route "+i+": "+length+" cells");
    }
 }
}
