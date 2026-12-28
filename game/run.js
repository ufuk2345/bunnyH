function course(map){
 let a=[],x=0,y=0,z=0
 for(let i=0;i<=24;i++){
 let gate=i%6===0
 if(i){
 x+=[0,1,1,0,-1,-1,0,0,-1,-1,0,1,1][(i-1)%12]*(map?72:40)
 y+=map?179:167
 z+=map?[0,12,10,-8,0,-14][i%6]:[0,6,6,-6,0,-6][i%6]
 }
 a.push({x,y,z,w:gate?172:map?82:116,h:gate?146:map?88:108,gate,i})
 }
 return a
}
function runner(track){
 let p={stage:0,cp:0,time:0,falls:0,done:false,running:false}
 function spawn(reset){
 if(reset)Object.assign(p,{stage:0,cp:0,time:0,falls:0,done:false,running:false})
 let t=track[p.cp],n=track[p.cp+1]
 Object.assign(p,{x:t.x,y:t.y-32,z:t.z,vx:0,vy:0,vz:0,ground:true,stage:p.cp,yaw:Math.atan2(n.x-t.x,n.y-t.y),pitch:-.22})
 }
 spawn(true)
 function step(dt,k){
 if(p.done)return
 let f=+!!k.KeyW-!!k.KeyS,r=+!!k.KeyD-!!k.KeyA,len=Math.hypot(f,r)
 if(len||k.Space)p.running=true
 if(p.running)p.time+=dt
 if(p.ground&&k.Space&&(!len||Math.hypot(p.vx,p.vy)>=245)){p.vz=268.33;p.ground=false}
 let speed=Math.hypot(p.vx,p.vy)
 if(p.ground&&speed){
 let scale=Math.max(0,1-Math.max(90,speed)*5*dt/speed)
 p.vx*=scale;p.vy*=scale
 }
 if(len){
 let s=Math.sin(p.yaw),c=Math.cos(p.yaw),x=(f*s+r*c)/len,y=(f*c-r*s)/len
 let inc=Math.max(0,Math.min(250*(p.ground?10:12)*dt,(p.ground?250:30)-x*p.vx-y*p.vy))
 p.vx+=x*inc;p.vy+=y*inc
 }
 speed=Math.hypot(p.vx,p.vy)
 if(speed>700){p.vx*=700/speed;p.vy*=700/speed}
 p.x+=dt*p.vx;p.y+=dt*p.vy
 let old=p.z;p.z+=p.vz*dt-400*dt*dt;p.vz-=800*dt;p.ground=false
 for(let t of track){
 if(old>=t.z&&p.z<=t.z&&Math.abs(p.x-t.x)<=t.w/2+10&&Math.abs(p.y-t.y)<=t.h/2+10){
 p.ground=true;p.vz=0;p.z=t.z;p.stage=t.i
 if(t.gate&&t.i===24){p.done=true;return}
 if(t.gate)p.cp=Math.max(p.cp,t.i)
 break
 }}
 if(p.z< -115||Math.abs(p.x)>490){p.falls++;spawn(false)}
 }
 return {p,step,spawn}
}
if(typeof module!='undefined')module.exports={course,runner}

