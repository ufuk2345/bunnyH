// Seamless sandstone, cast concrete and machined traction plates for the desktop build.
module.exports=function materials(textures){
 let seed=81425
 function rand(){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296}
 let hash=Float32Array.from({length:1024*1024},()=>rand()-.5)
 function noise(x,y,n,m=n){
 let a=x*n,b=y*m,i=a|0,j=b|0,u=a-i,v=b-j
 u*=u*(3-2*u);v*=v*(3-2*v)
 let k=i%n,l=(i+1)%n,h=j%m*1024,r=(j+1)%m*1024
 return (hash[h+k]*(1-u)+hash[h+l]*u)*(1-v)+(hash[r+k]*(1-u)+hash[r+l]*u)*v
 }
 const clamp=x=>Math.min(255,Math.max(0,x))
 for(let [key,size] of [['-0csSandWall',1024],['SandCCrete',1024],['SandRoad',1024],['-0Sand',512],['SandTrim',512]]){
 let b=Buffer.alloc(size*size*3)
 for(let y=0;y<size;y++)for(let x=0;x<size;x++){
 let u=x/size,v=y/size,i=(y*size+x)*3
 let broad=noise(u,v,4)*18+noise(u,v,16)*12
 let grain=noise(u,v,64)*11+noise(u,v,256)*14+noise(u,v,512)*12+(rand()-.5)*17
 let d=broad+grain,r=174,g=151,blue=121
 if(key==='-0csSandWall'){
 r=198;g=167;blue=128
 let a=v*8+noise(u,v,24)*.027+noise(u,v,128)*.016
 let row=Math.floor(a+8)%8
 let c=u*4+(row%2)*.5+noise(u,v,32)*.016+noise(u,v,128)*.012
 let dx=(c+4)%1*256,dy=(a+8)%1*128
 let edge=Math.min(dx,dy,256-dx,128-dy)
 d+=hash[row*4+Math.floor(c+4)%4]*29+noise(u,v,16,128)*12
 if(edge<2)d-=55+grain*.5
 else if(edge<6)d+=(dx<6||dy<6?22:-18)*(6-edge)/4
 else d-=Math.max(0,15-edge)*.7
 }else if(key==='SandCCrete'){
 r=158;g=147;blue=130
 let dx=x%512,dy=y%512
 if(dx<4||dy<4)d-=44
 if(dx===5||dy===5)d+=30
 let rad=Math.hypot(Math.abs(dx-256)-190,Math.abs(dy-256)-190)
 if(rad<10)d+=rad<8?-59:18
 d+=noise(u,v,256,8)*11
 }else if(key==='SandRoad'){
 r=87;g=94;blue=97
 d*=.7
 let dx=x%512,dy=y%512,edge=Math.min(dx,dy,512-dx,512-dy)
 if(edge<4)d-=50
 else if(edge<8)d+=dx<8||dy<8?29:-25
 let rad=Math.hypot(Math.abs(dx-256)-228,Math.abs(dy-256)-228)
 if(rad<10)d+=rad<6?18:-39
 if(edge>48){
 let a=(x+y)%48,c=(x-y+1200)%48
 if((a<6&&c<24)||(c>=24&&c<30&&a>=20))d+=a<3||c<27?12:-12
 }
 }else if(key==='SandTrim'){
 r=125;g=93;blue=67;d+=noise(u,v,4,128)*26
 if(y<34||y>477)d-=35
 }else {r=207;g=176;blue=135;d+=noise(u,v,32,128)*12}
 b[i]=clamp(r+d);b[i+1]=clamp(g+d);b[i+2]=clamp(blue+d)
 }
 textures[key]=[size,size,b.toString('base64')]
 }
 // Periodic materials. Keep a common world scale across neighbouring pieces.
 for(const key of ['travertine','blueTile','cedar','alloy','slate','water','kiln','basalt','magma','porcelain']){
 const N=512,b=Buffer.alloc(N*N*3)
 for(let y=0,i=0;y<N;y++)for(let x=0;x<N;x++){
 const u=x/N,v=y/N,a=noise(u,v,4),c=noise(u,v,13),fine=noise(u,v,81),grain=noise(u,v,228)*11+(rand()-.5)*10
 let d=a*21+c*12+fine*14+grain,rgb
 function courses(w,h,stagger,depth){
 let row=Math.floor(y/h),k=(x+(row%2)*stagger)%N
 let dx=k%w,dy=y%h,e=Math.min(dx,dy,w-dx,h-dy)
 d+=hash[27+row*32+Math.floor(k/w)]*18
 if(e<1.2)d-=depth
 else if(e<3.4)d+=dx<4||dy<4?17:-13
 }
 switch(key){
 case 'travertine':
 rgb=[213,199,168];courses(256,128,128,29)
 d+=noise(u,v,8,128)*10-55*Math.max(0,fine-.28);break
 case 'blueTile':
 rgb=[48,123,136];courses(64,64,0,-50);d+=9*Math.sin((u+v)*Math.PI*16);break
 case 'cedar':
 rgb=[165,112,70];courses(64,512,0,51)
 d+=noise(u,v,188,6)*31+Math.sin(2*Math.PI*(u*115+a*3+c))*6;break
 case 'alloy':
 rgb=[140,161,173];courses(256,256,0,47);d=d*.66+noise(u,v,220,5)*8
 if(Math.hypot(Math.abs(x%256-128)-112,Math.abs(y%256-128)-112)<4)d-=46
 break
 case 'slate':
 rgb=[99,121,139];courses(256,128,128,34);d+=noise(u,v,97,34)*15;break
 case 'porcelain':
 rgb=[214,226,226];courses(128,128,0,35);d*=.66;break
 case 'kiln':
 rgb=[172,87,57];courses(128,48+16,64,27);break
 case 'basalt':
 rgb=[87,81,93];d+=noise(u,v,31,7)*27;courses(256,128,128,25);break
 case 'water':case 'magma':{
 let hot=key==='magma',s=noise(u,v,8,14)+.36*noise(u,v,20,33)+.09*fine
 let rim=Math.max(0,1-Math.abs(s)*13)**2
 rgb=hot?[197+55*rim,57+135*rim,23+36*rim]:[44+65*rim,141+66*rim,158+58*rim]
 d=d*.48+s*40;break
 }
 }
 for(let channel of rgb)b[i++]=clamp(channel+d)
 }
 textures[key]=[N,N,b.toString('base64')]
 }
}
