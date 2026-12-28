using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Text.Json;
class Prefs{
 public string Nick{get;set;}="ufuk";
 public List<string> Stars{get;set;}=[];
 public int Agent{get;set;}
 public int Resolution{get;set;}
 public bool Windowed{get;set;}
 public int Detail{get;set;}=2;
 public int Mist{get;set;}=1;
 public float[] Legacy15{get;set;}
 public int Map{get;set;}
 public int Weapon{get;set;}
 public bool VSync{get;set;}
 public int Sens{get;set;}=14;
 public float[] Best{get;set;}=new float[8];
 public int Skin{get;set;}=1;
 public int Shadow{get;set;}=2;
 public bool Ghost{get;set;}=true;
 public bool Auto{get;set;}=true;
 public float[] PreviousBest{get;set;}
 public float[] Legacy13{get;set;}
 public float[] Legacy14{get;set;}
 public int Revision{get;set;}
 public int Glove{get;set;}
 public int Profile{get;set;}=2;
 public int Fov{get;set;}=90;
 public int Cap{get;set;}=240;
 public bool Fog{get;set;}=true;
 public int Shine{get;set;}=2;
}
partial class Window:Form{
 readonly string prefPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"bunnyH","settings.json");
 Prefs cfg=new();
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly HashSet<Keys> held=new();
 Bitmap ui=new(1,1);
 int frames,fps;long fpsStart;
 readonly List<(Rectangle Area,Action Act)> buttons=new();
 readonly Dictionary<string,Vector3> smooth=new();
 Render render;
 Run p,preview=new([]){x=-68,y=18,z=40,pitch=-.31f};
 Lan net;
 List<Racer> others=new();
 string page="main",edit="",ip="",message="",local="";
 int map,seq=1;
 bool locked,dirty=true,full;
 double anim;float bob;
 double last,acc;
 long updated;
 Rectangle saved;
 Point pointer;
 readonly bool test;
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ClassStyle|=32;return cp;}}
 public static readonly Size[] Sizes=[Size.Empty,new(960,540),new(1024,576),new(1120,630),new(1280,720),new(1366,768),new(1600,900),new(1920,1080),new(2560,1440),new(3840,2160)];
 void Resolution(){
 var limit=full?ClientSize:Screen.FromControl(this).WorkingArea.Size-new Size(18,48);
 do{cfg.Resolution=(cfg.Resolution+1)%Sizes.Length;}while(Sizes[cfg.Resolution].Width>limit.Width||Sizes[cfg.Resolution].Height>limit.Height);
 if(!full)FitWindow();
 }
 void FitWindow(){
 var area=Screen.FromControl(this).WorkingArea;
 var target=cfg.Resolution==0?new Size(1120,630):Sizes[cfg.Resolution];
 WindowState=FormWindowState.Normal;
 ClientSize=new(Math.Min(target.Width,area.Width-18),Math.Min(target.Height,area.Height-48));
 Location=new(area.X+(area.Width-Width)/2,area.Y+(area.Height-Height)/2);
 }
 bool Share(){
 if(net!=null)return net.Host;
 try{net=new Lan(true,map);if(practice)ResetRun();practice=false;mark=null;round=0;message="Oda açıldı. Sunucu Bul ekranından katılabilirsin.";return true;}
 catch(SocketException){message="Bu bilgisayarda bir oda zaten açık olabilir.";return false;}
 }
 void ArrangePair(bool guest){
 var area=Screen.FromControl(this).WorkingArea;
 WindowState=FormWindowState.Normal;
 int w=Math.Max(MinimumSize.Width,Math.Min(1296,area.Width/2));
 int h=Math.Min(area.Height,Math.Max(MinimumSize.Height,(w-16)*9/16+39));
 Bounds=new(guest?area.Right-w:area.Left,area.Top+(area.Height-h)/2,w,h);
 }
 void Invite(){
 if(!Share())return;
 if(net.Others.Count>=Lan.Capacity-1){message="Oda dolu.";return;}
 if(full)ToggleFull();
 ArrangePair(false);
 try{Process.Start(new ProcessStartInfo(Application.ExecutablePath,"--guest"){UseShellExecute=false});message="Yeni oyuncu bağlanıyor…";}
 catch(Exception){message="Yeni pencere açılamadı.";}
 }
 [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="SendMessageW")]
 static extern nint SendIconMessage(nint hwnd,int msg,nint size,nint data);
 void CheckIcon(){
 var handle=SendIconMessage(Handle,0x7f,1,0);
 if(handle==0)throw new Exception("Missing window icon");
 using var actual=Icon.FromHandle(handle).ToBitmap();
 using var expected=Icon.ToBitmap();
 if(actual.Size!=expected.Size)throw new Exception("Unexpected icon resolution");
 for(int y=0;y<actual.Height;y++)for(int x=0;x<actual.Width;x++)
 if(actual.GetPixel(x,y)!=expected.GetPixel(x,y))throw new Exception("Window icon mismatch");
 }
 public Window(bool testing){
 test=testing;
 if(Program.Slot>1){
 prefPath=Path.Combine(Path.GetDirectoryName(prefPath),"player"+Program.Slot,"settings.json");
 cfg.Nick="Oyuncu "+Program.Slot;cfg.Agent=(Program.Slot-1)%2;cfg.Windowed=true;
 }
 Icon=new Icon(typeof(Window).Assembly.GetManifestResourceStream("app.ico"),64,64);Text=Program.Slot>1?"bunnyH  /  "+Program.Slot:"bunnyH";StartPosition=FormStartPosition.CenterScreen;
 ClientSize=new Size(1120,630);MinimumSize=new(880,540);
 SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
 try{
 var c=JsonSerializer.Deserialize<Prefs>(File.ReadAllText(prefPath));
 if(c?.Best?.Length is 2 or 3)c.Best=[..c.Best,..new float[8-c.Best.Length]];
 if(c?.Nick?.Length is >0 and <=16&&c.Best?.Length==8&&c.Map is >=0 and <8&&c.Skin is >=0 and <6&&c.Shadow is >=0 and <=2&&c.Shine is >=0 and <=2&&c.Weapon is >=0 and <9&&c.Sens is >=3 and <=35)cfg=c;
 }catch{}
 if(cfg.Revision<14){
 if(cfg.Revision==13){
 cfg.Legacy13=(float[])cfg.Best.Clone();
 foreach(int i in new[]{0,4,5})cfg.Best[i]=0;
 }else{cfg.PreviousBest=cfg.Best;cfg.Best=new float[8];}
 cfg.Revision=14;
 }
 if(cfg.Revision==14){cfg.Legacy14=cfg.Best;cfg.Best=new float[8];cfg.Revision=15;}
 if(cfg.Revision==15){cfg.Legacy15=cfg.Best;cfg.Best=new float[8];cfg.Revision=16;}
 cfg.Stars??=[];cfg.Resolution=Math.Clamp(cfg.Resolution,0,Sizes.Length-1);
 cfg.Agent=Math.Clamp(cfg.Agent,0,1);cfg.Mist=Math.Clamp(cfg.Mist,0,2);cfg.Detail=Math.Clamp(cfg.Detail,0,2);
 cfg.Glove=Math.Clamp(cfg.Glove,0,4);cfg.Profile=Math.Clamp(cfg.Profile,0,2);cfg.Fov=Math.Clamp(cfg.Fov,75,105);cfg.Cap=Math.Clamp(cfg.Cap,60,360);
 map=cfg.Map;
 try{local=string.Join("  ",Dns.GetHostAddresses(Dns.GetHostName()).Where(a=>a.AddressFamily==AddressFamily.InterNetwork).Take(2));}catch{}
 }
 void Save(){
 if(test||Program.Pair)return;
 try{Directory.CreateDirectory(Path.GetDirectoryName(prefPath));File.WriteAllText(prefPath,JsonSerializer.Serialize(cfg));}catch{}
 }
 public void Init(){
 
 if(test){cfg=new Prefs{Map=2,Weapon=2,Nick="Oyuncu"};map=2;}
 render=new Render(Handle,cfg);render.Sync(!test&&cfg.VSync);
 if(test){
 Tests.Check(render.Tracks);
 p=new Run(render.Tracks[2]);ResetRun();SessionKey(Keys.P);SessionKey(Keys.Z);
 p.x=150;SessionKey(Keys.X);if(p.x!=0||!practice)throw new Exception("practice");
 SessionKey(Keys.P);p.running=true;p.time=.1f;Record();p.x=32;p.time=.2f;p.done=true;Record();
 if(GhostAt(.08f)==null)throw new Exception("ghost");
 others.Add(new Racer("Test",new(0,55,0),0,1,0));SessionKey(Keys.F7);
 if(View().y!=55)throw new Exception("spectate");SessionKey(Keys.F7);others.Clear();cfg.Best[2]=0;p=null;
 noticeEnd=0;ToggleFull();ToggleFull();CheckIcon();seq=0;Tick(true);
 cfg.Agent=1;dirty=true;render.Shot="phoenix.png";Tick(true);render.Shot=null;cfg.Agent=0;
 Browse();
 using(var demo=new Lan(true,3)){
 tab=1;
 for(int n=0;n<80;n++){
 UpdateLan(.02f);demo.Tick(new Racer("Oyuncu 1",new(0,0,0),0,0,0));
 if(net.Rooms.Values.Any(a=>IPAddress.IsLoopback(a.Address.Address)&&a.Ping>=0))break;
 Thread.Sleep(12);
 }
 if(!net.Rooms.Values.Any(a=>IPAddress.IsLoopback(a.Address.Address)&&a.Ping>=0))throw new Exception("Room browser");
 render.Shot="browser.png";Tick(true);
 }
 tab=0;
 Navigate("host");render.Shot="host.png";Tick(true);Navigate("main");render.Shot=null;
 p=new Run(render.Tracks[map]);p.Spawn();p.stage=1;p.y=142;p.z=6;p.time=1.4f;p.vy=250;
 page="game";render.Title=false;locked=true;seq=0;
 cfg.Weapon=0;var rival=render.Tracks[map][2];
 PaintUi();render.Frame(ClientSize,p,map,0,0,0,0,[new Racer("Phoenix",new(rival.X,rival.Y,rival.Z),3.14f,1,0,Agent:1)],ui,true);
 for(int weapon=0;weapon<Render.Names.Length;weapon++){
 for(int action=0;action<(weapon==0?8:6);action++){cfg.Glove=(action+weapon)%5;cfg.Skin=action%6;cfg.Shine=action%3;cfg.Shadow=action%3;render.Frame(ClientSize,p,(weapon+action)%8,weapon,action,.217f,0,others,null);}
 }
 if(GL.glGetError()!=0)throw new Exception("Weapon render");
 p.cp=6;p.Spawn(false);p.falls=0;p.y+=12;p.pitch=-.38f;cfg.Weapon=2;PaintUi();
 render.Frame(ClientSize,p,map,2,0,0,0,others,ui,true);
 for(int i=0;i<8;i++){if(i==2)continue;
 map=i;p=new Run(render.Tracks[i]);p.Spawn();p.pitch=-.35f;
 cfg.Skin=(i+4)%6;PaintUi();render.Frame(ClientSize,p,i,2,0,0,0,others,ui,true);
 }
 map=0;p=new Run(render.Tracks[map]);
 foreach(int index in new[]{3,7,10}){
 p.Spawn();var a=render.Tracks[map][index-1];var b=render.Tracks[map][index];
 p.stage=index-1;p.x=a.X;p.y=a.Y;p.z=a.Z;p.pitch=-.27f;p.yaw=MathF.Atan2(b.X-a.X,b.Y-a.Y);p.time=index==7?1.44f:1.05f;
 render.Shot=$"device{index}.png";PaintUi();render.Frame(ClientSize,p,map,2,0,0,0,others,ui,true);
 }
 render.Shot=null;
 map=2;p=new Run(render.Tracks[map]);p.Spawn();p.cp=6;p.Spawn(false);
 locked=false;page="inventory";render.Inventory=true;PaintUi();
 render.Frame(ClientSize,p,map,2,0,0,0,others,ui,true);
 render.Inventory=false;page="settings";Profile(0);cfg.Resolution=1;PaintUi();render.Shot="settings.png";render.Frame(ClientSize,p,map,2,0,0,0,others,ui,true);
 page="pause";PaintUi();render.Shot="pause.png";render.Frame(ClientSize,p,map,2,0,0,0,others,ui,true);render.Shot=null;cfg.Resolution=0;
 Profile(2);locked=true;page="game";
 var bench=Stopwatch.StartNew();
 for(int i=0;i<100;i++){
 if(i%4==0)PaintUi();
 render.Frame(ClientSize,p,map,0,0,i/120f,i*.03f,others,i%4==0?ui:null);
 }
 GL.glFinish();bench.Stop();
 File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"perf.txt"),System.Runtime.InteropServices.Marshal.PtrToStringAnsi(GL.glGetString(7937))+" "+ClientSize+" "+(100/bench.Elapsed.TotalSeconds).ToString("F1")+" FPS");
 locked=false;render.Dispose();return;
 }
 if(Program.Pair){cfg.Nick="Pair"+Program.Slot;cfg.Agent=Program.JoinLocal?1:0;cfg.Map=map=1;cfg.Windowed=true;}
 if(!cfg.Windowed&&!Program.JoinLocal)ToggleFull();else FitWindow();
 if(Program.JoinLocal){ArrangePair(true);Browse();autoJoin=true;guestDeadline=Lan.Now+8500;}
 last=clock.Elapsed.TotalSeconds;
 }
 public int PairTest(){
 if(!Program.JoinLocal){Start();if(!Share())return 5;}
 bool ready=false;long end=Lan.Now+16000;
 while(Lan.Now<end){
 Application.DoEvents();UpdateLan(.016f);
 if(net==null)return 2;
 if(p!=null&&others.Count>0&&others[0].Name!=cfg.Nick&&others[0].Agent!=cfg.Agent){
 if(!ready&&Math.Abs(others[0].Pos.Y-p.y)>25){
 ready=true;if(!net.Host)net.Say(cfg.Nick,"ready");
 }
 if(ready){
 if(net.Host&&net.Round==0&&net.Chat.Any(s=>s.EndsWith("ready")))net.Race();
 if(net.Round==1){
 for(int i=0;i<20;i++){UpdateLan(.04f);render.Frame(ClientSize,p,map,0,0,0,0,others,null);Thread.Sleep(40);}
 return GL.glGetError()==0?0:4;
 }
 }
 }
 Thread.Sleep(15);
 }
 return 3;
 }
 void ToggleSync(){
 if(render.CanSync){cfg.VSync=!cfg.VSync;render.Sync(cfg.VSync);dirty=true;}
 }
 public bool Playing=>locked;public double FrameMs=>1000d/cfg.Cap;
 void ToggleFull(){
 if(!full){saved=Bounds;var screen=Screen.FromControl(this);FormBorderStyle=FormBorderStyle.None;Bounds=screen.Bounds;}
 else{FormBorderStyle=FormBorderStyle.Sizable;Bounds=saved;}
 full=!full;cfg.Windowed=!full;if(!full&&cfg.Resolution!=0)FitWindow();dirty=true;
 }
 void Change(string name){
 page=name;edit=message="";held.Clear();dirty=true;
 if(locked){Cursor.Clip=Rectangle.Empty;Cursor.Show();locked=false;}
 if(name=="game"&&!Program.Pair){
 if(!ContainsFocus){page="pause";return;}
 locked=true;Cursor.Hide();Cursor.Clip=RectangleToScreen(ClientRectangle);Cursor.Position=Center;
 }
 }
 Point Center=>PointToScreen(new(ClientSize.Width/2,ClientSize.Height/2));
 long guestDeadline;bool autoJoin;
 void LeaveRoom(){
 autoJoin=false;
 net?.Dispose();net=null;p=null;watch=typing=practice=false;map=cfg.Map;others.Clear();smooth.Clear();Change("main");
 }
 void Browse(){
 try{net=new Lan();Change("rooms");}
 catch(SocketException){message="Yerel ağ bağlantısı kurulamadı.";}
 }
 void Start(bool host=false,Room room=null){
 cfg.Nick=string.IsNullOrWhiteSpace(cfg.Nick)?"Oyuncu":cfg.Nick.Trim();
 try{
 if(host)net=new Lan(true,cfg.Map);
 if(room!=null){if(string.Equals(cfg.Nick,room.Name,StringComparison.OrdinalIgnoreCase))cfg.Nick="Oyuncu "+Program.Slot+"B";net.Join(room);}
 }catch(SocketException){message="UDP 47881 kullanımda veya erişim engellendi.";return;}
 map=net?.Map??cfg.Map;p=new Run(render.Tracks[map]);BeginSession();
 if(room!=null&&IPAddress.IsLoopback(room.Address.Address)&&Program.Slot>1){
 offsetSpawn=true;
 int slot=Program.Slot-2;
 p.y+=58-24*(slot/5);p.x+=new int[]{0,-26,26,-52,52}[slot%5];p.yaw=MathF.Atan2(render.Tracks[map][1].X-p.x,render.Tracks[map][1].Y-p.y);
 }
 Animate(1);Save();Change("game");
 }
 void NextSkin(){cfg.Skin=(cfg.Skin+1)%Render.Skins.Length;Animate(4);dirty=true;}
 void Equip(int i){cfg.Weapon=(i+Render.Names.Length)%Render.Names.Length;Animate(1);dirty=true;}
 protected override void OnMouseWheel(MouseEventArgs e){if(page=="inventory"){render.Spin+=e.Delta*.15f;return;}if(locked||page=="main")Equip(cfg.Weapon-Math.Sign(e.Delta));}
 void Animate(int n){
 if(cfg.Weapon==0&&n==1&&Random.Shared.Next(2)==1)n=7;
 if(cfg.Weapon==0&&n==4)n=Random.Shared.Next(4,7);
 seq=n;anim=clock.Elapsed.TotalSeconds;}
 Racer Me()=>new(cfg.Nick,new(p?.x??0,p?.y??0,p?.z??0),p?.yaw??0,p?.stage??0,cfg.Best[map],p?.time??0,p?.done??false,watch,(byte)(p==null?0:!p.ground?2:p.Speed>20?1:0),(byte)cfg.Agent,p?.DropId??-1,p?.DropAt??0);
 void UpdateLan(float dt){
 if(net==null)return;
 net.Tick(Me());RoundTick();
 if(autoJoin&&page=="rooms"){
 var room=net.Rooms.Values.FirstOrDefault(r=>IPAddress.IsLoopback(r.Address.Address));
 if(room!=null){autoJoin=false;if(room.Count>=Lan.Capacity)message="Oda dolu (16/16).";else Start(false,room);}else if(Lan.Now>guestDeadline){autoJoin=false;message="Sunucu bulunamadı. İlk pencerede oda aç."; }
 }
 if(net.Server!=null&&Lan.Now-net.Last>4500){LeaveRoom();message="Sunucu yanıt vermedi veya oda dolu.";return;}
 others.Clear();
 for(int i=0;i<net.Others.Count;i++){
 var o=net.Others[i];var key=i+o.Name;
 if(!smooth.TryGetValue(key,out var old)||Vector3.Distance(old,o.Pos)>150)old=o.Pos;
 smooth[key]=Vector3.Lerp(old,o.Pos,1-MathF.Exp(-22*dt));
 others.Add(o with{Pos=smooth[key]});
 }
 if(smooth.Count>128)smooth.Clear();
 }
 public void Tick(bool capture=false){
 double now=clock.Elapsed.TotalSeconds,dt=Math.Clamp(now-last,0,.1);last=now;
 UpdateLan((float)dt);
 if(WindowState==FormWindowState.Minimized||ClientSize.Height<1)return;
 if(locked&&watch)Cursor.Position=Center;
 if(locked&&!watch&&!Countdown){
 var pos=Cursor.Position;var center=Center;
 p.yaw+=(pos.X-center.X)*cfg.Sens*.00015f;
 p.pitch=Math.Clamp(p.pitch-(pos.Y-center.Y)*cfg.Sens*.00015f,-1.52f,1.52f);
 if(pos!=center)Cursor.Position=center;
 int Key(Keys k)=>held.Contains(k)?1:0;
 acc+=dt;
 while(acc>=1d/128){
 p.Auto=cfg.Auto;if(RoundActive&&!p.done)p.running=true;
 p.Step(Key(Keys.W)-Key(Keys.S),Key(Keys.D)-Key(Keys.A),held.Contains(Keys.Space));
 Record();
 acc-=1d/128;
 }
 bob+=(float)dt*p.Speed*.035f;
 }
 preview.yaw=-.02f;preview.x=-74;preview.y=12;preview.z=58;preview.pitch=-.35f;
 frames++;
 if(Lan.Now-fpsStart>=500){fps=(int)Math.Round(frames*1000d/(Lan.Now-fpsStart));fpsStart=Lan.Now;frames=0;}
 bool refresh=dirty||ui.Size!=ClientSize||Lan.Now-updated>(locked?50:300);
 if(refresh){PaintUi();dirty=false;updated=Lan.Now;}
 render.Title=page=="main"||page=="start"||page=="rooms"||page=="host"||page=="settings"&&p==null;render.Inventory=page=="inventory";render.Spectate=Target!=null;render.Ghost=p==null||watch?null:GhostAt(p.time);
 render.Frame(ClientSize,View(),map,cfg.Weapon,seq,(float)(now-anim),bob,others,refresh?ui:null,capture);
 }
 protected override void OnDeactivate(EventArgs e){if(locked){typing=false;Change("pause");}base.OnDeactivate(e);}
 protected override void OnFormClosed(FormClosedEventArgs e){LeaveRoom();Save();render?.Dispose();ui.Dispose();base.OnFormClosed(e);}
 protected override bool IsInputKey(Keys k)=>true;
 protected override void OnKeyDown(KeyEventArgs e){
 if(typing){
 if(e.KeyCode==Keys.Escape||e.KeyCode==Keys.Enter){
 if(e.KeyCode==Keys.Enter&&draft.Trim().Length>0)net?.Say(cfg.Nick,draft);
 typing=false;draft="";dirty=true;
 }
 return;
 }
 if(!held.Add(e.KeyCode))return;
 if(page=="main"&&edit==""&&e.KeyCode==Keys.Enter){Change("start");return;}
 if(e.KeyCode==Keys.F10){ToggleSync();return;}
 if(e.KeyCode==Keys.F11){ToggleFull();if(locked){Cursor.Clip=RectangleToScreen(ClientRectangle);Cursor.Position=Center;}return;}
 if(e.KeyCode==Keys.T&&locked&&net!=null){e.SuppressKeyPress=true;}
 if(e.KeyCode==Keys.Escape){
 if(edit!=""){edit="";dirty=true;return;}
 if(locked)Change("pause");else if(page=="pause")Change("game");else if(page=="rooms")LeaveRoom();else if(page is "inventory" or "host" or "start")Change("main");else if(page=="settings")Change(p==null?"main":"pause");
 return;
 }
 if(!locked&&page=="inventory"&&e.KeyCode==Keys.I){Change("main");return;}
 if(!locked&&page=="main"&&edit==""&&e.KeyCode==Keys.I){Change("inventory");return;}
 if(!locked&&((page!="main"&&page!="inventory")||edit!=""))return;
 if(e.KeyCode>=Keys.D1&&e.KeyCode<=Keys.D9)Equip(e.KeyValue-(int)Keys.D1);
 if(e.KeyCode==Keys.C)NextSkin();
 if(!locked)return;
 if(SessionKey(e.KeyCode))return;
 if(e.KeyCode==Keys.R&&!RoundActive){ResetRun();Animate(1);}
 if(e.KeyCode==Keys.Q&&!p.done)p.Spawn(false);
 if(e.KeyCode==Keys.F)Animate(cfg.Weapon==0?4:Random.Shared.Next(4,6));
 }
 protected override void OnKeyUp(KeyEventArgs e)=>held.Remove(e.KeyCode);
 protected override void OnKeyPress(KeyPressEventArgs e){
 if(typing){
 if(e.KeyChar=='\b'&&draft.Length>0)draft=draft[..^1];
 else if(!char.IsControl(e.KeyChar)&&draft.Length<70)draft+=e.KeyChar;
 dirty=true;return;
 }
 if(edit=="")return;
 string s=edit=="nick"?cfg.Nick:ip;
 if(e.KeyChar=='\b'){if(s.Length>0)s=s[..^1];}
 else if(e.KeyChar=='\r'){if(edit=="ip")Search();edit="";return;}
 else if(!char.IsControl(e.KeyChar)&&s.Length<(edit=="ip"?15:16)&&(edit=="nick"||char.IsAsciiDigit(e.KeyChar)||e.KeyChar=='.'))s+=e.KeyChar;
 if(edit=="nick")cfg.Nick=s;else ip=s;dirty=true;
 }
 void Search(){
 if(IPAddress.TryParse(ip,out var address)&&address.AddressFamily==AddressFamily.InterNetwork){net.Find(address);message="Yanıt veren oda listede görünecek.";}
 else message="Geçerli bir IPv4 adresi gir.";
 dirty=true;
 }
 Point Logical(Point a)=>a;
 protected override void OnMouseMove(MouseEventArgs e){
 if(locked)return;
 var next=Logical(e.Location);
 if(buttons.Any(b=>b.Area.Contains(next)!=b.Area.Contains(pointer)))dirty=true;
 pointer=next;
 }
 protected override void OnMouseDown(MouseEventArgs e){
 if(typing||watch&&locked)return;
 if(locked){Animate(e.Button==MouseButtons.Right?3:2);return;}
 edit="";dirty=true;pointer=Logical(e.Location);
 foreach(var b in buttons)if(b.Area.Contains(pointer)){b.Act();break;}
 }
}
