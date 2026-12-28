function renderer(canvas){
 const g=canvas.getContext('webgl2',{antialias:true,alpha:false})
 if(!g)throw Error('WebGL 2 açılamadı. Tarayıcıda donanım hızlandırmayı aç.')
 const program=g.createProgram()
 function shader(type,body){
 let sh=g.createShader(type);g.shaderSource(sh,'#version 300 es\nprecision highp float;\n'+body);g.compileShader(sh)
 if(!g.getShaderParameter(sh,g.COMPILE_STATUS))throw Error(g.getShaderInfoLog(sh))
 g.attachShader(program,sh)
 }
 shader(g.VERTEX_SHADER,`
 layout(location=0) in vec3 pos;
 layout(location=1) in vec2 st;
 layout(location=2) in float attr;
 uniform mat4 bones[44];
 uniform vec3 eye,offset;
 uniform vec4 axes;
 uniform float aspect;
 uniform highp int mode;
 out vec2 uv; out vec3 worldPos;
 out float lightPower,dist;
 void main(){
 uv=st;worldPos=pos+offset;
 vec3 v=pos+offset-eye;
 float x=dot(v.xy,axes.yx*vec2(1.,-1.));
 float y=dot(v.xy,axes.xy);
 float z=v.z*axes.w-y*axes.z;
 float w=y*axes.w+v.z*axes.z;
 lightPower=attr;dist=length(v);
 float zoom=1.38;
 if(mode==1){
 vec3 a=(bones[int(attr)]*vec4(pos,1.)).xyz+offset;
 worldPos=a;x=-a.y;z=a.z;w=a.x;zoom=1.36;lightPower=1.14;dist=0.;
 }
 if(mode==2){dist=0.;}
 gl_Position=vec4(x*zoom/aspect,z*zoom,w*1.00008-.6,w);
 }`)
 shader(g.FRAGMENT_SHADER,`
 in vec2 uv; in vec3 worldPos;
 in float lightPower,dist;
 uniform sampler2D img;
 uniform vec3 tint;
 uniform highp int mode;
 out vec4 color;
 void main(){
 vec3 c=texture(img,uv).rgb*tint*lightPower;
 
 if(mode==0){
   float sun=1.-smoothstep(258.,280.,worldPos.x-worldPos.z*.64);
   float floorLight=smoothstep(-137.,-12.,worldPos.z);
   c*=mix(vec3(.54,.60,.70),vec3(1.02,1.,.96),sun)*(.74+.26*floorLight);
   c=mix(c,vec3(.84,.79,.70),1.-exp(-dist*.00030));
 }
 if(mode==1){
   vec3 normal=normalize(cross(dFdx(worldPos),dFdy(worldPos)));
   c*=.94+.24*abs(normal.z);
 }
 if(mode==1)c=pow(c,vec3(.90));
 color=vec4(c,1.);
 }`)
 g.linkProgram(program)
 if(!g.getProgramParameter(program,g.LINK_STATUS))throw Error(g.getProgramInfoLog(program))
 g.useProgram(program)
 let loc=n=>g.getUniformLocation(program,n),mode=loc('mode'),tint=loc('tint'),off=loc('offset'),bones=loc('bones[0]'),eye=loc('eye'),axes=loc('axes'),aspect=loc('aspect')
 const T=g.TEXTURE_2D
 function texture(w,h,bytes,clamp=false){
 let t=g.createTexture();g.bindTexture(T,t);g.pixelStorei(g.UNPACK_ALIGNMENT,1)
 g.texImage2D(T,0,g.RGB,w,h,0,g.RGB,g.UNSIGNED_BYTE,bytes)
 if(clamp)for(let a of [g.TEXTURE_WRAP_S,g.TEXTURE_WRAP_T])g.texParameteri(T,a,g.CLAMP_TO_EDGE)
 g.generateMipmap(T);return t
 }
 function mesh(v){
 let vao=g.createVertexArray();g.bindVertexArray(vao)
 g.bindBuffer(g.ARRAY_BUFFER,g.createBuffer());g.bufferData(g.ARRAY_BUFFER,new Float32Array(v),g.STATIC_DRAW)
 for(let i=0;i<3;i++){g.enableVertexAttribArray(i);g.vertexAttribPointer(i,3-i,g.FLOAT,false,24,[0,12,20][i])}
 return {vao,n:v.length/6,buf:g.getParameter(g.ARRAY_BUFFER_BINDING)}
 }
 let tex={white:texture(1,1,new Uint8Array([255,255,255]))},batch={},world=[],sky=[],player=[],knives=[]
 function face(key,a,b,c,d,u=1,v=1,l=1){
 let out=batch[key]??=[]
 for(let j of [0,1,2,0,2,3])out.push(...[a,b,c,d][j],j===1||j===2?u:0,j>1?v:0,l)
 }
 function box(key,x,y,z,w,h,d,scale=128){
 let a=x-w/2,b=x+w/2,c=y-h/2,e=y+h/2,f=z-d
 let u=scale?w/scale:1,v=scale?h/scale:1,t=scale?d/scale:1
 face(key,[a,e,z],[b,e,z],[b,c,z],[a,c,z],u,v,1.13)
 face(key,[a,c,z],[b,c,z],[b,c,f],[a,c,f],u,t,.92)
 face(key,[b,e,z],[a,e,z],[a,e,f],[b,e,f],u,t,.75)
 face(key,[a,e,z],[a,c,z],[a,c,f],[a,e,f],v,t,.66)
 face(key,[b,c,z],[b,e,z],[b,e,f],[b,c,f],v,t,1.03)
 }
 const colors={ink:[.09,.14,.19],gold:[1,.56,.08],mint:[.04,.85,.76],white:[1,1,1],red:[.85,.23,.12],blue:[.15,.44,.62],shadow:[.51,.49,.47]}
 function flush(){
 let a=Object.entries(batch).map(([key,v])=>({buffer:mesh(v),tex:tex[key]||tex.white,color:colors[key]||colors.white}))
 batch={};return a
 }
 async function init(){
 let textures=await (await fetch('/tex')).json()
 for(let [n,[w,h,b]] of Object.entries(textures))tex[n]=texture(w,h,Uint8Array.from(atob(b),c=>c.charCodeAt(0)),n.length==2)
 for(let name of ['flip','classic'])knives.push(model(await (await fetch('/'+name)).arrayBuffer(),texture,mesh))
 let s=3200
 face('ft',[-s,s,s],[s,s,s],[s,s,-s],[-s,s,-s])
 face('rt',[s,s,s],[s,-s,s],[s,-s,-s],[s,s,-s])
 face('bk',[s,-s,s],[-s,-s,s],[-s,-s,-s],[s,-s,-s])
 face('lf',[-s,-s,s],[-s,s,s],[-s,s,-s],[-s,-s,-s])
 face('up',[-s,-s,s],[s,-s,s],[s,s,s],[-s,s,s])
 face('dn',[-s,s,-s],[s,s,-s],[s,-s,-s],[-s,-s,-s])
 sky=flush()
 box('blue',0,0,53,25,16,30);box('ink',0,0,69,17,17,16);box('mint',0,0,63,18,18,5)
 for(let j of [-1,1]){box('ink',j*7,0,24,10,13,24);box('blue',j*16,0,51,7,11,24)}
 player=flush()
 }
 function build(track){
 for(let a of world){g.deleteVertexArray(a.buffer.vao);g.deleteBuffer(a.buffer.buf)}
 box('-0Sand',0,2100,-135,1300,5500,20)
 for(let side of [-1,1]){
 for(let i=-2;i<21;i++){
 let y=i*256,x=side*585,h=120+((i+8)*(side+4)*37%210)
 box('-0csSandWall',x,y,h,188,256,h+150)
 box('SandTrim',x,y,h+12,204,256,15)
 box('SandTrim',x,y,18,194,256,14)
 box('SandWllWndw',side*489,y,107,6,100,76,0)
 box('SandWllDoor',side*488,y,-24,8,108,112,0)
 if(i%3===0){
 box('SandCrtLrgSd',side*423,y,-24,108,108,111,0)
 box('SandCrtLrgSd',side*432,y+10,62,86,86,86,0)
 box('red',side*447,y,126,105,166,6)
 }
 if(i%4===1){
 box('SandCCrete',side*548,y,h+70,82,90,62)
 box('ink',side*548,y,h+185,3,3,116)
 for(let l=0;l<3;l++)box('ink',side*548,y,h+175-l*15,58,3,2)
 }
 }}
 for(let y of [-320,4800])box('-0csSandWall',0,y,250,1200,70,400)
 for(let t of track){
 let {x,y,z,w,h,i,gate}=t,col=gate?'mint':'gold'
 face('-0Sand',[x-w/2-89,y+h/2,-134.8],[x+w/2,y+h/2,-134.8],[x+w/2,y-h/2,-134.8],[x-w/2-89,y-h/2,-134.8],1,1,.61)
 box('SandCCrete',x,y,z-8,w-8,h-8,z+128)
 box('ink',x,y,z-2,w,h,11)
 box(col,x,y,z-.5,w+1,h+1,4)
 box('SandRoad',x,y,z,w-6,h-6,2)
 for(let k of [-1,1]){
 box(col,x+k*(w/2-7),y,z+.15,4,h-8,1)
 if(gate){
 box('ink',x+k*(w/2+6),y,z+118,10,14,153)
 box(col,x+k*(w/2+6),y-8,z+116,6,3,115)
 }}
 if(gate){
 box('ink',x,y,z+128,w+22,14,14);box(col,x,y-8,z+125,w+18,2,7)
 }
 for(let k of [-1,1])face(col,[x,y+14,z+.3],[x+19*k,y-3,z+.3],[x+19*k,y-12,z+.3],[x,y+5,z+.3])
 }
 world=flush()
 }
 function draw(a){
 g.uniform3fv(tint,a.color||colors.white);g.bindTexture(T,a.tex);g.bindVertexArray(a.buffer.vao);g.drawArrays(g.TRIANGLES,0,a.buffer.n)
 }
 function frame(p,others,weapon,seq,time,bob){
 if(canvas.width!==innerWidth||canvas.height!==innerHeight){canvas.width=innerWidth;canvas.height=innerHeight}
 g.viewport(0,0,canvas.width,canvas.height);g.clear(g.COLOR_BUFFER_BIT|g.DEPTH_BUFFER_BIT);g.enable(g.DEPTH_TEST)
 g.uniform1f(aspect,canvas.width/canvas.height)
 g.uniform4f(axes,Math.sin(p.yaw),Math.cos(p.yaw),Math.sin(p.pitch),Math.cos(p.pitch))
 g.uniform3f(eye,0,0,0);g.uniform3f(off,0,0,0);g.uniform1i(mode,2);sky.forEach(draw)
 g.clear(g.DEPTH_BUFFER_BIT);g.uniform1i(mode,0);g.uniform3f(eye,p.x,p.y,p.z+62);world.forEach(draw)
 for(let o of others){
 if(Math.hypot(p.x-o.x,p.y-o.y)<25)continue
 g.uniform3f(off,o.x,o.y,o.z);player.forEach(draw)
 }
 g.clear(g.DEPTH_BUFFER_BIT);g.uniform1i(mode,1);g.uniform3f(off,0,Math.sin(bob)*.23,Math.cos(bob*2)*.18-.35)
 let m=knives[weapon];if(time>=m.duration(seq))seq=0
 g.uniformMatrix4fv(bones,false,m.pose(seq,time));m.parts.forEach(draw)
 }
 return {init,build,frame}
}

