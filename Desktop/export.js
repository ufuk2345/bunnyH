// Offline asset compiler. The desktop game only reads the resulting binary.
const fs=require('fs'),model=require('../game/mdl'),{course}=require('../game/run')
process.chdir(__dirname)
let chunks=[]
function put(n){const b=Buffer.alloc(4);b.writeInt32LE(n);chunks.push(b)}
function floats(a){chunks.push(Buffer.from(new Float32Array(a).buffer))}
function texture(w,h,b){put(w);put(h);chunks.push(Buffer.from(b))}
const textures=JSON.parse(fs.readFileSync('../game/tex'))
require('./materials')(textures)

const agents=['sas','leet'].map((name,n)=>{
 const agent=model(fs.readFileSync('../assets/cs2_player_models_v2/models/player/'+name+'/'+name+'.mdl').buffer,
 (w,h,b)=>[w,h,Buffer.from(b).toString('base64')],()=>0)
 agent.parts.forEach((part,i)=>{if(part.v.length)textures['operator'+n+'_'+i]=part.tex})
 return agent
})
put(Object.keys(textures).length+1)
texture(1,1,[255,255,255])
let tex={},batch={},sky,world,player
for(let [name,[w,h,b]] of Object.entries(textures)){
 tex[name]=Object.keys(tex).length+1
 texture(w,h,Buffer.from(b,'base64'))
}
function flush(){
 put(Object.keys(batch).length)
 for(let [key,v] of Object.entries(batch)){
 put(tex[key]||0);floats(colors[key]||colors.white);put(v.length);floats(v)
 }
 batch={}
}


 function face(key,a,b,c,d,u=1,v=1,l=1){
 let out=batch[key]??=[]
 for(let j of [0,1,2,0,2,3])out.push(...[a,b,c,d][j],j===1||j===2?u:0,j>1?v:0,l)
 }

 const architecture=require('./architecture')(key=>batch[key]??=[],face)
 const {box,landing}=architecture
 const colors={steel:[.25,.33,.4],pine:[.16,.42,.32],cloth:[.04,.45,.51],ink:[.18,.24,.31],gold:[.99,.63,.18],mint:[.06,.81,.68],white:[1,1,1],red:[.85,.23,.12],blue:[.15,.44,.62],shadow:[.51,.49,.47]}
 let s=3200
 face('ft',[-s,s,s],[s,s,s],[s,s,-s],[-s,s,-s])
 face('rt',[s,s,s],[s,-s,s],[s,-s,-s],[s,s,-s])
 face('bk',[s,-s,s],[-s,-s,s],[-s,-s,-s],[s,-s,-s])
 face('lf',[-s,-s,s],[-s,s,s],[-s,s,-s],[-s,-s,-s])
 face('up',[-s,-s,s],[s,-s,s],[s,s,s],[-s,s,s])
 face('dn',[-s,s,-s],[s,s,-s],[s,-s,-s],[-s,-s,-s])
 sky=flush()

 for(const [n,agent] of agents.entries()){
 for(let [seq,frames] of [[75,1],[4,16],[6,12]]){
 put(frames)
 for(let frame=0;frame<frames;frame++){
 const m=agent.pose(seq,agent.duration(seq)*frame/frames,seq===75?4:0)
 agent.parts.forEach(({v},p)=>{
 if(!v.length)return
 let out=batch['operator'+n+'_'+p]=[]
 for(let i=0;i<v.length;i+=6){
 let j=v[i+5]*16
 const at=k=>m[j+k]*v[i]+m[j+4+k]*v[i+1]+m[j+8+k]*v[i+2]+m[j+12+k]
 const height=at(2)+(seq===75?0:36)
 out.push(-at(1),at(0),height,v[i+3],v[i+4],.88+height*.005)
 }
 })
 flush()
 }
 }
}
// Six landings per checkpoint. Each route uses its own sequence of rooms.
function layout(map){
 const pads=[]
 let x=0,y=0,z=0
 function add(w,h,kind=0,extra={}){
 let i=pads.length;pads.push({x,y,z,w,h,i,kind,gate:i%6===0,...extra})
 }

 if(map===3){
 // Four alternating galleries with a return across the central well.
 add(156,150)
 const arcs=[[0,42,82,42,0,-45,-90,-44,0,0,0,0],[0,0,72,90,0,0,-64,-90,-20,0,0,0]]
 for(let g=0;g<4;g++){
 let angles=arcs[g%2],shift=0
 for(let j=0;j<12;j++){
 let a=angles[j]*Math.PI/180*(g%2?-1:1),d=184+g*3
 let dx=Math.sin(a)*d
 if(j===8)dx=-shift
 shift+=dx;x+=dx;y+=Math.cos(a)*d
 z=[8,20,32,44,52,52,43,32,19,8,0,0][j]
 let cp=j%6===5,size=86-g*6
 add(cp?132:size,cp?130:size+6,j===9&&g%2?2:0,{window:j===10})
 }
 }
 return pads
 }
 // Quarter-turns are sampled in heading space so diagonal jumps keep their length.
 if([0,4,5].includes(map)){
 const sets={
 0:[[0,38,76,90,49,0,-40,-79,-90,-44,0,0],
 [0,-62,-88,-50,-29,0,29,50,88,62,0,0],
 [0,0,47,79,47,0,-47,-79,-47,0,0,0]],
 4:[[0,14,29,36,27,10,-10,-27,-36,-29,-14,0],
 [0,-10,-22,-42,-50,-24,24,50,42,22,10,0],
 [0,0,18,32,18,0,-18,-32,-18,0,0,0]],
 5:[[0,25,50,67,55,29,-29,-55,-67,-50,-25,0],
 [0,-36,-67,-90,-66,-20,20,66,90,67,36,0],
 [0,38,78,38,0,0,-38,-78,-38,0,0,0]]
 }
 const count=map===0?3:map===4?7:6
 add(182,166)
 for(let g=0;g<count;g++){
 let turns=sets[map][g%3],sign=g%2&&map!==0?-1:1
 for(let j=0;j<12;j++){
 const angle=turns[j]*Math.PI/180*sign,step=map===4?198:map===5?188:182
 x+=Math.sin(angle)*step;y+=Math.cos(angle)*step
 z=map===0?[6,14,26,36,46,56,44,31,20,10,0,0][j]:
 Math.round((map===5?46:23)*Math.sin((j+1)*Math.PI/12))*(g%2?-1:1)
 const cp=j%6===5
 const w=cp?142:map===0?100:map===5?94:91
 add(w,cp?136:map===5?92:100,map===4&&j===0?4:0,{window:map===4&&j===11})
 }
 }
 return pads
 }

 const rooms=[
 [[0,1],[1,0],[0,1],[0,1],[-1,0],[0,1]],
 [[1,1],[1,0],[-1,1],[-1,0],[0,1],[0,1]],
 [[0,1],[1,0],[0,-1],[1,0],[0,1],[0,1],[0,1],[-1,0],[0,1],[-1,0],[0,1],[0,1]],
 [[0,1],[1,1],[-1,1],[-1,1],[1,1],[0,1]],
 [[0,1],[0,1],[1,0],[1,0],[0,1],[0,1],[-1,0],[0,1],[-1,0],[0,1],[0,1],[0,1]],
 [[0,1],[1,0],[1,1],[-1,0],[-1,1],[0,1]]
 ]
 const plans=[[0,3,1,5,0,3],[2,1,4,5,3,2,0],[],[],[1,0,3,4,2,5,2,1,4,3],[3,0,5,1,3,4,0,5,1,0,3],[4,2,0,3,5,4,1,2,0,4,5],[2,5,4,0,2,1,3,2,5,4,3,2,1]]
 add(166,156)
 let dist=[156,186,0,0,170,157,181,186][map]
 for(let [index,room] of plans[map].entries()){
 let sign=(index+map)%2?-1:1
 for(let [a,b] of rooms[room]){
 let i=pads.length,k=i%6
 let dx=a*sign*(b?dist*.67:dist),dy=b*(a?dist*.74:dist)
 // Preserve the lateral position when an arc transitions to a straight.
 x+=room===2||room===4?dx*.97:dx;y+=dy
 z+=[[0,12,14,-10,-16,0],[0,-14,9,15,6,-16],[0,15,10,9,-17,-17]][index%3][k]
 let kind=map===6&&k===3&&a===0?2:map===7&&k===4&&a===0?3:map===4&&k===1?4:map===6&&k===5?5:0
 let size=[122,74,0,0,98,118,84,68][map]
 add(k?size+(k===2?12:0):150,k?size+(k===4?14:0):148,kind,{window:map!==0&&map!==5&&(k===2||k===4)&&b===1&&!a&&room!==2})
 }
 }
 return pads
}

