using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Net;
partial class Window{
 static readonly string[] Difficulty=["Kolay","Zor","Uzman","Teknik","Hız","Kolay","Hareketli","Uzman"];
 int tab,filterMap=-1,pingLimit;
 bool available;
 void Profile(int n){
 cfg.Detail=cfg.Profile=n;cfg.Shine=cfg.Shadow=n;cfg.Fog=n!=0;cfg.Cap=new[]{60,120,240}[n];
 }
 void Navigate(string dest){
 if(page=="rooms"){net?.Dispose();net=null;autoJoin=false;}
 if(dest=="rooms"){tab=roomPage=0;Browse();}else Change(dest);
 }
 void Lobby(Graphics g){
 buttons.Clear();g.ResetTransform();g.Clear(Color.Transparent);
 g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.SmoothingMode=SmoothingMode.AntiAlias;
 int width=ui.Width,height=ui.Height;
 float scale=Math.Min(width/1344f,height/756f);
 int S(float x)=>(int)Math.Round(x*scale);
 int off=(height-S(756))/2;
 Rectangle R(int x,int y,int w,int h)=>new(S(x),off+S(y),S(w),S(h));
 Color C(int r,int b,int c,int a=255)=>Color.FromArgb(a,r,b,c);
 var gold=C(255,191,61);var ink=C(15,20,26);var white=C(245,247,248);var mute=C(173,185,196);
 var edge=C(130,151,168,78);var pane=C(22,29,36,245);var field=C(43,53,63,211);var green=C(102,225,160);
 void Box(Rectangle r,Color bg,Color? stroke=null,int radius=6){
 if(r.Width<1||r.Height<1)return;
 using var brush=new SolidBrush(bg);
 if(radius==0){g.FillRectangle(brush,r);return;}
 using var path=new GraphicsPath();int d=Math.Max(1,Math.Min(Math.Min(r.Width,r.Height),S(radius*2)));
 path.AddArc(r.X,r.Y,d,d,180,90);path.AddArc(r.Right-d,r.Y,d,d,270,90);
 path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.X,r.Bottom-d,d,d,90,90);path.CloseFigure();
 g.FillPath(brush,path);
 if(stroke.HasValue){using var pen=new Pen(stroke.Value,Math.Max(1,scale));g.DrawPath(pen,path);}
 }
 void Txt(string t,Rectangle r,int size,Color color,bool bold=false,bool center=false,string family="Segoe UI"){
 using var font=new Font(family,Math.Max(11,S(size)),bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
 using var b=new SolidBrush(color);
 using var f=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter};
 g.DrawString(t,font,b,r,f);
 }
 void Glyph(string t,Rectangle r,int size,Color color)=>Txt(t,r,size,color,false,true,"Segoe MDL2 Assets");
 void Rule(int x,int y,int w)=>Box(new(S(x),off+S(y),S(w),1),edge,null,0);
 bool Hit(Rectangle r,Action act){buttons.Add((r,act));return r.Contains(pointer);}
 void Btn(int x,int y,int w,int h,string label,Action act,bool primary=false,bool selected=false,int size=16){
 var r=R(x,y,w,h);bool hot=Hit(r,act);
 Box(r,primary?(hot?C(255,218,133):gold):selected?C(78,61,32,232):hot?C(62,74,84):field,hot||selected?gold:edge);
 Txt(label,r,size,primary?ink:selected?gold:white,true,true);
 }
 void Card(int x,int y,int w,int h,string title,Action close){
 Box(R(x+3,y+7,w,h),C(0,0,0,58),null,11);
 Box(R(x,y,w,h),pane,C(132,151,166,132),11);
 Txt(title,R(x+20,y+9,w-74,41),20,white,true);
 var exit=R(x+w-51,y+6,44,44);
 Glyph("\uE711",exit,16,Hit(exit,close)?gold:mute);
 }
 string agent=cfg.Agent==0?"SAS":"PHOENIX";
 void SwapAgent(){cfg.Agent=1-cfg.Agent;Save();}
 bool home=p==null&&page!="inventory";
 if(home){
 int rail=S(365);
 using var shade=new LinearGradientBrush(new Rectangle(0,0,rail,height),C(10,15,21,254),C(17,26,34,233),75f);
 g.FillRectangle(shade,0,0,rail,height);
 Box(new(0,0,S(65),height),C(7,13,19,158),null,0);
 Box(new(S(65),0,1,height),edge,null,0);
 Box(new(rail,0,1,height),edge,null,0);
 using(var icon=new Icon(typeof(Window).Assembly.GetManifestResourceStream("app.ico"),128,128))
 g.DrawIcon(icon,R(1,13,64,64));
 Txt("BUNNYH",R(87,23,202,66),53,white,false,false,"Impact");
 Txt("1.6",R(266,32,64,35),20,gold,true);
 Txt("PARKUR     /     v1.6.2",R(90,84,215,22),13,mute,true);
 Txt("OYNA",R(89,151,81,31),17,gold,true);Rule(155,168,183);
 string[] names=["SUNUCU BUL","YENİ OYUN","SUNUCU KUR","ENVANTER","SEÇENEKLER","ÇIKIŞ"];
 string[] symbols=["\uE721","\uE768","\uE710","\uE821","\uE713","\uE8BB"];
 string[] pages=["rooms","start","host","inventory","settings","exit"];
 for(int i=0;i<6;i++){
 int n=i,y=193+57*i+(i>=3?38:0);var rect=R(90,y,250,48);
 bool hot=Hit(rect,()=>{if(n==5)Close();else Navigate(pages[n]);});
 bool on=page==pages[i]||page=="main"&&i==0;
 if(on)Box(Rectangle.Inflate(rect,S(4),S(4)),C(255,186,57,18));
 Box(rect,on?C(93,71,32,159):hot?C(56,66,76):C(33,43,54,193),hot||on?gold:edge);
 if(on)Box(R(90,y+1,4,46),gold,null,2);
 Glyph(symbols[i],R(98,y,34,48),20,on?gold:mute);
 Txt(names[i],R(134,y,197,48),17,hot?gold:white,true);
 if(i==0){Box(R(287,y+14,44,21),C(97,72,28),gold,4);Txt("LAN",R(287,y+13,44,22),12,gold,true,true);}
 }
 Rule(90,377,250);
 string[] side=["\uE80F","\uE839","\uE821","\uE713","\uE8BB"];
 string[] links=["main","rooms","inventory","settings","exit"];
 for(int j=0;j<5;j++){
 int n=j;var r=R(0,j==4?686:230+j*60,65,54);
 bool hot=Hit(r,()=>{if(n==4)Close();else Navigate(links[n]);});
 if(page==links[j]){Box(r,C(255,190,66,29),null,0);Box(new(0,r.Y,S(4),r.Height),gold,null,0);}
 Glyph(side[j],r,22,hot||page==links[j]?gold:mute);
 }
 var profile=R(90,647,250,80);
 Box(profile,field,Hit(profile,()=>edit="nick")||edit=="nick"?gold:edge);
 Glyph("\uE77B",R(96,655,52,58),27,gold);Box(R(132,698,10,10),green);
 Txt(cfg.Nick+(edit=="nick"?" |":""),R(155,655,177,28),17,white,true);
 int finished=cfg.Best.Count(x=>x>0);
 Txt(finished+" / 8 parkur tamamlandı",R(155,683,177,21),13,mute);
 Box(R(156,711,158,4),edge);Box(R(156,711,158*finished/8,4),gold);
 int ax=(int)(width/scale*.84f)-130;
 var ar=R(ax,619,260,58);
 Box(ar,pane,Hit(ar,SwapAgent)?white:gold,9);
 Glyph("\uE76B",R(ax+3,619,45,58),16,gold);Glyph("\uE76C",R(ax+212,619,45,58),16,gold);
 Txt(agent,R(ax+46,621,168,50),20,white,true,true);
 Glyph("\uE70D",R(ax+104,662,52,32),24,gold);
 }
 if(page=="rooms"){
 Card(394,157,540,443,"SUNUCU TARAYICI",LeaveRoom);
 string[] titles=["Tüm odalar","Bu bilgisayar","Favoriler"];
 for(int j=0;j<3;j++){
 int n=j;var r=R(414+j*145,211,135,35);bool hover=Hit(r,()=>{tab=n;roomPage=0;});
 Txt(titles[j],r,15,tab==j||hover?white:mute,true,true);
 if(tab==j)Box(R(414+j*145,245,135,3),gold,null,0);
 }
 Rule(414,248,500);
 Btn(414,263,165,33,filterMap<0?"Tüm haritalar  ›":Course(filterMap)+"  ›",()=>filterMap=filterMap==7?-1:filterMap+1,false,filterMap>=0,14);
 Btn(587,263,142,33,pingLimit==0?"Tüm pingler  ›":"≤ "+pingLimit+" ms",()=>pingLimit=pingLimit switch{0=>40,40=>80,80=>150,_=>0},false,pingLimit>0,14);
 Btn(737,263,129,33,"Boş yer",()=>available=!available,false,available,14);
 var refresh=R(875,263,39,33);Glyph("\uE72C",refresh,17,Hit(refresh,net.Refresh)?gold:mute);
 var rooms=net.Rooms.Values.Where(a=>(tab==0||tab==1&&IPAddress.IsLoopback(a.Address.Address)||tab==2&&cfg.Stars.Contains(a.Address.ToString()))&&(filterMap<0||filterMap==a.Map)&&(!available||a.Count<Lan.Capacity)&&(pingLimit==0||a.Ping>=0&&a.Ping<=pingLimit)).OrderByDescending(a=>IPAddress.IsLoopback(a.Address.Address)).ThenBy(a=>a.Address.ToString()).ToArray();
 roomPage=Math.Clamp(roomPage,0,Math.Max(0,(rooms.Length-1)/4));
 int row=0;
 foreach(var room in rooms.Skip(roomPage*4).Take(4)){
 int y=309+row++*48;string key=room.Address.ToString();bool star=cfg.Stars.Contains(key);
 Box(R(414,y,500,43),field,edge);
 var fav=R(415,y,37,43);
 Glyph(star?"\uE735":"\uE734",fav,15,Hit(fav,()=>{if(star)cfg.Stars.Remove(key);else cfg.Stars.Add(key);Save();})||star?gold:mute);
 Txt(room.Name,R(454,y,159,22),15,white,true);
 Txt(Course(room.Map)+"   /   "+(IPAddress.IsLoopback(room.Address.Address)?"Bu PC":room.Address.Address.ToString()),R(454,y+20,216,22),13,mute);
 Txt(room.Count+"/"+Lan.Capacity,R(661,y,64,43),14,white,true,true);
 Txt(room.Ping<0?"—":room.Ping+" ms",R(726,y,76,43),14,green,true,true);
 if(room.Count<Lan.Capacity)Btn(812,y+6,94,31,"BAĞLAN",()=>Start(false,room),true,false,14);
 else Txt("DOLU",R(812,y,94,43),14,mute,true,true);
 }
 if(rooms.Length==0){
 Txt(autoJoin?"İlk pencereye bağlanılıyor…":tab==2?"Favori oda bulunamadı":"Açık oda bulunamadı",R(415,329,498,37),20,white,true,true);
 Txt("İlk pencerede ESC ile parkuru ağa açabilirsin.",R(415,367,498,32),15,mute,false,true);
 Btn(530,416,268,42,"16 kişilik oda kur",()=>Navigate("host"),true);
 }
 Txt(rooms.Length+" oda",R(416,500,160,30),14,mute);
 if(rooms.Length>4){Btn(830,502,38,27,"‹",()=>roomPage--);Btn(875,502,38,27,"›",()=>roomPage++);}
 Rule(414,534,500);
 Btn(414,548,266,36,ip+(edit=="ip"?" |":ip==""?"Sunucu IP adresi":""),()=>edit="ip",false,edit=="ip",14);
 Btn(691,548,87,36,"Ara",Search);
 Btn(790,548,124,36,"Oda kur",()=>Navigate("host"));
 }
 if(page is "start" or "host"){
 bool host=page=="host";
 Card(394,125,540,508,host?"SUNUCU KUR    /    16 KİŞİ":"YENİ OYUN",()=>Navigate("main"));
 Txt("Oyuncu",R(416,186,113,41),16,mute);
 Btn(529,186,383,41,cfg.Nick+(edit=="nick"?" |":""),()=>edit="nick",false,edit=="nick");
 Txt("PARKUR SEÇ",R(416,239,178,30),14,gold,true);Rule(540,255,372);
 for(int j=0;j<8;j++){
 int n=j,x=416+j%2*252,y=280+j/2*55;
 var r=R(x,y,244,48);bool hover=Hit(r,()=>cfg.Map=map=n);
 Box(r,n==map?C(86,67,35):field,n==map||hover?gold:edge);
 Txt(Course(n),R(x+13,y,146,48),17,white,true);
 Txt((render.Tracks[n].Length-1)+" etap",R(x+152,y,89,48),14,n==map?gold:mute,false,true);
 }
 Txt(Difficulty[map]+"     /     Kişisel rekor   "+Format(cfg.Best[map]),R(416,503,496,37),15,mute);
 if(host){
 Btn(416,560,240,49,"LAN odası aç   ·   1/16",()=>Start(true),true);
 Btn(667,560,245,49,"Oda aç + yerel oyuncu",()=>{Start(true);if(net?.Host==true){Change("pause");Invite();}});
 }else Btn(416,560,496,49,"OYUNA BAŞLA",()=>Start(),true);
 }
 if(p!=null)Box(new(0,0,width,height),C(6,11,17,133),null,0);
 if(page=="pause"){
 Card(68,87,418,582,"DURAKLATILDI",()=>Change("game"));
 Txt(Course(map),R(92,150,365,52),32,white,true);
 Txt(net==null?"Tek oyuncu":net.Host?"Oda sahibi    /    "+(others.Count+1)+"/16 oyuncu":"Yerel ağ    /    "+(others.Count+1)+"/16 oyuncu",R(93,201,365,30),15,gold,true);
 Btn(92,252,370,50,"DEVAM ET",()=>Change("game"),true);
 if(!RoundActive)Btn(92,311,370,46,"Yeniden başla",()=>{ResetRun();Change("game");});
 else Txt("Yarış sürüyor",R(92,311,370,46),16,gold,true,true);
 if(net==null||net.Host){
 if(others.Count+1<Lan.Capacity)Btn(92,374,370,47,"Bu PC’den oyuncu ekle   +",Invite,false,true);
 else Txt("Oda dolu   ·   16/16",R(92,374,370,47),16,gold,true,true);
 if(net==null)Btn(92,430,370,42,"Parkuru yerel ağa aç",()=>Share());
 else Txt(local,R(92,430,370,42),15,mute,false,true);
 }
 Rule(92,489,370);
 Btn(92,510,179,44,"Seçenekler",()=>Change("settings"));
 Btn(280,510,182,44,agent+"   ›",SwapAgent);
 Btn(92,566,370,44,net?.Host==true?"Odayı kapat":"Ana menü",LeaveRoom);
 Txt("ESC    Devam et",R(92,621,218,31),14,mute);
 Btn(361,618,101,35,"Çıkış",Close);
 }
 if(page=="inventory"){
 Card(52,105,404,545,"ENVANTER",()=>Navigate("main"));
 for(int j=0;j<9;j++){int n=j;Btn(72+j%3*123,188+j/3*55,116,46,Render.Names[j],()=>Equip(n),false,cfg.Weapon==j,15);}
 Btn(72,373,362,45,"Kaplama     /     "+Render.Skins[cfg.Skin]+"    ›",NextSkin);
 Btn(72,426,362,45,"Eldiven     /     "+Render.Gloves[cfg.Glove]+"    ›",()=>{cfg.Glove=(cfg.Glove+1)%5;render.ShowHands=true;Animate(4);});
 Btn(72,479,362,45,render.ShowHands?"Bıçağı tek başına göster":"Elde incele",()=>{render.ShowHands=!render.ShowHands;Animate(4);});
 Txt("Döndürmek için fare tekerleğini kullan",R(72,529,362,38),14,mute,false,true);
 Btn(72,580,362,46,"Kuşan ve dön",()=>{Save();Navigate("main");},true);
 }
 if(page=="settings"){
 int x=home?394:346;
 void Back(){Save();Change(p==null?"main":"pause");}
 Card(x,64,644,627,"SEÇENEKLER",Back);
 string[] profiles=["Hız","Dengeli","Kalite"];
 for(int j=0;j<3;j++){int n=j;Btn(x+22+j*201,136,193,43,profiles[j],()=>Profile(n),false,cfg.Profile==j);}
 Txt("GÖRÜNTÜ",R(x+22,199,270,33),14,gold,true);
 Txt("OYUN",R(x+332,199,270,33),14,gold,true);
 void Row(int i,string label,string val,Action act){
 int dx=x+(i>=7?332:22),y=241+i%7*49;
 var r=R(dx,y,290,42);bool hot=Hit(r,act);
 Box(r,hot?C(60,71,80):field,hot?gold:edge);
 Txt(label,R(dx+11,y,149,42),15,mute);
 Txt(val+"   ›",R(dx+153,y,134,42),14,hot?gold:white,true,true);
 }
 var resolution=Sizes[cfg.Resolution];
 Row(0,"Ekran modu",full?"Tam ekran":"Pencere",ToggleFull);
 Row(1,"Çözünürlük",cfg.Resolution==0?(full?"Doğal":"Varsayılan"):$"{resolution.Width} × {resolution.Height}",Resolution);
 Row(2,"Dikey eşitleme",!render.CanSync?"Sürücü":cfg.VSync?"Açık":"Kapalı",ToggleSync);
 string[] level=["Kapalı","Düşük","Yüksek"];
 Row(3,"Doku filtreleme",new[]{"Çift doğrusal","Üç doğrusal","Yüksek"}[cfg.Detail],()=>cfg.Detail=(cfg.Detail+1)%3);
 Row(4,"Gölgeler",level[cfg.Shadow],()=>cfg.Shadow=(cfg.Shadow+1)%3);
 Row(5,"Bıçak yansımaları",level[cfg.Shine],()=>cfg.Shine=(cfg.Shine+1)%3);
 Row(6,"Sis yoğunluğu",cfg.Fog?new[]{"Hafif","Normal","Yoğun"}[cfg.Mist]:"Kapalı",()=>{if(!cfg.Fog){cfg.Fog=true;cfg.Mist=0;}else if(cfg.Mist==2)cfg.Fog=false;else cfg.Mist++;});

 Row(7,"FPS sınırı",cfg.Cap.ToString(),()=>cfg.Cap=cfg.Cap switch{60=>120,120=>144,144=>240,240=>360,_=>60});
 Row(8,"Görüş açısı",cfg.Fov+"°",()=>cfg.Fov=cfg.Fov>=105?75:cfg.Fov+5);
 Row(9,"Zıplama",cfg.Auto?"Otomatik":"Manuel",()=>cfg.Auto=!cfg.Auto);
 Row(10,"Ghost",cfg.Ghost?"Açık":"Kapalı",()=>cfg.Ghost=!cfg.Ghost);
 Row(11,"Karakter",agent,SwapAgent);
 Txt("Fare hassasiyeti",R(x+332,489,279,35),15,mute);
 Btn(x+332,535,64,42,"−",()=>cfg.Sens=Math.Max(3,cfg.Sens-1));
 Txt(cfg.Sens.ToString(),R(x+400,535,151,42),17,white,true,true);
 Btn(x+558,535,64,42,"+",()=>cfg.Sens=Math.Min(35,cfg.Sens+1));
 Rule(x+22,599,600);
 Txt("F11    Ekran modu",R(x+22,622,279,44),15,mute);
 Btn(x+332,621,290,46,"Kaydet ve dön",Back,true);
 }
 if(message!=""){
 Box(R(383,699,575,43),ink,edge);
 Txt(message,R(387,699,567,43),15,gold,true,true);
 }
 }
}
