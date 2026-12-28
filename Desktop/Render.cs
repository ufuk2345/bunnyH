using System.Numerics;
using System.Drawing.Imaging;
using static GL;
using static System.MathF;
unsafe partial class Render:IDisposable{
 readonly nint hwnd,dc,rc;
 [System.Runtime.InteropServices.DllImport("opengl32",ExactSpelling=true)]
 static extern nint wglGetProcAddress(string name);
 delegate int SwapInterval(int interval);
 SwapInterval swap;
 public bool CanSync=>swap!=null;
 public void Sync(bool on)=>swap?.Invoke(on?1:0);
 const int T=3553,Depth=2929,Color=32886,Float=5126,Bgra=32993,Byte=5121;
 int next=1,uiWidth,uiHeight;
 public static readonly string[] Names=["Kelebek","Klasik","Karambit","M9 Bayonet","Bowie","Stiletto","Skeleton","Huntsman","Bayonet"];
 readonly int[] flipParents;
 readonly Matrix4x4[] bones=new Matrix4x4[256];
 readonly Dictionary<Mesh[],int> lists=new();
 record Mesh(int Tex,float[] Data,float[] Source=null,int[] Indices=null);
 record Knife(Mesh[] Parts,float[][][] Seqs,int[] Rates);
 Mesh[] sky,player;Mesh[][][][] actors=[new Mesh[3][][],new Mesh[3][][]];public bool Title;
 readonly Mesh[][] horizons=new Mesh[8][];
 static Mesh[] Horizon(int map){
 var (top,mid,low)=map switch{
 4=>(0x10102c,0x524299,0xe467aa),
 7=>(0x240e21,0xa33b32,0xff8632),
 6=>(0x26415a,0x7092a7,0xdbe4e5),
 _=>(0x1974c4,0x81caf5,0xf1fbff)
 };
 var data=new List<float>();
 void Vertex(float x,float y,float z,int rgb){
 data.AddRange([x,y,z,0,0,(rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f]);
 }
 for(int i=0;i<48;i++){
 float a=i*PI/24,b=(i+1)*PI/24;
 float x=3100*Sin(a),y=3100*Cos(a),u=3100*Sin(b),v=3100*Cos(b);
 void Strip(float h,float k,int c,int d){
 Vertex(x,y,h,c);Vertex(u,v,h,c);Vertex(x,y,k,d);
 Vertex(u,v,h,c);Vertex(u,v,k,d);Vertex(x,y,k,d);
 }
 Strip(-3200,0,mid,low);Strip(0,950,low,mid);Strip(950,3200,mid,top);
 foreach(int sign in new[]{-1,1}){
 int color=sign==1?top:mid;
 Vertex(0,0,sign*3200,color);Vertex(x,y,sign*3200,color);Vertex(u,v,sign*3200,color);
 }
 }
 return [new Mesh(1,data.ToArray())];
 }
 Mesh[][] world=new Mesh[8][];
 Knife[] knives=new Knife[Names.Length];
 public Pad[][] Tracks=new Pad[8][];
 public Render(nint handle,Prefs prefs){
 cfg=prefs;
 hwnd=handle;dc=GetDC(hwnd);
 byte[] pf=new byte[40];pf[0]=40;pf[2]=1;pf[4]=37;pf[9]=32;pf[23]=24;pf[24]=8;
 if(!SetPixelFormat(dc,ChoosePixelFormat(dc,pf),pf)||!wglMakeCurrent(dc,rc=wglCreateContext(dc)))throw new Exception("OpenGL başlatılamadı.");
 var ext=wglGetProcAddress("wglSwapIntervalEXT");
 if(ext!=0&&ext!=1&&ext!=2&&ext!=3&&ext!=-1)swap=System.Runtime.InteropServices.Marshal.GetDelegateForFunctionPointer<SwapInterval>(ext);
 glEnable(T);glEnableClientState(32884);glEnableClientState(32888);
 glBlendFunc(770,771);glPixelStorei(3317,1);
 glFogfv(2918,[.84f,.79f,.70f,1]);glFogf(2917,2048);glFogf(2914,.00042f);
 using var b=new BinaryReader(File.OpenRead(Path.Combine(AppContext.BaseDirectory,"Data","arena.bin")));
 int I()=>b.ReadInt32();float F()=>b.ReadSingle();
 float[] Values(int n){var a=new float[n];b.BaseStream.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(a.AsSpan()));return a;}
 float anisotropy=1;
 if(System.Runtime.InteropServices.Marshal.PtrToStringAnsi(glGetString(7939))?.Contains("GL_EXT_texture_filter_anisotropic")==true)
 glGetFloatv(34047,out anisotropy);
 int countWorld=worldCount=I();maxFilter=anisotropy;
 int Texture(bool blade=false,bool glove=false){
 int w=I(),h=I(),id=next++;byte[] data=b.ReadBytes(w*h*3);
 if(blade)blades[id]=(w,h,data);if(glove)gloveData[id]=(w,h,data);
 Bind(id);
 fixed(byte* p=data){if(gluBuild2DMipmaps(T,3,w,h,6407,Byte,(nint)p)!=0)throw new Exception("Doku yüklenemedi.");}
 glTexParameteri(T,10241,9987);if(anisotropy>1&&id<=countWorld)glTexParameterf(T,34046,Min(8,anisotropy));
 return id;
 }
 Mesh[] Scene(bool shade){
 var group=new Mesh[I()];
 for(int j=0;j<group.Length;j++){
 int id=I()+1;float r=F(),g=F(),blue=F();
 var v=Values(I());var a=new float[v.Length/6*8];
 for(int k=0,h=0;k<v.Length;k+=6,h+=8){
 Array.Copy(v,k,a,h,5);
 float light=v[k+5];
 if(shade){
 light*=.87f+.13f*Math.Clamp((v[k+2]+160)/160,0,1);
 }
 a[h+5]=r*light;a[h+6]=g*light;a[h+7]=blue*light;
 }
 group[j]=new Mesh(id,a);
 }
 return group;
 }
 int count=countWorld;while(count-->0)Texture();
 sky=Scene(false);foreach(var actor in actors)for(int m=0;m<3;m++)actor[m]=Enumerable.Range(0,I()).Select(_=>Scene(false)).ToArray();player=actors[cfg.Agent][0][0];
 for(int i=0;i<Tracks.Length;i++){
 Tracks[i]=Enumerable.Range(0,I()).Select(_=>new Pad(F(),F(),F(),F(),F(),F(),(int)F(),F(),(int)F())).ToArray();
 world[i]=Scene(true);
 Tracks[i][0].Walls=Enumerable.Range(0,I()).Select(_=>new Solid(F(),F(),F(),F(),F(),F())).ToArray();
 Tracks[i][0].Floating=i==5;
 }
 if(I()!=Names.Length)throw new IOException();
 for(int i=0;i<Names.Length;i++){
 var parts=new Mesh[I()];
 if(i==0)flipParents=Enumerable.Range(0,I()).Select(_=>I()).ToArray();
 for(int j=0;j<parts.Length;j++){
 int id=Texture(j==parts.Length-1,j==1);var src=Values(I());var indices=new int[I()];b.BaseStream.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(indices.AsSpan()));
 parts[j]=new Mesh(id,(float[])src.Clone(),src,indices);
 }
 var seq=new float[i==0?8:6][][];var rates=new int[seq.Length];
 for(int j=0;j<seq.Length;j++){
 rates[j]=I();
 int n=I(),size=I();seq[j]=Enumerable.Range(0,n).Select(_=>Values(size)).ToArray();
 }
 knives[i]=new(parts,seq,rates);
 }
 using(var stream=typeof(Render).Assembly.GetManifestResourceStream("pool.png"))
 using(var bg=new Bitmap(stream)){
 Bind(997);
 var pixels=bg.LockBits(new(Point.Empty,bg.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
 glTexImage2D(T,0,4,bg.Width,bg.Height,0,Bgra,Byte,pixels.Scan0);
 bg.UnlockBits(pixels);
 }
 Bind(999);glTexParameteri(T,10241,9728);glTexParameteri(T,10240,9728);
 }
 static void Bind(int id){
 glBindTexture(T,id);glTexParameteri(T,10241,9729);glTexParameteri(T,10240,9729);
 }
 static void Draw(float[] a,int stride){
 fixed(float* p=a){
 glVertexPointer(3,Float,stride*4,(nint)p);glTexCoordPointer(2,Float,stride*4,(nint)(p+3));
 if(stride==8)glColorPointer(3,Float,32,(nint)(p+5));
 glDrawArrays(4,0,a.Length/stride);
 }}
 void Group(Mesh[] group){
 if(lists.TryGetValue(group,out var id)){glCallList(id);return;}
 id=lists.Count+1;lists.Add(group,id);glNewList(id,4865);
 foreach(var m in group){glBindTexture(T,m.Tex);Draw(m.Data,8);}
 glEndList();
 }
 public bool Inventory,Spectate,ShowHands;
 public float Spin;
 public Racer Ghost;
 public static readonly string[] Gloves=["Grafit","Safir","Kızıl","Nane","Mor"];
 static readonly Vector3[] dyes=[Vector3.One,new(.2f,.56f,1),new(1,.17f,.24f),new(.17f,1,.68f),new(.82f,.29f,1)];
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glClearColor(float r,float g,float b,float a);
 void Hands(int weapon,int action,float time,float bob){
 bool isolated=Inventory&&!ShowHands;if(isolated){action=0;time=bob=0;}
 var k=knives[weapon];
 if(action>=k.Seqs.Length)action=0;
 float sample=Max(time,0)*k.Rates[action];
 var seq=k.Seqs[action];
 if(action!=0&&sample>=seq.Length){sample=(sample-seq.Length)*k.Rates[0]/k.Rates[action];seq=k.Seqs[0];}
 int index=(int)sample%seq.Length;
 float fraction=sample-Floor(sample);
 var a=System.Runtime.InteropServices.MemoryMarshal.Cast<float,Matrix4x4>(seq[index].AsSpan());
 var b=System.Runtime.InteropServices.MemoryMarshal.Cast<float,Matrix4x4>((index+1<seq.Length?seq[index+1]:k.Seqs[0][0]).AsSpan());
 for(int i=0;i<a.Length;i++){
 var q=Quaternion.Slerp(Quaternion.CreateFromRotationMatrix(a[i]),Quaternion.CreateFromRotationMatrix(b[i]),fraction);
 bones[i]=Matrix4x4.CreateFromQuaternion(q);
 bones[i].Translation=Vector3.Lerp(a[i].Translation,b[i].Translation,fraction);
 if(weapon==0&&flipParents[i]>=0)bones[i]*=bones[flipParents[i]];
 }
 glClear(256);glLoadIdentity();glTranslatef(-Sin(bob)*.23f,Cos(bob*2)*.18f-.35f,0);
 glDisableClientState(Color);glColor4f(1,1,1,1);
 foreach(var m in k.Parts){
 var v=m.Source;var dst=m.Data;
 for(int j=0;j<v.Length;j+=6){
 var pos=Vector3.Transform(new Vector3(v[j],v[j+1],v[j+2]),bones[(int)v[j+5]]);
 dst[j]=-pos.Y;dst[j+1]=pos.Z;dst[j+2]=-pos.X;
 }
 bool blade=m==k.Parts[^1];if(isolated&&!blade)continue;
 if(isolated){
 Vector3 lo=new(float.MaxValue),hi=new(float.MinValue);
 for(int i=0;i<dst.Length;i+=6){
 Vector3 pt=new(dst[i],dst[i+1],dst[i+2]);lo=Vector3.Min(lo,pt);hi=Vector3.Max(hi,pt);
 }
 var center=(lo+hi)*.5f;
 var rot=Matrix4x4.CreateRotationY((Spin-12)*PI/180)*Matrix4x4.CreateRotationZ(.38f);
 for(int i=0;i<dst.Length;i+=6){
 Vector3 pt=new(dst[i],dst[i+1],dst[i+2]);
 var q=Vector3.Transform((pt-center)*(22/Vector3.Distance(lo,hi)),rot);
 dst[i]=q.X+8;dst[i+1]=q.Y;dst[i+2]=q.Z-23;
 }
 }
 bool glove=m==k.Parts[1];
 glColor4f(1,1,1,1);glBindTexture(T,blade?FinishTexture(m.Tex):glove?GloveTexture(m.Tex):m.Tex);
 fixed(float* data=dst)fixed(int* ids=m.Indices){
 glVertexPointer(3,Float,24,(nint)data);glTexCoordPointer(2,Float,24,(nint)(data+3));
 glDrawElements(4,m.Indices.Length,5125,(nint)ids);
 }
 if(blade&&cfg.Shine>0)Gloss(m);
 }
 }
 int worldCount,filter=-1,copyW,copyH;
 float maxFilter;
 public string Shot;
 static readonly float[] upright=[-1,-1,0,0,0, 1,-1,0,1,0, 1,1,0,1,1, -1,-1,0,0,0, 1,1,0,1,1, -1,1,0,0,1];
 static readonly float[] quad=[-1,1,0,0,0, -1,-1,0,0,1, 1,-1,0,1,1, -1,1,0,0,0, 1,-1,0,1,1, 1,1,0,1,0];
 public void Frame(Size size,Run p,int map,int weapon,int seq,float elapsed,float bob,List<Racer> others,Bitmap overlay,bool capture=false){
 int w=size.Width,h=size.Height;
 if(filter!=cfg.Detail){
 filter=cfg.Detail;
 for(int id=1;id<=worldCount;id++){
 glBindTexture(T,id);glTexParameteri(T,10241,filter==0?9985:9987);
 if(maxFilter>1)glTexParameterf(T,34046,Min(maxFilter,filter==2?16:filter==1?4:1));
 }
 }
 glFogf(2914,cfg.Mist switch{0=>.00025f,2=>.00065f,_=>.00042f});
 var res=Window.Sizes[cfg.Resolution];
 int rw=res.Width==0||Title||Inventory?w:Math.Min(w,res.Width),rh=res.Height==0||Title||Inventory?h:Math.Min(h,res.Height);
 glViewport(0,0,rw,rh);glClear(17664);glEnable(Depth);
 glMatrixMode(5889);glLoadIdentity();double half=.3/1.38,right=half*w/h;
 double worldRight=6*Math.Tan(cfg.Fov*Math.PI/360),worldHalf=worldRight*h/w;
 glFrustum(-worldRight,worldRight,-worldHalf,worldHalf,6,8000);
 glMatrixMode(5888);glLoadIdentity();
 glRotatef(p.lean,0,0,1);glRotatef(-90-p.pitch*180/PI,1,0,0);glRotatef(p.yaw*180/PI,0,0,1);
 glEnableClientState(Color);Group(horizons[map]??=Horizon(map));glClear(256);
 glTranslatef(-p.x,-p.y,-p.z-62);
 glFogfv(2918,map switch{4=>[.28f,.22f,.47f,1],7=>[.63f,.21f,.14f,1],3 or 5 or 6=>[.81f,.91f,.99f,1],_=>[.84f,.79f,.70f,1]});
 if(cfg.Fog)glEnable(2912);Group(world[map]);Details(map,p);
 foreach(var o in others){
 if(o.Watching||Vector2.Distance(new(p.x,p.y),new(o.Pos.X,o.Pos.Y))<25)continue;
 glPushMatrix();glTranslatef(o.Pos.X,o.Pos.Y,o.Pos.Z);glRotatef(-o.Yaw*180/PI,0,0,1);var motion=actors[o.Agent][o.Motion];
 Group(motion[(int)(o.Time*(o.Motion==1?26:12))%motion.Length]);glPopMatrix();
 }
 if(Ghost is Racer ghost&&Vector2.Distance(new(p.x,p.y),new(ghost.Pos.X,ghost.Pos.Y))>23){
 glPushMatrix();glTranslatef(ghost.Pos.X,ghost.Pos.Y,ghost.Pos.Z);glRotatef(-ghost.Yaw*180/PI,0,0,1);
 glDisableClientState(Color);glColor4f(.15f,1,.94f,.48f);glEnable(3042);
 foreach(var mesh in player){glBindTexture(T,1);Draw(mesh.Data,8);}
 glDisable(3042);glPopMatrix();
 }
 if(Inventory){glClearColor(.073f,.115f,.17f,1);glClear(16640);}
 glDisable(2912);glMatrixMode(5889);glLoadIdentity();glFrustum(-right,right,-half,half,.3,128);glMatrixMode(5888);if(Title){
 glDisableClientState(Color);glDisable(Depth);glColor4f(1,1,1,1);
 glMatrixMode(5889);glLoadIdentity();glMatrixMode(5888);glLoadIdentity();glBindTexture(T,997);
 float aspect=(float)w/h;
 glScalef(Max(1,1.77778f/aspect),Max(1,aspect/1.77778f),1);Draw(quad,5);
 glLoadIdentity();glBindTexture(T,1);glEnable(3042);
 void Foot(float x,float y,float w,float h){
 for(int i=0;i<10;i++){
 glPushMatrix();glTranslatef(x,y,0);glScalef(w*(1-i*.065f),h*(1-i*.065f),1);glColor4f(.08f,.05f,.02f,.105f);Draw(contact,5);glPopMatrix();
 }
 }
 Foot(.69f-.22f/aspect,-.46f,.21f/aspect,.052f);
 Foot(.69f+.116f/aspect,-.60f,.21f/aspect,.055f);
 glDisable(3042);glColor4f(1,1,1,1);
 glMatrixMode(5889);glFrustum(-right,right,-half,half,.3,220);glMatrixMode(5888);
 glEnableClientState(Color);glEnable(Depth);glClear(256);glLoadIdentity();
 glTranslatef((float)right*209, -34, -93);
 glRotatef(-90,1,0,0);glRotatef(146,0,0,1);Group(actors[cfg.Agent][0][0]);
 }else if(!Spectate)Hands(weapon,seq,elapsed,bob);
 glDisableClientState(Color);glColor4f(1,1,1,1);
 glDisable(Depth);glLoadIdentity();glMatrixMode(5889);glLoadIdentity();
 // Rescale only the rendered scene. All text stays at native display resolution.
 if(rw!=w||rh!=h){
 glBindTexture(T,998);
 if(copyW!=rw||copyH!=rh){
 Bind(998);glTexParameteri(T,10242,33071);glTexParameteri(T,10243,33071);
 glTexImage2D(T,0,3,rw,rh,0,6407,Byte,0);copyW=rw;copyH=rh;
 }
 glCopyTexSubImage2D(T,0,0,0,0,0,rw,rh);glViewport(0,0,w,h);Draw(upright,5);
 }
 glEnable(3042);glBindTexture(T,999);
 if(overlay!=null){
 var data=overlay.LockBits(new(Point.Empty,overlay.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
 if(uiWidth!=overlay.Width||uiHeight!=overlay.Height){
 uiWidth=overlay.Width;uiHeight=overlay.Height;
 glTexImage2D(T,0,4,uiWidth,uiHeight,0,Bgra,Byte,data.Scan0);
 }else glTexSubImage2D(T,0,0,0,uiWidth,uiHeight,Bgra,Byte,data.Scan0);
 overlay.UnlockBits(data);
 }
 Draw(quad,5);glDisable(3042);
 if(capture){
 using var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);
 var data=bmp.LockBits(new(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
 glReadPixels(0,0,w,h,Bgra,Byte,data.Scan0);bmp.UnlockBits(data);bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
 using var output=new Bitmap(w,h,PixelFormat.Format24bppRgb);
 using(var g=Graphics.FromImage(output))g.DrawImageUnscaled(bmp,0,0);
 output.Save(Path.Combine(AppContext.BaseDirectory,Shot??(Inventory?"inventory.png":map!=2?$"map{map}.png":p.stage==0?"preview.png":p.stage==6?"ramp.png":"race.png")),ImageFormat.Png);
 int error=glGetError();if(error!=0)throw new Exception("OpenGL "+error);
 }
 SwapBuffers(dc);
 }
 public void Dispose(){wglMakeCurrent(0,0);wglDeleteContext(rc);ReleaseDC(hwnd,dc);}
}


