using System.Numerics;
using static GL;
using static System.MathF;
unsafe partial class Render{
 readonly Prefs cfg;
 public static readonly string[] Skins=["Orijinal","Kutup Işığı","Gün Batımı","Mercan","Zümrüt","Prizma"];
 static readonly int[][] tones=[
 [],[0x291972,0x572dff,0xff38d4,0x16deff,0x86fff3],
 [0x42187c,0xdc176e,0xff5221,0xffca36,0xfff0ac],
 [0x300c27,0xa3073a,0xff3752,0xffbeb0],
 [0x061f32,0x056d66,0x02e69e,0xceffc2],
 [0xff3759,0xffaa16,0xffed56,0x22ffd2,0x2684ff,0xa02cff,0xff3759]];
 readonly Dictionary<int,(int W,int H,byte[] RGB)> blades=new();
 readonly Dictionary<(int,int),int> variants=new();
 readonly Dictionary<int,(int W,int H,byte[] RGB)> gloveData=new();
 int GloveTexture(int id){
 if(cfg.Glove==0)return id;
 var key=(id,-cfg.Glove);
 if(variants.TryGetValue(key,out int handle))return handle;
 var (w,h,src)=gloveData[id];var pixels=new byte[src.Length];
 var dye=dyes[cfg.Glove];
 for(int k=0;k<src.Length;k+=3){
 float l=(src[k]+2*src[k+1]+src[k+2])*.25f;
 float edge=Max(0,l-120)*.65f;
 float gain=Min(220,l*2.35f);
 pixels[k]=(byte)Min(255,gain*dye.X+edge);
 pixels[k+1]=(byte)Min(255,gain*dye.Y+edge);
 pixels[k+2]=(byte)Min(255,gain*dye.Z+edge);
 }
 handle=next++;Bind(handle);
 fixed(byte* ptr=pixels)if(gluBuild2DMipmaps(T,3,w,h,6407,Byte,(nint)ptr)!=0)throw new IOException("Eldiven");
 glTexParameteri(T,10241,9987);
 return variants[key]=handle;
 }
 int FinishTexture(int id){
 if(cfg.Skin==0)return id;
 var key=(id,cfg.Skin);
 if(variants.TryGetValue(key,out int handle))return handle;
 var (w,h,src)=blades[id];var pixels=new byte[src.Length];
 var palette=tones[cfg.Skin];
 for(int y=0,k=0;y<h;y++)for(int x=0;x<w;x++,k+=3){
 float a=(float)x/w,b=(float)y/h;
 float wave=Sin(18*a+9*b+2*Sin(11*b))+0.45f*Sin(41*b-22*a);
 float t=.5f+.49f*Sin(5*a+3*b+.48f*wave);
 float u=t*(palette.Length-1);
 int n=(int)u;
 float light=.32f+(src[k]+src[k+1]*2+src[k+2])*.0016f;
 for(int c=0;c<3;c++){
 int shift=16-8*c;
 float lo=(palette[n]>>shift)&255,hi=(palette[n+1]>>shift)&255;
 pixels[k+c]=(byte)Min(255,(lo+(hi-lo)*(u-n))*light+src[k+c]*.09f);
 }}
 handle=next++;Bind(handle);
 fixed(byte* ptr=pixels)if(gluBuild2DMipmaps(T,3,w,h,6407,Byte,(nint)ptr)!=0)throw new IOException("Kaplama");
 glTexParameteri(T,10241,9987);
 return variants[key]=handle;
 }
 // Approximate a bright horizon and a narrow overhead light in reflected view space.
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glDepthFunc(int func);
 float[] highlight=[];
 void Gloss(Mesh m){
 var a=m.Data;var ids=m.Indices;
 if(highlight.Length!=a.Length/2)highlight=new float[a.Length/2];
 Vector3 Point(int i)=>new(a[i*6],a[i*6+1],a[i*6+2]);
 for(int j=0;j<ids.Length;j+=3){
 var p=Point(ids[j]);var n=Vector3.Cross(Point(ids[j+1])-p,Point(ids[j+2])-p);
 if(n.LengthSquared()<1e-14f)continue;
 var r=Vector3.Reflect(Vector3.Normalize(p),Vector3.Normalize(n));
 float f=cfg.Shine==2?1:.42f;
 float sky=Max(0,r.Y)*.19f;
 float strip=Max(0,1-Abs(r.Y+.23f*r.X-.17f)*5);
 float glow=f*(sky+.47f*strip*strip+.05f);
 for(int k=0;k<3;k++){
 int offset=ids[j+k]*3;
 highlight[offset]=glow*.78f;highlight[offset+1]=glow*.91f;highlight[offset+2]=glow;
 }}
 glDepthFunc(514);glDisable(T);glEnable(3042);glBlendFunc(1,1);glEnableClientState(Color);
 fixed(float* v=a)fixed(float* c=highlight)fixed(int* ix=ids){
 glVertexPointer(3,Float,24,(nint)v);glColorPointer(3,Float,12,(nint)c);
 glDrawElements(4,ids.Length,5125,(nint)ix);
 }
 glDisableClientState(Color);glBlendFunc(770,771);glDisable(3042);glEnable(T);glDepthFunc(513);glColor4f(1,1,1,1);
 }
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glScalef(float x,float y,float z);
 static readonly float[] floorQuad=[-1,-1,0,0,0, 1,-1,0,1,0, 1,1,0,1,1, -1,-1,0,0,0, 1,1,0,1,1, -1,1,0,0,1];
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glPolygonOffset(float factor,float units);
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glDepthMask(byte flag);
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glStencilFunc(int func,int reference,uint mask);
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glStencilOp(int fail,int depthFail,int pass);
 static readonly float[] contact=Enumerable.Range(0,24).SelectMany(i=>{
 float angle=i*PI/12,next=(i+1)*PI/12;
 return new float[]{0,0,0,0,0,Cos(angle),Sin(angle),0,0,0,Cos(next),Sin(next),0,0,0};
 }).ToArray();
 void Details(int map,Run p){
 glDisableClientState(Color);glBindTexture(T,1);
 void Plane(float x,float y,float z,float w,float h){
 glPushMatrix();glTranslatef(x,y,z);glScalef(w*.5f,h*.5f,1);Draw(floorQuad,5);glPopMatrix();
 }
 void Cuboid(float x,float y,float z,float w,float h,float d,float r,float g,float b){
 glPushMatrix();glTranslatef(x,y,z);
 glColor4f(r,g,b,1);Plane(0,0,d/2,w,h);Plane(0,0,-d/2,w,h);
 glRotatef(90,1,0,0);
 glColor4f(r*.86f,g*.86f,b*.86f,1);Plane(0,0,h/2,w,d);Plane(0,0,-h/2,w,d);
 glRotatef(90,0,1,0);glColor4f(r*.61f,g*.61f,b*.61f,1);
 Plane(0,0,w/2,h,d);Plane(0,0,-w/2,h,d);glPopMatrix();
 }
 var pads=Tracks[map];
 for(int i=0;i<pads.Length;i++){
 var pad=pads[i];
 if(Abs(pad.Y-p.y)>3500)continue;
 var t=p.Position(pad,i);
 if(t.Hazard!=0){
 var a=Device.Between(pads[i-1],t,p.time);
 glPushMatrix();glTranslatef(a.X,a.Y,a.Z);glRotatef(Atan2(a.S,a.C)*180/PI,0,0,1);
 if(a.Kind>0){
 float lift=a.Open*130;
 if(lift<130){
 Cuboid(0,0,77+lift/2,a.Kind,10,130-lift,.23f,.31f,.36f);
 for(float z=23+lift;z<141;z+=12)Cuboid(0,0,z,a.Kind,11,2,.43f,.52f,.58f);
 Cuboid(0,0,14+lift,a.Kind,12,4,1,.28f,.09f);
 }
 }else if(a.Kind==-1){
 Cuboid(0,0,154,182,17,14,.15f,.23f,.28f);
 Cuboid(0,0,154,46,18,5,1-a.Open,.2f+.75f*a.Open,.2f);
 for(int sign=-1;sign<=1;sign+=2){
 Cuboid(sign*84,0,68,11,16,161,.16f,.24f,.31f);
 float w=79*(1-a.Open);
 if(w>.1f){
 Cuboid(sign*(79-w/2),0,73,w,10,146,.27f,.36f,.4f);
 for(int j=0;j<5;j++)Cuboid(sign*(79-w/2),0,15+j*29,w,11,2,.13f,.18f,.21f);
 Cuboid(sign*(79-w+1),0,73,3,12,146,1,.38f,.1f);
 }
 }
 }else{
 Cuboid(-71,0,-48,11,11,228,.17f,.23f,.28f);
 glTranslatef(-71,0,66);glRotatef(-a.Angle*180/PI,0,1,0);
 Cuboid(0,0,0,14,10,134,.96f,.21f,.08f);
 for(int j=-3;j<=3;j++)Cuboid(0,0,j*18,15,11,7,1,.81f,.35f);
 Cuboid(0,0,0,21,17,21,.16f,.22f,.26f);
 }
 glPopMatrix();
 }
 if(t.Kind is 2 or 3 or 6){
 glColor4f(.38f,.48f,.57f,1);Plane(t.X,t.Y,t.Z-20,t.W,t.H);
 glPushMatrix();glTranslatef(t.X,t.Y,t.Z-10);glRotatef(90,1,0,0);
 glColor4f(.08f,.23f,.32f,1);
 for(int sign=-1;sign<=1;sign+=2)Plane(0,0,sign*t.H/2,t.W,20);
 glRotatef(90,0,1,0);
 for(int sign=-1;sign<=1;sign+=2)Plane(0,0,sign*t.W/2,20,t.H);
 glPopMatrix();
 if(t.Kind==6)glColor4f(1,.22f,.06f,1);else glColor4f(.16f,.92f,1,1);Plane(t.X,t.Y,t.Z,t.W,t.H);
 glColor4f(.32f,.43f,.52f,1);Plane(t.X,t.Y,t.Z+.22f,t.W-9,t.H-9);
 if(t.Kind==6)glColor4f(1,.52f,.13f,1);else glColor4f(.43f,1,1,1);
 for(int k=-1;k<=1;k++)Plane(t.X,t.Y+k*9,t.Z+.45f,26,3);
 }
 if(cfg.Shadow==0||t.Kind==1||t.Slope!=0||Abs(t.Y-p.y)>1800)continue;
 float floor=map<3?-135:-175;
 glEnable(2960);glStencilFunc(514,0,255);glStencilOp(7680,7680,7682);
 glDepthMask(0);glEnable(32823);glPolygonOffset(-1,-3);glEnable(3042);
 glColor4f(.035f,.055f,.1f,cfg.Shadow==2?.24f:.15f);
 if(map!=5)Plane(t.X-28,t.Y,floor,t.W+56,t.H-3);
 if(cfg.Shadow==2){
 glColor4f(.04f,.05f,.08f,.13f);
 if(map!=5)Plane(t.X-28,t.Y,floor,t.W+66,t.H+7);
 if(Abs(p.x-t.X)<t.W/2-14&&Abs(p.y-t.Y)<t.H/2-9&&t.Slope==0&&p.z>=t.Z-1){
 glColor4f(.02f,.03f,.06f,.23f);glPushMatrix();glTranslatef(p.x,p.y,t.Z+.52f);glScalef(13,8,1);Draw(contact,5);glPopMatrix();
 }}
 glDisable(3042);glDisable(2960);glDisable(32823);glDepthMask(1);
 }
 glColor4f(1,1,1,1);glEnableClientState(Color);
 }
}