Object.assign(colors,{violet:[.75,.22,1],pink:[1,.38,.62],night:[.06,.08,.17],ice:[.46,.86,1],lava:[1,.21,.03],charcoal:[.21,.23,.29],grass:[.34,.66,.42]})
function build(track,map){
 let obstacles=architecture.build(track,map)
 for(let t of track){
 if(t.window){
 let prev=track[t.i-1],across=prev.y===t.y,midX=(prev.x+t.x)/2,midY=(prev.y+t.y)/2
 let base=(t.z+prev.z)/2,opening=map===7?63:map===1?74:94
 function slab(offset,w,z,d,key){
 let a=[midX+(across?0:offset),midY+(across?offset:0),base+z,across?16:w,across?w:16,d]
 if(key==='gold')a[across?3:4]+=2;box(key,...a);obstacles.push(a)
 }
 for(let side of [-1,1]){
 slab(side*(opening/2+48),84,197,490,['travertine','slate','-0csSandWall','porcelain','slate','cedar','alloy','basalt'][map])
 slab(side*(opening/2+3),6,145,133,'gold')
 slab(side*(opening/2+3),6,197,52,'steel');slab(side*(opening/2+3),6,12,295,'steel')
 }
 slab(0,opening,9,290,'steel');slab(0,opening,197,52,'steel')
 slab(0,opening,12,3,'gold');slab(0,opening,145,3,'gold')
 }

 if(t.kind===1){
 let {x,y,z,w,h,i}=t

 function point(a,f){
 let off=(f-.5)*h
 return [x+t.bend*off+a,y+off,z+off*t.slope+Math.abs(a)*1.18]
 }
 if(i%6===1||i%6===5){
 let f=i%6===1?0:1
 for(let side of [-1,1]){
 let a=point(0,f),b=point(side*w/2,f)
 architecture.plane('blueTile',[a,b,[b[0],b[1],-174],[a[0],a[1],-174]],[0,2],155,1)
 }
 }
 for(let sign of [-1,1])for(let [a,b,key] of [[0,4,'mint'],[4,53,'alloy'],[53,57,'ice'],[57,w/2-6,'alloy'],[w/2-6,w/2,'gold']]){
 architecture.bank(key,point(sign*a,1),point(sign*b,1),point(sign*b,0),point(sign*a,0),sign,sign>0?1.03:.89)
 }
 continue
 }
 if(t.kind===2||t.kind===3||t.kind===6)continue
 if(t.slope){
  let {x,y,z,w,h,slope}=t
  const p=(a,b,c=0)=>[x+a,y+b,z+slope*b+c]
  function strip(a,b,c,material){
   architecture.plane(material,[p(a,h/2,c),p(b,h/2,c),p(b,-h/2,c),p(a,-h/2,c)],[0,1],152,1)
  }
  strip(-w/2,w/2,0,'alloy')
  for(let sign of [-1,1]){
   let a=sign*w/2
   strip(a,a-sign*7,.4,'mint')
   face('ink',p(a,h/2),p(a,-h/2),p(a,-h/2,-15),p(a,h/2,-15))
   for(let j=40;j<h-10;j+=70){
    let b=j-h/2
    face('mint',p(0,b+14,1),p(sign*20,b,1),p(sign*20,b-7,1),p(0,b+7,1))
   }
  }
  continue
 }

 let {x,y,z,w,h,i,gate}=t
 let col=gate?'mint':t.kind===5?'ice':t.kind===4?'mint':['cloth','gold','gold','cloth','pink','grass','gold','gold'][map]
 landing(t,map,col)
 let target=track[i+1]||t,angle=Math.atan2(target.x-x,target.y-y)
 function arrow(dx,dy){return [x+dx*Math.cos(angle)+dy*Math.sin(angle),y+dy*Math.cos(angle)-dx*Math.sin(angle),z+.35]}
 if(i===track.length-1){for(let a=-3;a<3;a++)for(let b=0;b<2;b++)box((a+b)%2?'white':'ink',x+a*18+9,y+b*18,z+.7,18,18,1)}else for(let k of [-1,1])face(map===5?'white':col,arrow(0,14),arrow(19*k,-3),arrow(19*k,-12),arrow(0,5))
 }
 world=flush()
 put(obstacles.length);for(let o of obstacles)floats(o)
 }


