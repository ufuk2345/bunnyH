using System.Numerics;
partial class Window{
 record struct Sample(float X,float Y,float Z,float Angle);
 record struct Mark(float X,float Y,float Z,float Yaw,float Pitch,int Stage,int Cp,float Time);
 Mark? mark;
 readonly List<Sample> tape=new();
 Sample[] ghost=[];
 bool practice,watch,typing,offsetSpawn;
 int watched,round;
 string draft="",notice="";
 long noticeEnd;
 readonly Run camera=new([]);
 string TapePath=>Path.Combine(Path.GetDirectoryName(prefPath),$"ghost-v16-{map}.bin");
 void Hint(string s){notice=s;noticeEnd=Lan.Now+2100;dirty=true;}
 void BeginSession(){
 practice=watch=typing=false;round=watched=0;draft="";mark=null;ghost=[];ResetRun();
 try{
 using var r=new BinaryReader(File.OpenRead(TapePath));
 int count=r.ReadInt32();
 if(count<2||count>57600||r.BaseStream.Length!=4+count*16)return;
 ghost=Enumerable.Range(0,count).Select(_=>new Sample(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle())).ToArray();
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void ResetRun(){
 offsetSpawn=false;p.Spawn();p.Auto=cfg.Auto;tape.Clear();acc=0;
 }
 void Record(){
 if(practice||offsetSpawn||watch||!p.running)return;
 while(p.time*16>=tape.Count&&tape.Count<57600)tape.Add(new(p.x,p.y,p.z,p.yaw));
 if(!p.done||cfg.Best[map]>0&&cfg.Best[map]<=p.time)return;
 cfg.Best[map]=p.time;Save();
 if(tape.Count>=57600)return;
 ghost=tape.ToArray();if(test)return;
 try{
 using(var w=new BinaryWriter(File.Create(TapePath+".tmp"))){
 w.Write(ghost.Length);foreach(var a in ghost){w.Write(a.X);w.Write(a.Y);w.Write(a.Z);w.Write(a.Angle);}
 }
 File.Move(TapePath+".tmp",TapePath,true);
 }catch(Exception){Hint("Ghost diske kaydedilemedi");}
 }
 Racer GhostAt(float seconds){
 float index=seconds*16;
 if(!cfg.Ghost||index<0||index>=ghost.Length-1)return null;
 int j=(int)index;var a=ghost[j];var b=ghost[j+1];
 var v=new Vector3(a.X,a.Y,a.Z);var end=new Vector3(b.X,b.Y,b.Z);
 return new Racer("Ghost",Vector3.Distance(v,end)>130?v:Vector3.Lerp(v,end,index-j),a.Angle,0,0);
 }
 Racer Target=>!watch||others.Count==0?null:others[watched%others.Count];
 Run View(){
 if(Target is not Racer o)return p??preview;
 camera.x=o.Pos.X;camera.y=o.Pos.Y;camera.z=o.Pos.Z;camera.yaw=o.Yaw;camera.pitch=-.23f;camera.time=o.Time;camera.DropId=o.Drop;camera.DropAt=o.Trigger;
 return camera;
 }
 void RoundTick(){
 if(net==null||p==null)return;
 if(net.Round!=round){
 round=net.Round;ResetRun();mark=null;held.Clear();
 }
 if(RoundActive&&!Countdown&&!p.done){
 float elapsed=(Lan.Now-net.StartAt)*.001f;
 if(elapsed>p.time+.05f)p.time=elapsed;
 }
 if(watch&&others.Count==0){watch=false;Hint("İzlenecek oyuncu kalmadı");}
 }
 bool RoundActive=>net!=null&&net.Round>0;
 bool Countdown=>RoundActive&&net.StartAt>Lan.Now;
 bool SessionKey(Keys key){
 if(key==Keys.T&&net!=null){typing=true;draft="";held.Clear();dirty=true;return true;}
 if(key==Keys.F6&&net?.Host==true){net.Race();return true;}
 if(key==Keys.F7&&others.Count>0){
 watch=!watch;watched=0;if(!watch)ResetRun();dirty=true;return true;
 }
 if(watch){if(key==Keys.Space)watched++;return true;}
 if(key==Keys.G){cfg.Ghost=!cfg.Ghost;Hint(!cfg.Ghost?"Ghost kapalı":ghost.Length==0?"İlk rekorda Ghost kaydedilir":"Ghost açık");return true;}
 if(key==Keys.P&&net==null){practice=!practice;mark=null;ResetRun();Hint(practice?"Antrenman  •  Z kaydet   X dön":"Süreli koşu");return true;}
 if(practice&&key==Keys.Z&&p.ground&&!p.done){
 mark=new(p.x,p.y,p.z,p.yaw,p.pitch,p.stage,p.cp,p.time);Hint("Konum kaydedildi");return true;
 }
 if(practice&&key==Keys.X&&mark is Mark m){
 ResetRun();p.x=m.X;p.y=m.Y;p.z=m.Z;p.yaw=m.Yaw;p.pitch=m.Pitch;p.stage=m.Stage;p.cp=m.Cp;p.time=m.Time;return true;
 }
 return false;
 }
}
