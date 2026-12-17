using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Harbor {
 public sealed class LakesideGame:MonoBehaviour {
    Soundscape sound;
    Neighborhood block; WalkCamera view; Camera lens; Room room;
    Town T=>room?.State; Citizen P=>room?.Me;
    bool soloPause=>room!=null&&!room.Hosting&&!room.Guest&&page!="";
    int mode,slot=1,look,age=63,flat=1,oldZone=-1,seen=-1;
    string nameText="小晴",cash="300000",pay="6500",pension="4000",ip="192.168.1.",pin="",page="",msg="",confirm="";
    string[] names={"麦穗草帽","银发针织帽","栗色丸子头"};
    string[] markers={"北岸","树影","岛心","南岸"};
    string[] seasons={"春","夏","秋","冬"};
    float fade;
    Font font; GUIStyle text,field,heading,small,action;
    Texture2D map;
    static string lastExit="";
    static readonly Color ink=new Color(.055f,.18f,.205f,.96f),sage=new Color(.12f,.42f,.394f),gold=new Color(.97f,.71f,.35f),ivory=new Color(1,.96f,.86f);
    void Awake(){
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","PingFang SC","Noto Sans CJK SC","Arial"},23);
        block=new Neighborhood(transform,JsonUtility.FromJson<District>(Resources.Load<TextAsset>("Lakeside").text));
        lens=new GameObject("Lake Camera").AddComponent<Camera>();
        lens.transform.SetParent(transform);lens.gameObject.tag="MainCamera";lens.gameObject.AddComponent<AudioListener>();
        lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new Color(.66f,.84f,.95f);
        lens.transform.SetPositionAndRotation(new Vector3(-7.8f,1.43f,.2f),Quaternion.Euler(8,156,0));
        lens.fieldOfView=48;
        sound=new Soundscape(lens.gameObject);
        block.Preview(look);
        if(lastExit!=""){Say(lastExit);lastExit="";}
    }
    void Say(string message){msg=message;fade=Time.unscaledTime+4;}
    void StartGame(){
        if(!int.TryParse(cash,out var c)||!int.TryParse(pension,out var r)||!int.TryParse(pay,out var w)){Say("金额请输入整数");return;}
        var bio=new Profile{name=nameText.Trim(),age=age,cash=c,pension=r,pay=w,look=look};
        if(!bio.Valid()){Say("请填写名字和非负金额，退休金和报酬限六位");return;}
        try{
            room=new Room();
            if(mode==2)room.Connect(ip.Trim(),pin.Trim(),bio);
            else room.Open(mode==1,slot,bio,block.Park);
            GUI.FocusControl(null);
        }catch(Exception e){room?.Dispose();room=null;Say(e.Message);}
    }
    void Leave(string note,bool save=true){
        if(save&&room!=null&&!room.Guest&&!room.Save()){Say("未保存成功，请重试");return;}
        lastExit=note;room?.Dispose();room=null;
        SceneManager.LoadScene(gameObject.scene.name);
    }
    void Update(){
        sound.Mix(T!=null&&T.Weather==2,P!=null&&P.zone==1);
        if(room==null){block.Breeze();block.Preview(look);return;}
        var k=WalkInput.Read();
        if(P!=null){
            if(k.pause){page=page==""?"menu":"";confirm="";}
            else if(k.map){page=page=="book"?"":"book";confirm="";}
            else if(k.interact){page=page==""?"local":"";confirm="";}
            if(k.save)Say(room.Guest?"由房主自动保存":room.Save()?"已保存":room.diskError);
        }
        var control=view!=null&&page==""?view.Step(k):new Intent();
        try{
            if(!soloPause)room.Step(control,Time.deltaTime);
        }catch(Exception e){Debug.LogException(e);Leave("联机中断 · "+e.Message);return;}
        if(room.error!=""){Leave(room.error);return;}
        if(P==null)return;
        if(view==null)view=new WalkCamera(block.Player,lens);
        bool jump=P.zone!=oldZone;
        if(jump){oldZone=P.zone;view.Face(P.zone==2?180:P.zone==1?0:62);}
        if(!soloPause)block.Breeze();
        block.Show(T,P,jump);
        view.Follow();lens.backgroundColor=RenderSettings.fogColor;
        if(P.noteId!=seen){seen=P.noteId;sound.Ping();Say(P.note);}
    }
    void OnApplicationQuit(){if(room!=null&&!room.Guest)room.Save();}
    void OnDestroy(){sound?.Dispose();room?.Dispose();block?.Dispose();if(font)Destroy(font);if(map)Destroy(map);}
    void Styles(){
        if(text!=null)return;
        text=new GUIStyle(GUI.skin.label){font=font,fontSize=19,alignment=TextAnchor.MiddleCenter,richText=false,clipping=TextClipping.Clip};
        text.normal.textColor=ivory;
        small=new GUIStyle(text){fontSize=16};
        heading=new GUIStyle(text){fontSize=28,fontStyle=FontStyle.Bold};heading.normal.textColor=gold;
        field=new GUIStyle(GUI.skin.textField){font=font,fontSize=19,alignment=TextAnchor.MiddleCenter};
        action=new GUIStyle(text){fontSize=18,fontStyle=FontStyle.Bold};
    }
    void Fill(float x,float y,float w,float h,Color c){
        var old=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
    }
    void Label(float x,float y,float w,string s,GUIStyle style=null)=>GUI.Label(new Rect(x,y,w,36),s,style??text);
    bool Button(float x,float y,float w,string s,bool accent=false){
        var rect=new Rect(x,y,w,40);
        bool hover=rect.Contains(Event.current.mousePosition);
        var col=accent?gold:sage;
        Fill(x,y,w,40,hover?Color.Lerp(col,Color.white,.17f):col);
        action.normal.textColor=accent?ink:ivory;
        GUI.Label(rect,s,action);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }
    void Box(int x,int y,int w,int h,string title){
        Fill(x,y,w,h,ink);Fill(x,y,w,4,gold);Label(x,y+17,w,title,heading);
    }
    string Edit(int y,string title,string value,int size){
        Label(60,y,169,title);return GUI.TextField(new Rect(234,y,246,36),value,size,field);
    }
    void Lobby(){
        Box(36,25,470,660,"我想生活在哪里");
        Label(45,82,452,"F U K U O K A    /    退休生活     0.1",small);
        for(int i=0;i<3;i++)if(Button(59+i*144,129,134,new[]{"单人","房主开房","加入朋友"}[i],mode==i))mode=i;
        bool saved=mode!=2&&Room.Has(Room.PathAt(mode==1,slot));
        if(mode!=2){
            for(int i=1;i<=3;i++)if(Button(59+(i-1)*144,183,134,"世界 0"+i,slot==i))slot=i;
        }else{
            ip=GUI.TextField(new Rect(60,184,245,38),ip,15,field);
            pin=GUI.TextField(new Rect(316,184,164,38),pin,6,field);
        }
        if(saved){
            Label(57,287,422,"这个世界有一份已保存的生活",heading);
            Label(57,350,422,"将恢复人物、资产、住处与时间");
            Label(57,407,422,"要重新开始，请选择一个空的世界。",small);
        }else{
            nameText=Edit(244,"角色称呼",nameText,12);
            Label(59,289,169,"退休年龄  "+age);
            age=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(238,302,237,25),age,50,95));
            cash=Edit(337,"初始日元",cash,9);
            pension=Edit(387,"每日退休金",pension,6);
            pay=Edit(437,"每单工作报酬",pay,6);
            if(Button(60,492,420,"切换造型    /    "+names[look]))look=(look+1)%3;
        }
        Label(42,546,458,mode==2?"上方填房主 IPv4 和房间码 · 老角色自动恢复":mode==1?"仅限可信局域网 · 含房主最多 10 人":"金额可以填 0 · 首日早晨从湖边公寓出发",small);
        if(Button(60,598,420,mode==2?"加入房间":mode==1?"打开我的房间":saved?"继续生活":"开始新生活",true))StartGame();
        Fill(840,614,405,59,ink);Label(842,626,400,"大濠公园    /    湖畔街区     ·     福冈");
    }
    string Here=>Simulation.Nearby(T,P,block.Park.stops);
    string Target(){
        switch(Here){
            case "shop":return "果蔬店";case "home":return "湖边公寓";case "bench":return "长椅";case "friend":return "美和";
            case "room":return "我的家";case "gate":return "公园入口";case "stamp":return "印章台";
            case "walk":return "步道导览";default:return "周边路线";
        }
    }
    void Act(string a,int n=0){room.Do(a,n);page="";confirm="";}
    void Option(int y,string title,string a,int n=0){
        if(Button(404,y,472,title,true))Act(a,n);
    }
    void Context(){
        Box(370,112,540,492,Target());
        string h=Here;
        Label(385,178,510,"可用余额    ¥ "+P.money.ToString("N0"));
        if(h=="home"&&P.flat==0){
            if(Button(402,230,75,"<")){flat=(flat+10)%12+1;confirm="";}
            if(Button(803,230,75,">")){flat=flat%12+1;confirm="";}
            bool taken=room.Taken(flat);
            Label(480,230,320,flat+" 号公寓   ·   "+(!taken?"可入住":"已入住"));
            if(!taken){
                if(confirm==""){
                    if(Button(404,300,472,"租 30 天   /   ¥68,000"))confirm="rent";
                    if(Button(404,356,472,"全款购买   /   ¥12,800,000"))confirm="buy";
                }else{
                    long left=P.money-(confirm=="buy"?Simulation.Price:Simulation.Rent);
                    Label(386,294,508,(left<0?"还差 ¥":"支付后余额 ¥")+Math.Abs(left).ToString("N0"));
                    if(left>=0)Option(355,confirm=="buy"?"确认购买":"确认租住",confirm,flat);
                    if(Button(404,415,472,"返回选房"))confirm="";
                }
            }
        }else if(h=="shop"){
            Option(244,"买一袋蜜柑    ¥320","fruit");
            Option(304,"配送到长椅    报酬 ¥"+P.bio.pay.ToString("N0"),"job");
            Label(375,370,530,"每天一单 · 过马路向东走到湖边长椅");
        }else if(h=="friend"){
            Option(245,"聊聊天","talk");Option(305,"送一袋蜜柑 · 现有 "+P.fruit+" 袋","gift");
            Label(387,365,506,"聊天与赠礼每天各增加一次好感");
        }else if(h=="room"){
            Option(244,"换一张地毯","decor");Option(304,"返回街区","back");
            Label(380,384,520,P.stamps==15?"集章奖励已放上桌":"收集四枚公园印章可获得花束");
        }else if(h=="bench"){
            if(P.delivery)Option(249,"交付水果 · 领取报酬","deliver");
            if(T.Count==1)Option(314,"坐在湖边休息半小时","sit");
            else Label(379,314,520,"多人在场时，共享时间正常流逝");
        }else if(h=="gate")Option(265,"前往大濠公园北岸","park");
        else if(h=="home")Option(265,"进入 "+P.flat+" 号公寓","inside");
        else if(h=="stamp"){Option(265,"盖下这枚印章","stamp");Option(326,"回住宅街","back");}
        else {if(Button(405,259,470,"打开生活手册",true))page="book";}
        if(Button(404,527,472,"关闭   /   E")){page="";confirm="";}
    }
    void MakeMap(){
        map=new Texture2D(350,450,TextureFormat.RGBA32,false);
        var pixels=new Color32[350*450];
        for(int j=0;j<450;j++)for(int i=0;i<350;i++)
            pixels[j*350+i]=block.Park.Walkable(2*i-270,2*j-320)?new Color32(255,231,171,255):new Color32(32,91,85,255);
        map.SetPixels32(pixels);map.Apply();
    }
    void Book(){
        Box(104,44,1072,615,"湖畔生活手册");
        Label(135,111,506,P.bio.name+"   /   "+P.bio.age+" 岁     ·    ¥"+P.money.ToString("N0"));
        Label(135,154,506,P.flat==0?"未入住 · 可在旅行驿站免费过夜":P.flat+" 号公寓   ·   "+(P.owns?"已购买":"租至第 "+P.until+" 天"));
        Label(135,195,506,"每日退休金 ¥"+P.bio.pension.ToString("N0")+"    /    配送 ¥"+P.bio.pay.ToString("N0"));
        if(P.zone==0&&P.flat>0){if(Button(152,248,470,"回到家里"))Act("inside");}
        if(P.zone==0){if(Button(152,303,470,"前往大濠公园",true))Act("park");}
        else if(Button(152,303,470,"回到住宅街",true))Act("back");
        if(Button(152,358,470,P.ready?"取消休息":"休息到明早 08:00   ·   全员同意"))Act("sleep");
        Label(128,419,520,"蜜柑 "+P.fruit+" 袋    /    美和好感 "+P.friend+"    /    在线 "+T.Count);
        Label(128,460,520,P.delivery?"配送中 · 请到东边湖岸长椅交货":"公寓在街道西侧，果蔬店在斑马线旁。",small);
        Label(128,495,520,"美和上午在步道，10 点到商店，16 点到湖边。",small);
        Label(128,530,520,"每 30 天换季 · 盖满四枚印章后回家看看。",small);
        if(Button(152,583,470,"继续散步    /    M"))page="";
        if(P.zone==2){
            if(!map)MakeMap();
            GUI.DrawTexture(new Rect(730,119,350,450),map);
            for(int i=0;i<4;i++){
                int x=730+(block.Park.stops[2*i]+270)/2,y=119+(580-block.Park.stops[2*i+1])/2;
                Fill(x-6,y-6,12,12,(P.stamps&(1<<i))!=0?Color.green:gold);Label(x+10,y-18,64,markers[i],small);
            }
            Fill(730+(P.x+270)/2-5,119+(1480-P.z)/2-5,10,10,Color.white);
            Label(684,573,440,"北 ↑    白色是你，绿色表示已盖章",small);
        }else{
            Fill(677,140,450,398,new Color(.10f,.31f,.32f));
            Label(693,157,418,"湖岸    /    北",heading);
            Fill(693,229,420,64,sage);Fill(693,323,420,52,new Color(.35f,.42f,.44f));
            Label(695,243,135,"公园入口");Label(919,243,180,"长椅");
            Label(695,331,410,"西    ←    湖畔大街    →    东");
            Label(700,431,181,"湖边公寓");Label(892,431,155,"果蔬店");
            if(P.zone==0)Fill(902+P.x*10-6,355-P.z*16-6,12,12,gold);
            Label(676,570,450,"住宅街示意图    /    金色标记为当前位置",small);
        }
    }
    void Pin(float x,float z,string name){
        var pt=lens.WorldToViewportPoint(new Vector3(x,2.3f,z));
        if(pt.z<.2f||pt.z>45)return;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float a=640+(pt.x-.5f)*Screen.width/scale,b=360-(pt.y-.5f)*Screen.height/scale;
        if(a<75||a>1205||b<118||b>575)return;
        Fill(a-62,b,124,32,ink);Label(a-62,b-2,124,name,small);
    }
    void Hud(){
        Fill(18,15,1244,55,ink);
        Label(25,25,467,$"{seasons[T.Season]}   第 {T.day} 天    {T.minute/60:D2}:{T.minute%60:D2}    {(T.Weather==2?"小雨":"晴")}    /    {view.Mode}");
        Label(496,25,355,"¥ "+P.money.ToString("N0")+"     蜜柑 "+P.fruit);
        if(Button(934,23,177,"手册   M"))page="book";
        if(Button(1123,23,125,"菜单"))page="menu";
        if(P.zone==0){
            Pin(-9,-5,"公寓");Pin(3,-5,"果蔬店");Pin(-15,6,"去公园");Pin(11,7.7f,"长椅");Pin(T.NpcX,T.NpcZ,"美和");
        }
        if(P.zone==2){
            float best=9999;string target="";
            for(int i=0;i<4;i++){
                float x=block.Park.stops[i*2],z=900+block.Park.stops[i*2+1];
                Pin(x,z,markers[i]);float d=Vector2.Distance(new Vector2(x,z),new Vector2(P.x,P.z));
                if((P.stamps&(1<<i))==0&&best==9999){best=d;target=markers[i]+"   直线 "+(int)d+" m";}
            }
            Fill(20,80,345,44,ink);Label(20,84,345,best==9999?"印章已集齐 · M 返回":"下一枚   /   "+target+"   ·   M 地图");
        }
        foreach(var c in T.people)if(c.online&&c.id!=P.id&&P.zone==c.zone&&c.zone!=1)Pin(c.x,c.z,c.bio.name);
        Fill(163,647,954,54,ink);
        Label(173,655,934,P.ready?"等待其他人同意休息 · M 可取消":"WASD 走动    Shift 跑    右键 转向    Tab 镜头    E  "+Target()+"    M 手册    Esc 菜单");
        if(P.zone==2)Label(730,82,480,"跟随橙色路标，走近印章台后按 E");
        if(P.delivery&&P.zone==0)Label(725,83,505,"配送中   ·   前往湖边长椅按 E");
    }
    void OnGUI(){
        Styles();
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        var original=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);
        if(room==null)Lobby();
        else if(P==null||view==null){
            Box(384,245,512,211,"正在连接房主…");
            if(Button(440,354,400,"取消连接"))Leave("已取消",false);
        }else if(page=="book")Book();
        else if(page=="local")Context();
        else if(page=="menu"){
            Box(282,119,716,463,soloPause?"已暂停":"局域网房间   /   "+T.Count+" 人在线");
            Label(297,205,686,room.Hosting?room.address+"  ·  房间码 "+room.code:room.Guest?"进度保存在房主的世界中":"每 20 秒自动保存一次");
            Label(295,248,690,"R 镜头复位    /    F5 保存    /    M 手册    /    E 互动",small);
            if(Button(389,308,502,"继续生活",true))page="";
            if(!room.Guest&&Button(389,370,502,"立即保存"))Say(room.Save()?"已保存":room.diskError);
            if(Button(389,419,502,sound.muted?"开启环境音":"关闭环境音"))sound.Toggle();
            if(Button(389,480,502,room.Guest?"离开房间":room.Hosting?"保存并关闭房间":"保存并回到首页"))Leave("已回到首页");
        }else Hud();
        if(room!=null&&room.diskError!=""){Fill(120,578,1040,50,ink);Label(122,585,1036,room.diskError,small);}
        else if(Time.unscaledTime<fade){Fill(330,591,620,45,ink);Label(335,595,610,msg);}
        if(P!=null&&P.zone==2){Fill(0,698,470,22,ink);GUI.Label(new Rect(0,694,470,30),"© OpenStreetMap contributors · openstreetmap.org/copyright",small);}
        GUI.matrix=original;
    }
 }
}
