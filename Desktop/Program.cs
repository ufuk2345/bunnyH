using System.Numerics;
static class Program{
 [System.Runtime.InteropServices.DllImport("shell32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,ExactSpelling=true)]
 static extern int SetCurrentProcessExplicitAppUserModelID(string id);
 public static int Slot;
 public static bool JoinLocal,Pair;
 static Mutex Reserve(){
 for(int i=1;i<=Lan.Capacity;i++){
 var m=new Mutex(false,"Local\\bunnyH.v16.profile"+i,out bool fresh);
 if(fresh){Slot=i;return m;}m.Dispose();
 }
 throw new Exception("16 oyuncu penceresi açık.");
 }
 [STAThread]static int Main(string[] args){
 bool test=args.Contains("--test");
 try{
 SetCurrentProcessExplicitAppUserModelID("bunnyH.Desktop.v16");
 using var profile=test?null:Reserve();
 JoinLocal=args.Contains("--guest");Pair=args.Contains("--pair");
 Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
 Application.EnableVisualStyles();
 using var window=new Window(test);
 if(!test&&!Pair)window.Show();
 window.Init();
 if(Pair)return window.PairTest();
 if(test){File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"check.txt"),"Window icon OK / 582 transitions and timed obstacles OK / OpenGL OK / 9 weapons (8 butterfly actions, 6 each for others), 8 maps, 6 ramps, 48 cistern jumps, 6 skins OK / collision, discovery, countdown and chat OK / 1 host + 15 clients, 17th refused, replacement joined OK");return 0;}
 bool precise=GL.timeBeginPeriod(1)==0;
 try{while(!window.IsDisposed){
 long start=System.Diagnostics.Stopwatch.GetTimestamp();
 Application.DoEvents();
 if(window.IsDisposed)break;
 window.Tick();
 if(window.WindowState==FormWindowState.Minimized)Thread.Sleep(20);
 else if(precise){
 double remaining=(window.Playing?window.FrameMs:16.66)-System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
 if(remaining>=1)Thread.Sleep((int)remaining);
 }
 }}finally{if(precise)GL.timeEndPeriod(1);}
 return 0;
 }catch(Exception e){
 if(test)File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"check.txt"),e.ToString());
 else if(Pair)Console.Error.WriteLine(e);else MessageBox.Show(e.Message,"bunnyH");
 return 1;
 }
 }
}
static class Tests{
 public static void Check(Pad[][] tracks){
 var src=new Pad(0,0,0,90,90,0,0);
 foreach(int k in new[]{-1,-2,74}){
 var dst=src with{Y=180,Hazard=k};
 if(Device.Between(src,dst,.43f).Hit(0,90,40)||!Device.Between(src,dst,k==-2?1.16f:2).Hit(0,90,40))throw new Exception("device "+k);
 }
 var drop=new Run([src,src with{Y=180,Kind=6},src with{Y=360}]);drop.Spawn();drop.y=180;drop.running=true;
 for(int j=0;j<100;j++)drop.Step(0,0,false);
 if(drop.z>=-5||drop.ground)throw new Exception("falling pad");
 var blocks=new Pad[]{new(0,0,0,180,160,0,0),new(0,180,0,80,80,0,0)};
 blocks[0].Walls=[new Solid(0,44,155,140,12,180),new Solid(0,0,110,145,56,20)];
 var check=new Run(blocks);check.Spawn();
 for(int i=0;i<80;i++){
 check.Step(1,0,true);
 if(check.y>26.01f||check.z>18.01f)throw new Exception("wall or ceiling collision");
 }
 check.Spawn();check.ground=false;check.y=110;check.z=-30;check.vy=690;
 for(int i=0;i<8;i++)check.Step(0,0,false);
 if(check.y>128.01f)throw new Exception("platform side");
 List<string> errors=new();foreach(var pads in tracks){
 var p=new Run(pads);
 for(int j=0;j<pads.Length-1;j++){
 if(pads[j].Slope!=0||pads[j].Kind==1)continue;
 if(pads[j+1].Slope!=0){
  foreach(bool jump in new[]{true,false}){
   p.Spawn();p.cp=j;p.Spawn(false);
   bool hit=false,launched=false;
   for(int f=0;f<520&&p.stage!=j+3;f++){
    p.Step(1,0,jump);hit|=p.Sliding;launched|=p.stage==j+2&&!p.ground&&p.vz>0;
   }
   if(!hit||!launched||p.stage!=j+3)throw new Exception($"Ramp {j} {jump} {p.stage} {p.y} {p.z}");
  }
  continue;
 }
 p.Spawn();p.stage=j;var t=pads[j].At(0);var n=pads[j+1].At(.65f);p.x=t.X;p.y=t.Y;p.z=t.Z;p.yaw=MathF.Atan2(n.X-t.X,n.Y-t.Y);
 for(int i=0;i<128&&p.stage!=j+1;i++)p.Step(1,0,true);
 if(p.stage!=j+1)errors.Add($"jump {j}/{pads.Length} pos {p.x:F1} {p.y:F1} {p.z:F1} target {n.X:F1} {n.Y:F1} {n.Z:F1}");
 }
 if(!p.done)errors.Add("finish "+pads.Length);
 p.Spawn();p.z=-245;p.cp=6;p.Step(0,0,false);
 if(p.stage!=6||p.falls!=1)throw new Exception("spawn");
 }
 if(errors.Count>0)throw new Exception(string.Join("\n",errors));
 CheckCapacity();
 using var h=new Lan(true,7);using var a=new Lan();using var b=new Lan();
 var player=new Racer("Çağrı",new(10,20,30),.1f,108,28,Agent:1,Drop:3,Trigger:1.5f);
 for(int j=0;j<180;j++){
 h.Tick(player);a.Tick(player with{Name="Ufuk"});b.Tick(player with{Name="Efe"});
 foreach(var client in new[]{a,b})if(client.Server==null&&client.Rooms.Values.FirstOrDefault(r=>System.Net.IPAddress.IsLoopback(r.Address.Address)) is Room room)client.Join(room);
 if(a.Others.Count==2&&b.Others.Count==2&&a.Others[0]==player&&a.Others[1].Name=="Efe"&&b.Others[1].Name=="Ufuk"&&a.Map==7){
 if(h.Round==0){h.Race();a.Say("Ufuk","Deneme");}
 if(b.Round==1&&b.Chat.Contains("Ufuk › Deneme"))return;
 }
 Thread.Sleep(10);
 }
 throw new Exception("LAN discovery/sync");
 }