function canyon(){
 let pads=[],x=0,y=0,z=0
 function pad(w,h,slope=0){
  let i=pads.length
  pads.push({x,y,z,w,h,slope,i,gate:i%6===0})
 }
 pad(200,160)
 for(let j=0;j<6;j++){
  const sign=j%2?-1:1, off=sign*(j%3===0?62:86)
  const path=[[1,1,0,-1,-1,0],[1,1,-1,-1,-1,1],[1,-1,1,-1,1,-1],[1,1,1,-1,-1,-1],[1,0,-1,-1,0,1],[1,-1,-1,1,1,-1]][j]
  for(let turn of path){
   let dx=turn*off
   x+=dx;y+=dx?148:170;z+=18
   if(pads.length%6===0)pad(200,160)
   else {pad(91-j*6,92-j*5);if(!dx&&pads.length%6===4)pads.at(-1).window=true}
  }
  let length=400+j*24
  y+=80+length/2;z-=69;pad(172-j*9,length,-138/length)
  y+=length/2+50;z-=54;pad(172-j*9,100,.30)
  y+=50+195;z+=15;pad(196,216)
  for(let dx of [sign*94,0,-sign*94]){
   x+=dx;y+=dx?163:178
   if(pads.length%6===0)pad(200,160)
   else pad(96-j*6,90-j*4)
  }
 }
 return pads
}
for(let i=0;i<8;i++){
 const track=i===2?canyon():layout(i)
 for(let j=1;j<track.length-1;j++){
   const t=track[j],a=track[j-1],b=track[j+1]
   if(t.window)t.hazard=i===7?63:i===1?74:94
   else if(!t.slope&&!a.slope&&!b.slope&&!t.kind&&!t.gate){
    if(j%12===3)t.kind=6
    else if(j%12===7)t.hazard=-1
    else if(j%12===10){
     // Keep the rotor's hub clear of the incoming lane at hairpin turns.
     if((t.x-a.x)*(a.x-track[j-2].x)+(t.y-a.y)*(a.y-track[j-2].y)<0&&!a.window&&!a.kind)t.hazard=-3
     else t.hazard=-2
    }
   }
  }
  console.log('devices',[-1,-2,6,1].map(k=>track.filter(t=>k===6?t.kind===6:k===1?t.hazard>0:k===-2?t.hazard<=-2:t.hazard===k).length))
  put(track.length)
 for(let {x,y,z,w,h,slope,kind,bend,hazard} of track)floats([x,y,z,w,h,slope||0,kind||0,bend||0,hazard||0])
 console.log('map',i,track.length-1,'windows',track.filter(t=>t.window).length);build(track,i)
}
const knives=['flip','classic','karambit','m9_bayonet','bowie','stiletto','skeleton','huntsman','bayonet']
put(knives.length)
for(let f of knives){
 let path=knives.indexOf(f)<2?'../game/'+f:'../assets/cstrike/models/csgo_v2_skins/knife_'+f+'/v_knife_'+f+'_0.mdl'
 const m=model(fs.readFileSync(path).buffer,(...a)=>a,()=>0)
 m.parts=m.parts.filter(p=>p.v.length);console.log(f,m.parts.length);put(m.parts.length)
 if(f==='flip'){put(m.parents.length);for(const parent of m.parents)put(parent)}
 for(let p of m.parts){
 texture(...p.tex)
 const ids=new Map(),vertices=[],indices=[]
 for(let i=0;i<p.v.length;i+=6){
   let a=p.v.slice(i,i+6),key=a.join(',')
   if(!ids.has(key)){ids.set(key,ids.size);vertices.push(...a)}
   indices.push(ids.get(key))
 }
 put(vertices.length);floats(vertices);put(indices.length);chunks.push(Buffer.from(new Uint32Array(indices).buffer))
 }
 for(let seq of (f==="flip"?[0,3,1,5,8,9,10,11]:[0,3,1,5,8,9])){
 let fps=f==="flip"&&[3,8,9,10,11].includes(seq)?23:30;put(fps);let n=Math.round(m.duration(seq)*fps);if(n<1||n>500)throw Error(f)
 put(n);put(m.pose(seq,0).length)
 for(let j=0;j<n;j++){let mat=m.pose(seq,(j+.000001)/fps,0,f==='flip');if(!mat.every(Number.isFinite))throw Error(f);floats(mat)}
 }
}
fs.writeFileSync('Data/arena.bin',Buffer.concat(chunks))

