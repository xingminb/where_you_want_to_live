using System;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;
namespace Harbor {
    // Transport for small trusted LAN rooms. A frame ends with LF. No object deserialization here.
    public sealed class Wire : IDisposable {
        public readonly TcpClient tcp;
        readonly byte[] buffer=new byte[65536];
        int end;
        public bool closed;
        public Citizen actor;
        public Intent control;
        public float last;
        public Wire(TcpClient client){tcp=client;tcp.NoDelay=true;tcp.SendTimeout=250;}
        public void Send(string frame){
            if(closed)return;
            try{
                byte[] bytes=Encoding.UTF8.GetBytes(frame+"\n");
                if(bytes.Length>buffer.Length)throw new ArgumentException();
                tcp.GetStream().Write(bytes,0,bytes.Length);
            }catch(Exception){Dispose();}
        }
        public void Read(Action<string> receive){
            if(closed)return;
            try{
                var socket=tcp.Client;
                if(socket.Available==0){if(socket.Poll(0,SelectMode.SelectRead))Dispose();return;}
                end+=socket.Receive(buffer,end,Math.Min(socket.Available,buffer.Length-end),SocketFlags.None);
                int start=0,n=0;
                for(int i=0;i<end;i++)if(buffer[i]==10){
                    if(++n>48){Dispose();return;}
                    receive(Encoding.UTF8.GetString(buffer,start,i-start));
                    if(closed)return;
                    start=i+1;
                }
                if(start>0){Buffer.BlockCopy(buffer,start,buffer,0,end-start);end-=start;}
                if(end>=buffer.Length)Dispose();
            }catch(Exception){Dispose();}
        }
        public void Dispose(){if(closed)return;closed=true;tcp.Close();if(actor!=null){actor.ready=false;actor.online=false;}}
    }
    public static class LocalNet {
        public const int Port=37861;
        public static bool Private(IPAddress ip){
            if(ip==null||ip.AddressFamily!=AddressFamily.InterNetwork)return false;
            byte[] b=ip.GetAddressBytes();
            return b[0]==10||b[0]==127||(b[0]==192&&b[1]==168)||(b[0]==172&&b[1]>=16&&b[1]<=31);
        }
    }
}