 static void CheckCapacity(){
 using var host=new Lan(true,1);
 var peers=Enumerable.Range(0,Lan.Capacity).Select(i=>new Lan()).ToArray();
 var racers=Enumerable.Range(0,17).Select(i=>new Racer($"Oyuncu {i}",new(i*30,10,i),.1f,i,0,Agent:(byte)(i%2))).ToArray();
 var endpoint=new System.Net.IPEndPoint(System.Net.IPAddress.Loopback,47881);
 try{
 int phase=0;
 long until=Lan.Now+10000;
 while(Lan.Now<until){
 host.Tick(racers[0]);
 for(int i=0;i<peers.Length;i++){
 if(phase>=3&&i==0)continue;
 var c=peers[i];c.Tick(racers[i+1]);
 if(c.Server==null&&c.Rooms.TryGetValue(endpoint,out var room)){
 if(i<15)c.Join(room);
 else if(phase==1&&room.Count==16){c.Join(room);phase=2;}
 }
 }
 if(phase==0&&host.Others.Count==15&&peers.Take(15).All(c=>c.Others.Count==15)){
 for(int i=0;i<15;i++)if(!peers[i].Others.ToHashSet().SetEquals(racers.Take(16).Where((r,j)=>j!=i+1)))throw new Exception("Missing participant "+i);
 host.Race();peers[14].Say(racers[15].Name,"Merhaba");phase=1;peers[15].Find(System.Net.IPAddress.Loopback);
 }
 if(phase==2&&peers.Take(15).All(c=>c.Round==1&&c.Chat.Any(t=>t.EndsWith("Merhaba")))){
 for(int i=0;i<6;i++){
 peers[15].Tick(racers[16]);host.Tick(racers[0]);Thread.Sleep(10);
 }
 if(peers[15].Others.Count!=0||host.Others.Contains(racers[16])||host.Others.Count!=15)throw new Exception("Capacity exceeded");
 phase=3;
 }
 if(phase==3&&host.Others.Count==15&&host.Others.Contains(racers[16])&&peers.Skip(1).All(c=>c.Others.Count==15&&!c.Others.Contains(racers[1])&&c.Round==1))return;
 Thread.Sleep(5);
 }
 throw new Exception("16 player LAN timeout "+phase);
 }finally{foreach(var peer in peers)peer.Dispose();}
 }
}
