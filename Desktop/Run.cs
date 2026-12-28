using static System.MathF;
record struct Solid(float X,float Y,float Z,float W,float H,float D);
record struct Pad(float X,float Y,float Z,float W,float H,float Slope,int Kind,float Bend=0,int Hazard=0){
 public Solid[] Walls;public bool Floating;
 public Pad At(float time)=>Kind switch {
  2=>this with{X=X+24*Sin(time*2+Y*.01f)},
  3=>this with{Z=Z+12*Sin(time*2.4f+Y*.01f)},
  _=>this
 };

 public float Axis(float y)=>X+(y-Y)*Bend;
 public float Surface(int i,float x,float y)=>Z+(y-Y)*Slope+(Kind==1?1.18f*Abs(x-Axis(y)):0);
}
// Device coordinates: local X spans the route and local Y follows the jump.
readonly record struct Device(float X,float Y,float Z,float C,float S,int Kind,float Open,float Angle){
 public static Device Between(Pad a,Pad b,float time){
 float dx=b.X-a.X,dy=b.Y-a.Y,d=Max(1,Sqrt(dx*dx+dy*dy));
 if(b.Hazard==-3){dx=-dx;dy=-dy;}
 float period=b.Hazard>0?3.1f:3.8f;
 float open=Math.Clamp(.62f+.96f*Cos((time-.43f)*2*PI/period),0,1);
 return new((a.X+b.X)/2,(a.Y+b.Y)/2,(a.Z+b.Z)/2,dy/d,-dx/d,b.Hazard,open,(time-.43f)*2.15f);
 }
 public bool Hit(float x,float y,float z){
 float u=(x-X)*C+(y-Y)*S,v=(y-Y)*C-(x-X)*S,h=z-Z;
 if(Abs(v)>18||h>150||h+72<0)return false;
 if(Kind>0)return Abs(u)<Kind*.5f+12&&h+72>12+130*Open&&h<142&&Open<1;
 if(Kind==-1)return Abs(u)<91&&Abs(u)+12>79*Open&&h<146;
 // A rotating arm in the vertical plane, with a hub to the left of the lane.
 float cos=Cos(Angle),sin=Sin(Angle);
 float du=u+71,dz=h+36-66;
 if(Abs(du)<18&&h<66)return true;
 return Abs(du*cos+dz*sin)<15+Abs(cos)*12+Abs(sin)*36&&Abs(dz*cos-du*sin)<67+Abs(sin)*12+Abs(cos)*36&&Abs(du)<79&&Abs(dz)<103;
 }
}
class Run(Pad[] pads){
 public int DropId=-1;
 public float DropAt;
 public Pad Position(Pad pad,int i){
 if(pad.Kind!=6||i!=DropId)return pad.At(time);
 float t=time-DropAt;
 float fall=t<.52f?0:t<2.4f?Min(270,610*(t-.52f)*(t-.52f)):270;
 return pad with{Z=pad.Z-fall};
 }
 public float lean;
 public bool Auto=true;
 bool heldJump;
 int buffer;
 const float Radius=12,Height=72;
 // Move along each axis independently so a glancing hit preserves tangential speed.
 void Block(Solid t,float ox,float oy,float oz){
 float w=t.W/2+Radius,h=t.H/2+Radius;
 if(Abs(y-t.Y)>=h||Abs(x-t.X)>=w||z>=t.Z||z+Height<=t.Z-t.D)return;
 if(oz>=t.Z){z=t.Z;vz=0;ground=true;return;}
 if(oz+Height<=t.Z-t.D){z=t.Z-t.D-Height;vz=Min(0,vz);return;}
 if(Abs(ox-t.X)>=w-.01f){x=t.X+CopySign(w,ox-t.X);vx=0;}
 else if(Abs(oy-t.Y)>=h-.01f){y=t.Y+CopySign(h,oy-t.Y);vy=0;}
 else if(w-Abs(x-t.X)<h-Abs(y-t.Y)){x=t.X+CopySign(w,x-t.X);vx=0;}
 else{y=t.Y+CopySign(h,y-t.Y);vy=0;}
 }
 void Collide(float ox,float oy,float oz){
 foreach(var b in pads[0].Walls??Array.Empty<Solid>())if(Abs(b.Y-y)<b.H/2+Radius)Block(b,ox,oy,oz);
 for(int i=0;i<pads.Length;i++){
 var a=pads[i];
 if(a.Kind==1||a.Slope!=0||Abs(y-a.Y)>a.H/2+Radius)continue;
 var t=Position(a,i);
 if(pads[1].Kind==1&&Abs(y-t.Y)>t.H/2)continue;
 if(z<t.Z-.3f&&oz<t.Z-.3f)Block(new(t.X,t.Y,t.Z,t.W,t.H,t.Kind is 2 or 3 or 6?20:pads[0].Floating?55:t.Z+138),ox,oy,oz);
 }
 }
 public float x,y,z,yaw,pitch,time,vx,vy,vz;
 public int stage,cp,falls;
 public bool done,running,ground;
 public bool Sliding=>ground&& (pads[stage].Slope!=0||pads[stage].Kind==1);
 public int Finish=>pads.Length-1;
 public float Speed=>Sqrt(vx*vx+vy*vy);
 public void Spawn(bool start=true){
 DropId=-1;DropAt=0;
 if(start){stage=cp=falls=0;running=done=false;time=0;}
 else falls++;
 var t=pads[cp];var next=pads[cp+1];
 buffer=0;heldJump=false;x=t.X;y=t.Y-22;z=t.Z;stage=cp;ground=true;
 lean=vx=vy=vz=0;yaw=Atan2(next.X-x,next.Y-y);pitch=-.22f;
 }
 public void Step(int f,int r,bool jump){
 const float dt=1f/128;
 if(done)return;
 float len=Sqrt(f*f+r*r);
 running|=len>0||jump;
 if(running){
 var prev=Position(pads[stage],stage);
 time+=dt;
 if(DropId>=0&&time-DropAt>=2.4f)DropId=-1;
 if(ground&&stage==DropId&&time-DropAt>.52f)ground=false;
 if(ground){var now=Position(pads[stage],stage);x+=now.X-prev.X;z+=now.Z-prev.Z;}
 }
 if(jump&&(Auto||!heldJump))buffer=10;else if(buffer>0)buffer--;
 heldJump=jump;
 float ox=x,oy=y,oz=z;
 bool slide=Sliding;
 float target=slide?Math.Clamp(vx*.021f,-4,4):0;
 lean+=(target-lean)*dt*9;

 bool surf=slide&&pads[stage].Kind==1;
 if(surf){
 // Accelerate in the wish direction before resolving contact against the bank.
 ground=false;slide=false;
 }
 if(slide){
 var ramp=pads[stage];
 float accel=-800*ramp.Slope/(1+ramp.Slope*ramp.Slope);
 vy=Max(180,vy+accel*dt);
 vx+=(r*840-vx*5.2f)*dt;
 }
 if(!slide&&ground&&buffer>0&&(!Auto||len==0||Speed>=245)){buffer=0;vz=268.33f;ground=false;}
 float speed=Speed;
 if(!slide&&ground&&speed>0){
 float scale=Max(0,1-Max(90,speed)*(pads[stage].Kind==5?.7f:5)*dt/speed);
 vx*=scale;vy*=scale;
 }
 if(!slide&&len>0){
 float s=Sin(yaw),c=Cos(yaw),dx=(f*s+r*c)/len,dy=(f*c-r*s)/len;
 float inc=Math.Clamp((ground?250:surf&&f>0?240:30)-dx*vx-dy*vy,0,250*(ground?10:surf?45:10)*dt);
 vx+=dx*inc;vy+=dy*inc;
 }
 speed=Speed;
 if(speed>700){vx*=700/speed;vy*=700/speed;}
 x+=dt*vx;y+=dt*vy;
 if(slide){
 var t=pads[stage];
 float end=t.Y+t.H/2;
 if(y<t.Y-t.H/2||Abs(x-t.X)>t.W/2+6){ground=false;vz=vy*t.Slope;}
 else if(y<=end){z=t.Z+(y-t.Y)*t.Slope;return;}
 else if(t.Slope<0){stage++;var lip=pads[stage];z=lip.Z+(y-lip.Y)*lip.Slope;return;}
 else {ground=false;z=t.Z+t.H/2*t.Slope;vz=Math.Clamp(vy*.34f,155,190);}
 }
 float old=z;z+=vz*dt-400*dt*dt;vz-=800*dt;ground=false;
 for(int i=0;i<pads.Length;i++){
 var t=Position(pads[i],i);
 if(t.Hazard!=0&&Abs(y-t.Y)<260&&Device.Between(pads[i-1],t,time).Hit(x,y,z)){Spawn(false);return;}
 if(i==DropId&&time-DropAt>.52f)continue;
 float height=t.Surface(i,x,y);
 if(t.Kind==1){
 if(Abs(y-t.Y)>t.H/2||Abs(x-t.Axis(y))>t.W/2)continue;
 if(old<height-15){
 if(Abs(oy-t.Y)>t.H/2){y=oy;vy=0;}
 continue;
 }
 if(z>height+.12f)continue;
 float sx=CopySign(1.18f,x-t.Axis(y)),sy=t.Slope-sx*t.Bend;
 float into=vz-vx*sx-vy*sy;
 if(into>0&&!surf)continue;
 float impulse=Min(0,into)/(1+sx*sx+sy*sy);
 vx+=sx*impulse;vy+=sy*impulse;vz-=impulse;
 if(Abs(x-t.Axis(y))<4&&r==0){
 float along=(vy+t.Bend*vx+t.Slope*vz)/(1+t.Bend*t.Bend+t.Slope*t.Slope);
 vy=along;vx=t.Bend*along;vz=t.Slope*along;x=t.Axis(y);
 }
 z=height;stage=i;ground=true;break;
 }
 if(t.Slope!=0){
 if(Abs(x-t.X)>t.W/2+6||Abs(y-t.Y)>t.H/2||old<height-5||z>height+1||vz>0)continue;
 z=height;stage=i;ground=true;vz=0;break;
 }
 if(old>=t.Z-(t.Kind==3?.3f:0)&&z<=t.Z&&Abs(x-t.X)<=t.W/2+10&&Abs(y-t.Y)<=t.H/2+(i<Finish&&(pads[i+1].Slope!=0||pads[i+1].Kind==1)?0:10)){
 if(t.Kind==4&&stage!=i&&i<Finish){
 float angle=Atan2(pads[i+1].X-t.X,pads[i+1].Y-t.Y);
 float boost=Max(285,Speed);vx=Sin(angle)*boost;vy=Cos(angle)*boost;
 }
 if(t.Kind==6&&DropId!=i){DropId=i;DropAt=time;}
 ground=true;vz=0;z=t.Z;stage=i;
 if(i==Finish){done=true;return;}
 if(i%6==0)cp=Math.Max(cp,i);
 break;
 }}
 Collide(ox,oy,oz);
 if(z< (pads[1].Kind==1?-155:-115)||Abs(x)>850)Spawn(false);
 }
}

