using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Numerics;
record Racer(string Name,Vector3 Pos,float Yaw,int Stage,float Best,float Time=0,bool Done=false,bool Watching=false,byte Motion=0,byte Agent=0,int Drop=-1,float Trigger=0);
record Room(IPEndPoint Address,string Name,int Map,int Count,long Seen,int Ping=0);
class Lan:IDisposable{
 public const int Capacity=16;
 const int Port=47881,Magic=0x42485038;
 readonly Socket sock=new(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
 readonly byte[] input=new byte[1600];
 readonly Dictionary<IPEndPoint,(Racer Data,long Seen)> guests=new();
 public Dictionary<IPEndPoint,Room> Rooms=new();
 public List<Racer> Others=new();
 public bool Host;
 public IPEndPoint Server;
 public int Map;
 public long Last;
 long sent;
 public int Round;
 public long StartAt;
 public Queue<string> Chat=new();
 public long ChatAt;
 readonly Dictionary<IPEndPoint,long> spoken=new();
 public void Race(){if(Host){Round++;StartAt=Now+3500;sent=0;}}
 void Log(string line){
 ChatAt=Now;Chat.Enqueue(line);while(Chat.Count>4)Chat.Dequeue();
 if(Host)foreach(var ep in guests.Keys)Send(ep,6,w=>w.Write(line));
 }
 public void Say(string name,string line){
 line=line.Trim();if(line.Length is <1 or >70||line.Any(char.IsControl))return;
 if(Host)Log(name+" › "+line);else if(Server!=null)Send(Server,5,w=>w.Write(line));
 }
 public static long Now=>Environment.TickCount64;
 public Lan(bool hosting=false,int map=0){
 Host=hosting;Map=map;Last=Now;
 try{sock.EnableBroadcast=true;sock.Blocking=false;sock.Bind(new IPEndPoint(IPAddress.Any,Host?Port:0));}
 catch{sock.Dispose();throw;}
 }
 public void Dispose()=>sock.Dispose();
 void Send(IPEndPoint ep,byte kind,Action<BinaryWriter> write){
 using var ms=new MemoryStream();using var w=new BinaryWriter(ms);
 w.Write(Magic);w.Write(kind);write(w);
 try{sock.SendTo(ms.ToArray(),ep);}catch(SocketException){}
 }
 public void Find(IPAddress ip)=>Send(new(ip,Port),1,w=>w.Write(Now));
 public void Refresh(){sent=0;Find(IPAddress.Loopback);Find(IPAddress.Broadcast);}
 public void Join(Room room){Server=room.Address;Map=room.Map;Last=Now;sent=0;}
 static void Write(BinaryWriter w,Racer p){
 w.Write(p.Name);w.Write(p.Pos.X);w.Write(p.Pos.Y);w.Write(p.Pos.Z);w.Write(p.Yaw);w.Write((byte)p.Stage);w.Write(p.Best);w.Write(p.Time);w.Write(p.Done);w.Write(p.Watching);w.Write(p.Motion);w.Write(p.Agent);w.Write((sbyte)p.Drop);w.Write(p.Trigger);
 }
 static string Name(BinaryReader r){
 string s=r.ReadString();if(s.Length>16||s.Any(char.IsControl))throw new IOException();return s;
 }
 static Racer Read(BinaryReader r){
 var p=new Racer(Name(r),new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()),r.ReadSingle(),r.ReadByte(),r.ReadSingle(),r.ReadSingle(),r.ReadBoolean(),r.ReadBoolean(),r.ReadByte(),r.ReadByte(),r.ReadSByte(),r.ReadSingle());
 if(!(p.Pos.Length()<30000&&Math.Abs(p.Yaw)<100000&&p.Best>=0&&p.Best<1000000&&p.Agent<2&&p.Trigger>=0&&p.Trigger<1000000&&p.Motion<3&&p.Stage<=126&&p.Time>=0&&p.Time<1000000))throw new IOException();
 return p;
 }
 public void Tick(Racer me){
 long now=Now;
 foreach(var k in guests.Where(x=>now-x.Value.Seen>3000).Select(x=>x.Key).ToArray()){guests.Remove(k);spoken.Remove(k);}
 foreach(var k in Rooms.Where(x=>now-x.Value.Seen>3500).Select(x=>x.Key).ToArray())Rooms.Remove(k);
 for(int i=0;i<80;i++){
 try{
 if(sock.Available==0)break;
 EndPoint from=new IPEndPoint(IPAddress.Any,0);
 int n=sock.ReceiveFrom(input,ref from);var ep=(IPEndPoint)from;
 using var r=new BinaryReader(new MemoryStream(input,0,n));
 if(r.ReadInt32()!=Magic)continue;
 switch(r.ReadByte()){
 case 1 when Host:Send(ep,2,w=>{w.Write(me.Name);w.Write((byte)Map);w.Write((byte)(1+guests.Count));if(r.BaseStream.Length-r.BaseStream.Position>=8)w.Write(r.ReadInt64());});break;
 case 2 when !Host&&Server==null&&ep.Port==Port:
 var room=new Room(ep,Name(r),r.ReadByte(),r.ReadByte(),now,r.BaseStream.Length-r.BaseStream.Position>=8?(int)Math.Clamp(now-r.ReadInt64(),0,9999):-1);
 if(room.Map<8&&Rooms.Count<64)Rooms[ep]=room;break;
 case 3 when Host:
 if(r.ReadByte()==Map&&(guests.ContainsKey(ep)||guests.Count<Capacity-1))guests[ep]=(Read(r),now);break;
 case 5 when Host&&guests.TryGetValue(ep,out var guest):
 if(now-spoken.GetValueOrDefault(ep)>450){spoken[ep]=now;Say(guest.Data.Name,r.ReadString());}break;
 case 6 when !Host&&ep.Equals(Server):
 string line=r.ReadString();if(line.Length<=90&&!line.Any(char.IsControl))Log(line);break;
 case 4 when ep.Equals(Server):
 if(r.ReadByte()!=Map)break;
 int round=r.ReadInt32(),delay=r.ReadInt32();
 int count=r.ReadByte();if(count>=Capacity)break;
 List<Racer> list=new();for(int j=0;j<count;j++)list.Add(Read(r));
 if(round>Round){Round=round;StartAt=now+Math.Clamp(delay,-3600000,4000);}
 Others=list;Last=now;break;
 }
 }catch(SocketException){break;}catch(IOException){}catch(FormatException){}
 }
 if(Host)Others=guests.Values.Select(x=>x.Data).ToList();
 if(!Host&&Server==null){
 if(now-sent>1000){sent=now;Find(IPAddress.Broadcast);Find(IPAddress.Loopback);}
 return;
 }
 if(now-sent<32)return;sent=now;
 if(Host){
 foreach(var k in guests.Keys)Send(k,4,w=>{
 w.Write((byte)Map);w.Write(Round);w.Write((int)(StartAt-now));w.Write((byte)guests.Count);Write(w,me);
 foreach(var pair in guests)if(!pair.Key.Equals(k))Write(w,pair.Value.Data);
 });
 }else Send(Server,3,w=>{w.Write((byte)Map);Write(w,me);});
 }
}
