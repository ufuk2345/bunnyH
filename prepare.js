const fs=require("fs"),z=require("zlib")
function save(n,b){fs.writeFileSync('game/'+n,b)}
for(let [f,n] of [['CT','flip'],['knife','classic']])save(n,fs.readFileSync('assets/'+f+'/v_knife.mdl'))
const wad=fs.readFileSync('cs16/cstrike/cs_dust.wad'),int=p=>wad.readInt32LE(p)
let textures={}
for(let j=0;j<int(4);j++){
 let p=int(int(8)+32*j),name=wad.toString('ascii',p,p+16).split('\0')[0]
 if(!['-0csSandWall','-0Sand','SandTrim','SandWllWndw','SandCCrete','SandCrtLrgSd','SandWllDoor','SandRoad'].includes(name))continue
 let w=int(p+16),h=int(p+20),pal=p+int(p+36)+w*h/64+2,buf=Buffer.alloc(w*h*3)
 for(let i=0;i<w*h;i++)wad.copy(buf,i*3,pal+3*wad[p+40+i],pal+3*wad[p+40+i]+3)
 textures[name]=[w,h,buf.toString('base64')]
}
for(let side of ['ft','bk','lf','rt','up','dn']){
 let b=fs.readFileSync('assets/cstrike/gfx/env/css_dust'+side+'.tga'),w=b.readUInt16LE(12),h=b.readUInt16LE(14),buf=Buffer.alloc(w*h*3)
 let k=18+b[0],i=0
 while(i<w*h){
 let t=b[2]==10?b[k++]:0
 for(let j=0;j<=(t&127);j++,i++){
 let q=((b[17]&32)?i:(h-1-Math.floor(i/w))*w+i%w)*3
 for(let l=0;l<3;l++)buf[q+l]=b[k+2-l]
 if(t<128||j==(t&127))k+=b[16]/8
 }}
 textures[side]=[w,h,buf.toString('base64')]
}
save('tex',JSON.stringify(textures))
