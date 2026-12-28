module.exports=function architecture(batchFor,face){
// UVs follow the world axes rather than restarting at every brush.
function plane(key,pts,axes,scale,light){
 const out=batchFor(key)
 let origin=pts[0].map(n=>Math.floor(n/scale)*scale)
 for(let i of [0,1,2,0,2,3]){
 let p=pts[i]
 out.push(...p,(p[axes[0]]-origin[axes[0]])/scale,(origin[axes[1]]-p[axes[1]])/scale,light)
 }
}
let solids=null
function box(key,x,y,z,w,h,d,scale=160){
 if(solids&&z>-125&&d>=3)solids.push([x,y,z,w,h,d])
 const a=x-w/2,b=x+w/2,c=y-h/2,e=y+h/2,f=z-d
 function quad(pts,axes,l){
 if(scale)plane(key,pts,axes,scale,l)
 else face(key,...pts,1,1,l)
 }
 quad([[a,e,z],[b,e,z],[b,c,z],[a,c,z]],[0,1],1.06)
 quad([[a,c,f],[b,c,f],[b,e,f],[a,e,f]],[0,1],.78)
 quad([[a,c,z],[b,c,z],[b,c,f],[a,c,f]],[0,2],.97)
 quad([[b,e,z],[a,e,z],[a,e,f],[b,e,f]],[0,2],.83)
 quad([[a,e,z],[a,c,z],[a,c,f],[a,e,f]],[1,2],.86)
 quad([[b,c,z],[b,e,z],[b,e,f],[b,c,f]],[1,2],1.01)
}
// A single flush top and a sloped rim. Separate faces share the same endpoints.
function landing(t,map,col){
 let {x,y,z,w,h}=t
 let mat=['travertine','slate','SandCCrete','porcelain','alloy','cedar','alloy','basalt'][map]
 let base=['travertine','slate','-0csSandWall','blueTile','slate','cedar','slate','basalt'][map]
 if(map===5){
 box('cedar',x,y,z-13,w-10,h-10,32)
 for(let k of [-1,1])box('cedar',x+k*(w/2-16),y,z-43,15,h-6,12)
 }else{
 box(base,x,y,z-13,w-8,h-8,z+(map<3?128:175),192)
 box(base,x,y,z-19,w-3,h-3,6,160)
 }
 box('steel',x,y,z-5,w,h,10)
 let ring=(inset,d)=>[[-1,-1],[1,-1],[1,1],[-1,1]].map(([a,b])=>[x+a*(w/2-inset),y+b*(h/2-inset),z-d])
 let out=ring(0,5),lip=ring(3,0),inner=ring(6,0)
 for(let i=0;i<4;i++){
 let j=(i+1)%4
 face(col,out[i],out[j],lip[j],lip[i],1,1,[.97,1,.9,.84][i])
 face(col,lip[i],lip[j],inner[j],inner[i])
 }
 plane(mat,inner,[0,1],map===5?134:192,1.03)
 if(t.gate&&t.i)checkpoint(t,map)
}
function arcade(side,y,theme,wide){
 // Vaulted facade, outside the playable volume.
 let x=side*(517+wide),stone=theme===1?'slate':'travertine'
 box(stone,x+side*77,y,346,80,320,500,256)
 box(theme===1?'blueTile':'cedar',x+side*31,y,215,12,245,313,192)
 for(let i=-2;i<=2;i++)box(stone,x+side*17,y+i*46,176,16,6,231,180)
 box(stone,x,y-138,340,66,44,490,256)
 box(stone,x,y-138,117,80,61,15,192)
 box(stone,x,y-138,-15,80,60,136,192)
 box(stone,x,y,360,68,320,85,240)
 box(theme===1?'alloy':'kiln',x,y,371,88,320,14,200)
 box('blueTile',x,y,290,79,320,24,192)
 for(let j=0;j<16;j++){
 function p(n,q,top=false){
 let a=n*Math.PI/16
 return [x+side*q,y-116*Math.cos(a),top?275:117+116*Math.sin(a)]
 }
 plane(stone,[p(j,-33),p(j+1,-33),p(j+1,-33,true),p(j,-33,true)],[1,2],256,.98)
 face(stone,p(j,-33),p(j,23),p(j+1,23),p(j+1,-33),.25,.12,.81)
 }
}
function drum(key,x,y,z,r,h,n=20){
 const p=(a,d)=>[x+r*Math.cos(a),y+r*Math.sin(a),z-d]
 for(let i=0;i<n;i++){
 let a=i*Math.PI*2/n,b=(i+1)*Math.PI*2/n
 face(key,p(a,0),p(b,0),p(b,h),p(a,h),.25,h/160,.91+.12*Math.cos(a+.6))
 plane(key,[[x,y,z],p(a,0),p(b,0),[x,y,z]],[0,1],160,1.05)
 }
 if(solids)solids.push([x,y,z,r*1.78,r*1.78,h])
}
function courtyard(track){
 for(let i=0;i<36;i+=12){
 const s=i===12?-1:1,x=91*s,y=(track[i+3].y+track[i+8].y)/2
 drum('travertine',x,y,4,132,145)
 drum('blueTile',x,y,18,141,17)
 drum('water',x,y,22,129,5)
 drum('travertine',x,y,105,39,85)
 drum('travertine',x,y,115,74,12)
 drum('blueTile',x,y,125,65,11)
 drum('travertine',x,y,166,17,42)
 drum('gold',x,y,180,24,15)
 for(let k=0;k<8;k++){
 let a=k*Math.PI/4
 box('water',x+64*Math.cos(a),y+64*Math.sin(a),119,7,7,97)
 }
 // The arch separates the open courts and frames the next run.
 let doorY=track[i+11].y+86
 for(let side of [-1,1]){
 box('travertine',side*389,doorY,428,526,66,580,240)
 box('kiln',side*389,doorY,441,536,80,16)
 box('blueTile',side*128,doorY,245,24,78,396)
 for(let j=0;j<4;j++){
 let pos=side*(190+j*125)
 box('cedar',pos,doorY-37,262,67,12,164)
 box('blueTile',pos,doorY-44,275,85,6,20)
 }
 }
 box('travertine',0,doorY,428,252,66,182,240)
 box('blueTile',0,doorY,251,256,78,18)
 box('kiln',0,doorY,441,262,80,16)
 }
}

function environment(track,map){
 if(map===0)courtyard(track)
 const wide=map===0?270:map===4||map===5||map===3?265:0
 const end=track.at(-1).y+470
 const accent=['blueTile','alloy','kiln','blueTile','violet','cedar','gold','magma'][map]
 if(map!==5)box(['water','blueTile','-0Sand','water','slate','water','slate','magma'][map],0,end/2,map<3?-135:-175,2100,end+1200,30,384)
 for(let i=-1;i<=Math.ceil(end/320);i++){
 let y=i*320,section=Math.max(0,Math.floor(i/3))
 for(let s of [-1,1]){
 let h=150+((i+3)*113+s*71)%345,x=s*(650+wide+(i+1)*93%184)
 if(map===0||map===1){
 arcade(s,y,map,wide)
 if((i+2)%3===0){
 box('travertine',s*(602+wide),y,442,150,120,110)
 box(accent,s*(602+wide),y,456,168,134,16)
 box('travertine',s*(602+wide),y,499,70,70,46)
 }
 if(map===0&&i%2===0){
 box('cedar',s*(451+wide),y,218,8,10,121)
 box('cloth',s*(451+wide),y+45,212,6,89,76)
 box('gold',s*(451+wide),y+45,143,8,89,6)
 }
 }else if(map===2){
 for(let k=0;k<4;k++){
 let a=508+((i+7)*31+k*23)%46
 box(k===1?'kiln':'-0csSandWall',s*(a+85),y,6+k*88+h*.22,170,320, k===0?241:100,242)
 }
 box('SandTrim',s*525,y,298+h*.22,249,320,25)
 if(i%4===0)box('cedar',s*463,y,354,33,38,494)
 }else if(map===3){
 box('porcelain',s*(531+wide),y,h,162,318,h+200,256)
 box('blueTile',s*(445+wide),y,115,16,318,125,208)
 box('ice',s*(434+wide),y,120,12,318,7)
 }else if(map===4){
 box('slate',x,y,h,290,294,h+210)
 for(let k=0;k<10;k++)box((i+k)%3?'blueTile':'ice',x-s*148,y,h-k*38-22,7,252,13)
 box(i%2?'violet':'pink',x,y,h+10,306,306,14)
 }else if(map===5){
 box('travertine',x,y,h-290,235,225,133)
 box('grass',x,y,h-281,245,234,14)
 box('cedar',x,y,h-170,24,24,114)
 for(let k=0;k<3;k++)box(k===1?'pine':'grass',x,y,h-152+41*k,135-37*k,135-37*k,49)
 }else if(map===6){
 box('alloy',s*570,y,357,205,320,550,280)
 for(let k=0;k<3;k++)box(k===1?'gold':'steel',s*450,y,35+k*47,36,320,26)
 box('steel',s*460,y+95,354,64,25,540)
 box('ice',s*425,y+95,229,8,16,74)
 }else{
 box('basalt',x,y,h,310,313,h+206,274)
 box('magma',x-s*156,y,h,8,31,h+182)
 box('kiln',x,y,h+12,328,326,21)
 }
 }
 if(map===1&&section%3!==1||map===6&&section%2===0||map===0&&section%4===2){
 for(let s of [-1,1])box(map===0?'cedar':'slate',s*(301+wide/2),y,343,480+wide,320,31,230)
 for(let k of [-1,1])box('ice',k*70,y,328,12,320,8)
 }
 if((i+1)%3===0&&map!==5){
 let beam=map===2||map===0?'cedar':'steel'
 box(beam,0,y,324,1100+wide*2,31,32)
 box(accent,0,y-18,318,973+wide*2,6,13)
 for(let s of [-1,1]){
 box(beam,s*(422+wide),y,313,37,47,493)
 box(accent,s*(422+wide),y,246,46,56,61)
 }
 }
 }
}

function checkpoint(t,map){
 const {x,y,z,i,h,w}=t
 const digits=String(i/6).padStart(2,'0')
 // Recessed enamel number plates on both approach faces, below the landing lip.
 for(let side of [-1,1]){
 let cy=y+side*(h/2+1)
 box('steel',x,cy,z-6,62,5,38)
 box('mint',x,cy+side*3,z-40,62,2,4)
 for(let n=0;n<2;n++){
 let cx=x+side*(.5-n)*22
 const strokes=['abcdef','bc','abdeg','abcdg','bcfg','acdfg','acdefg','abc','abcdefg','abcdfg'][Number(digits[n])]
 let segments=[[0,11,13,3],[6,6,3,10],[6,-6,3,10],[0,-11,13,3],[-6,-6,3,10],[-6,6,3,10],[0,0,13,3]]
 for(let j=0;j<7;j++)if(strokes.includes('abcdefg'[j])){
 let [a,b,width,height]=segments[j]
 box('white',cx-side*a,cy+side*3.4,z-23+b+height/2,width,1.5,height)
 }
 }
 }
}
function bank(key,a,b,c,d,sign,light){
 const out=batchFor(key)
 for(let j of [0,1,2,0,2,3]){
 const p=[a,b,c,d][j]
 out.push(...p,p[0]*sign/105,-p[1]/162,light)
 }
}

return {box,landing,plane,bank,build(track,map){solids=[];environment(track,map);let walls=solids;solids=null;return walls}}
}
