using System;
using System.Collections.Generic;
namespace Harbor{
    // Four-connected paths match the per-axis movement check. Cache only the active goal.
    public sealed class Trail{
        readonly int[] next=new int[700*900];
        public int goal=-1;
        public static int Index(float x,float z){
            int col=(int)Math.Round(x)+270,row=(int)Math.Round(z)+320;
            return col<0||col>=700||row<0||row>=900?-1:row*700+col;
        }
        public static int X(int index)=>index%700-270;
        public static int Z(int index)=>index/700-320;
        public int Next(int index)=>index<0||index>=next.Length?-1:next[index]-1;
        public void Target(int dest,Func<float,float,bool> pass){
            if(dest==goal)return;
            goal=dest;Array.Clear(next,0,next.Length);
            if(dest<0||dest>=next.Length)return;
            var queue=new Queue<int>();queue.Enqueue(dest);next[dest]=dest+1;
            int[] dirs={1,-1,700,-700};
            while(queue.Count>0){
                int p=queue.Dequeue();
                foreach(int d in dirs){
                    int n=p+d;
                    if(n<0||n>=next.Length||next[n]!=0||Math.Abs(X(n)-X(p))>1||!pass(X(n),Z(n)))continue;
                    next[n]=p+1;queue.Enqueue(n);
                }
            }
        }
    }
}
