using System.Drawing.Drawing2D;
partial class Window{
 static readonly Color Mint=Color.FromArgb(255,198,67),Dark=Color.FromArgb(10,23,34),Muted=Color.FromArgb(215,221,196),Panel=Color.FromArgb(196,21,29,23);
 static string Format(float t)=>t<=0?"—":TimeSpan.FromSeconds(t).ToString(@"mm\:ss\.fff");
 static readonly string[] Courses=["Avlu","Dar Geçit","Kanyon","Sarnıç","Neon","Adalar","Fabrika","Lav"];
 static string Course(int i)=>Courses[i];
 int roomPage;
 void PaintUi(){
 if(ui.Size!=ClientSize){ui.Dispose();ui=new Bitmap(ClientSize.Width,ClientSize.Height);}
 using var g=Graphics.FromImage(ui);
 if(!locked){Lobby(g);return;}
 g.ScaleTransform(ui.Width/1280f,ui.Height/720f);
 g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 void TextAt(string s,int x,int y,int size,Color color,bool bold=true){
 using var font=new Font("Tahoma",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
 using var brush=new SolidBrush(color);g.DrawString(s,font,brush,x,y);
 }
 void Fill(Rectangle r,Color c){
 using var b=new SolidBrush(c);g.FillRectangle(b,r);
 using var edge=new SolidBrush(Color.FromArgb(174,242,185,59));
 g.FillRectangle(edge,r.X,r.Y,3,r.Height);
 }
 buttons.Clear();

 if(!watch&&!p.done&&p.stage<p.Finish){
 var goal=render.Tracks[map][p.stage+1].At(p.time);
 float turn=MathF.Atan2(goal.X-p.x,goal.Y-p.y)-p.yaw;
 var state=g.Save();
 g.TranslateTransform(326,58);g.RotateTransform(turn*180/MathF.PI);
 using var dark=new SolidBrush(Panel);using var gold=new SolidBrush(Color.FromArgb(255,196,39));
 g.FillEllipse(dark,-23,-23,46,46);
 g.FillPolygon(gold,new Point[]{new(0,-16),new(12,12),new(0,6),new(-12,12)});
 g.Restore(state);
 }
 if(fps>0){Fill(new(28,101,104,33),Panel);TextAt(fps+" FPS",41,106,16,Mint);}
 Fill(new(28,24,266,68),Panel);TextAt(Course(map).ToUpperInvariant()+"   /   "+(Target?.Stage??p.stage)+" / "+p.Finish,45,32,19,Mint);
 TextAt(p.falls+" düşüş     •     Kayıt "+p.cp,45,59,15,Muted);
 Fill(new(535,24,210,55),Panel);TextAt(Target!=null?Format(Target.Time):p.time==0?"00:00.000":Format(p.time),568,31,27,Color.White);
 Fill(new(965,24,286,68),Panel);
 TextAt(net==null?"TEK OYUNCU":(net.Host?"ODA SAHİBİ":"LAN")+"   •   "+(1+others.Count)+"/16 kişi",982,32,17,Mint);
 TextAt(net?.Host==true?local:"En iyi   "+Format(cfg.Best[map]),982,58,15,Muted);
 using(var aim=new Pen(Color.FromArgb(192,255,121),2)){
 for(int sign=-1;sign<=1;sign++){g.DrawLine(aim,640+3*sign,360,640+10*sign,360);g.DrawLine(aim,640,360+3*sign,640,360+10*sign);}
 }
 Fill(new(560,598,160,50),Panel);TextAt($"{p.Speed,3:0}  u/s",589,605,24,Color.White);
 if(p.time<6||practice||watch){Fill(new(280,666,720,36),Panel);TextAt(net==null?(practice?"P   Çık      Z   Kaydet      X   Dön      Q   Kayıt noktası      ESC   Menü":"R  Baştan    Q  Kayıt    P  Antrenman    G  Ghost    F  İncele    ESC  Menü"):(net.Host?"F6  Yarış başlat     ":"")+"T  Sohbet     F7  İzle     TAB  Sıralama     Q  Kayıt",308,673,16,Muted);}
 Fill(new(1015,599,237,39),Panel);
 TextAt((cfg.Weapon+1)+"   "+Render.Names[cfg.Weapon]+"   ·   "+Render.Skins[cfg.Skin],1030,608,15,Mint);
 if(net!=null&&(typing||Lan.Now-net.ChatAt<7500)){
 int cy=545-24*net.Chat.Count;
 foreach(var line in net.Chat){Fill(new(26,cy,830,24),Panel);TextAt(line,35,cy+1,14,Color.White);cy+=24;}
 if(typing){Fill(new(26,550,830,32),Panel);TextAt("› "+draft+"|",35,555,15,Mint);}
 }
 string hint=Countdown?"Yarış   •   "+Math.Ceiling((net.StartAt-Lan.Now)/1000d):
 Target is Racer target?"İzleniyor   •   "+target.Name+"    /    Boşluk ile değiştir":
 Lan.Now<noticeEnd?notice:practice?"ANTRENMAN   •   Rekor kaydedilmez":"";
 if(offsetSpawn&&!watch&&p.time<5&&hint=="")hint="Deneme başlangıcı   •   Süreli koşu için R";
 if(hint!=""){Fill(new(392,158,496,39),Panel);TextAt(hint,419,166,17,Mint);}
 if(!watch&&p.Sliding){Fill(new(515,110,250,40),Panel);TextAt("KAYMA     /     A  ·  D",565,119,17,Mint);}
 if(held.Contains(Keys.Tab)){
 var sorted=others.Append(Me()).Where(o=>!o.Watching).OrderBy(o=>RoundActive?(o.Done?o.Time:float.MaxValue):o.Best==0?float.MaxValue:o.Best).ThenByDescending(o=>o.Stage).ToArray();
 Fill(new(365,94,550,70+sorted.Length*26),Panel);
 TextAt("OYUNCU",390,113,16,Mint);TextAt("ETAP",678,113,16,Mint);TextAt(RoundActive?"YARIŞ":"REKOR",768,113,16,Mint);
 int y=148;
 foreach(var racer in sorted){TextAt(racer.Name,390,y,16,Color.White);TextAt(racer.Stage.ToString(),678,y,16,Muted);TextAt(Format(RoundActive?racer.Time:racer.Best),768,y,16,Color.White);y+=26;}
 }else if(p.done&&!watch){
 Fill(new(410,265,460,166),Panel);TextAt("Parkur tamamlandı",479,283,32,Mint);
 TextAt(Format(p.time)+"     •     "+p.falls+" düşüş",515,337,21,Color.White);
 TextAt(RoundActive?"TAB ile sıralama":"R ile yeniden başla",550,382,17,Muted);
 }
 return;
 }
}
