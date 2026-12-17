using System;
using Harbor;

public static class Rules
{
    static int count;

    static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS " + label);
        count++;
    }

    static void Reject(Action operation, string label)
    {
        try { operation(); }
        catch (ArgumentException) { Check(true,label); return; }
        throw new Exception(label);
    }

    static void Main()
    {
        var area = new District {id="demo",homeX=-9,marketX=3,parkX=11,monthlyRent=68000,fruitPrice=320};
        var game = Life.Begin(area,"  Mina ",60,300000);
        var s = game.State;
        Check(s.nickname=="Mina" && s.minute==480 && s.day==1,"start");
        Reject(()=>Life.Begin(area,"  ",35,0),"invalid name");
        Reject(()=>Life.Begin(area,"A",17,0),"invalid age");
        Reject(()=>Life.Begin(area,"A",25,-1),"invalid cash");
        Check(game.Schedule==Routine.MorningWalk,"morning");
        game.Interact(Place.Home);
        Check(s.yen==232000 && game.HasHome,"first rent");
        game.Interact(Place.Market);
        Check(s.yen==231680 && s.fruit==1,"citrus");
        game.Interact(Place.Lake);
        Check(s.visited && s.minute==510,"lake");
        game.Advance(90);
        Check(game.Schedule==Routine.FruitStand,"market shift");
        game.Advance(360);
        Check(game.Schedule==Routine.Lakeside,"evening");
        game.Interact(Place.Miwa);
        Check(s.fruit==0 && s.friendship==1,"gift");
        game.Interact(Place.Miwa);
        Check(s.friendship==1,"daily cap");
        game.Interact(Place.Home);
        Check(s.day==2 && s.minute==480 && s.yen==231680,"sleep");
        game.Interact(Place.Miwa);
        Check(s.friendship==2,"next meeting");
        for(int i=0;i<28;i++) game.Interact(Place.Home);
        Check(s.day==30 && game.HasHome,"last night");
        game.Interact(Place.Home);
        Check(!game.HasHome && s.day==31,"expiry");
        game.Interact(Place.Home);
        Check(s.yen==163680 && s.paidUntil==60,"extension");
        var free = Life.Begin(area,"A",18,0);
        free.Interact(Place.Home);
        free.Interact(Place.Market);
        Check(free.State.yen==0 && free.State.fruit==0 && !free.HasHome,"zero funds");
        free.Advance(960);
        Check(free.State.day==2 && free.State.minute==0,"midnight");
        Reject(()=>free.Advance(-1),"negative time");
        s.x=float.NaN;
        Reject(()=>new Life(area,s),"bad position");
        s.x=0;
        s.version=2;
        Reject(()=>new Life(area,s),"unsupported save");
        float x,z;
        WalkRules.Destination(0,0,1,1,4.8f,.1f,out x,out z);
        Check(Math.Abs(Math.Sqrt(x*x+z*z)-.48)<.0001,"diagonal speed");
        WalkRules.Destination(18.8f,8.8f,1,1,100,2,out x,out z);
        Check(x==18.9f && z==8.9f,"north east edge");
        WalkRules.Destination(-18.8f,-9.8f,-1,-1,4.8f,.1f,out x,out z);
        Check(x==-18.9f && z==-9.9f,"south west edge");
        WalkRules.Destination(0,0,1,0,500,5,out x,out z);
        Check(Math.Abs(x-.48)<.0001 && z==0,"frame spike cap");
        WalkRules.Destination(0,0,0,0,4.8f,.1f,out x,out z);
        Check(x==0 && z==0,"idle");
        for(int frame=0;frame<60;frame++)
            WalkRules.Destination(x,z,1,0,WalkRules.WalkSpeed,1f/60,out x,out z);
        Check(Math.Abs(x-2.1)<.0001,"one second walk");
        Console.WriteLine(count + " checks passed");
    }
}
