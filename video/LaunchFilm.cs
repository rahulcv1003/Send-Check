using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

internal static class LaunchFilm {
 const int W=1920,H=1080,Fps=30,S=1600;
 const double Beat=60.0/112.0, Bar=4*Beat;
 static readonly int Frames=(int)Math.Round(26*Bar*Fps);
 static readonly Color Stage=Color.FromArgb(15,18,24), White=Color.FromArgb(251,252,252), Ink=Color.FromArgb(23,30,42), Sub=Color.FromArgb(111,124,142), Soft=Color.FromArgb(226,231,239), Blue=Color.FromArgb(81,145,247), DeepBlue=Color.FromArgb(25,59,102), Amber=Color.FromArgb(222,96,41), Lime=Color.FromArgb(177,236,137), Modal=Color.FromArgb(23,34,53), Row=Color.FromArgb(45,60,83);
 static readonly Font Hero=new Font("Segoe UI",70,FontStyle.Bold,GraphicsUnit.Pixel), XL=new Font("Segoe UI",52,FontStyle.Bold,GraphicsUnit.Pixel), L=new Font("Segoe UI",34,FontStyle.Bold,GraphicsUnit.Pixel), M=new Font("Segoe UI",25,FontStyle.Regular,GraphicsUnit.Pixel), MB=new Font("Segoe UI",25,FontStyle.Bold,GraphicsUnit.Pixel), SM=new Font("Segoe UI",18,FontStyle.Regular,GraphicsUnit.Pixel), SB=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel), XS=new Font("Segoe UI",14,FontStyle.Regular,GraphicsUnit.Pixel), Mono=new Font("Consolas",22,FontStyle.Bold,GraphicsUnit.Pixel);
 static Bitmap Icon; static short[] Narration; static double Duck=1; static readonly byte[] Video=new byte[W*H*3/2], AudioBytes=new byte[S*4];
 static float C(double x){return (float)Math.Max(0,Math.Min(1,x));}
 static float Ease(double x){float q=C(x);return q*q*(3-2*q);}
 static float P(double t,double a,double b){return Ease((t-a)/(b-a));}
 static float Mix(float a,float b,float t){return a+(b-a)*t;}
 static Color A(Color c,double v){return Color.FromArgb((int)(255*C(v)),c);}
 static GraphicsPath Rounded(float x,float y,float w,float h,float r){var p=new GraphicsPath();r=Math.Min(r,Math.Min(w,h)/2);float d=2*r;if(d<=0){p.AddRectangle(new RectangleF(x,y,w,h));return p;}p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;}
 static void Rect(Graphics g,float x,float y,float w,float h,Color c){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
 static void Round(Graphics g,float x,float y,float w,float h,float r,Color c,Color? border=null,float stroke=1){using(var p=Rounded(x,y,w,h,r))using(var b=new SolidBrush(c)){g.FillPath(b,p);if(border.HasValue)using(var pen=new Pen(border.Value,stroke))g.DrawPath(pen,p);}}
 static void Text(Graphics g,string s,Font f,Color c,float x,float y){using(var b=new SolidBrush(c))g.DrawString(s,f,b,x,y,StringFormat.GenericTypographic);}
 static float Width(Graphics g,string s,Font f){return g.MeasureString(s,f,PointF.Empty,StringFormat.GenericTypographic).Width;}
 static void Center(Graphics g,string s,Font f,Color c,float x,float y){Text(g,s,f,c,x-Width(g,s,f)/2,y);}
 static void Line(Graphics g,float x,float y,float xx,float yy,Color c,float w=1){using(var p=new Pen(c,w){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(p,x,y,xx,yy);}
 static void Ellipse(Graphics g,float x,float y,float w,float h,Color c){using(var b=new SolidBrush(c))g.FillEllipse(b,x,y,w,h);}
 static void Shadow(Graphics g,float x,float y,float w,float h,float r){for(int i=20;i>1;i-=3)Round(g,x-i,y-i+10,w+2*i,h+2*i,r+i,Color.FromArgb(13,0,0,0));}
 static void IconAt(Graphics g,float x,float y,float size){var st=g.Save();using(var path=new GraphicsPath()){path.AddEllipse(x,y,size,size);g.SetClip(path);g.DrawImage(Icon,x,y,size,size);}g.Restore(st);}
 static void Cross(Graphics g,float x,float y,Color c){Line(g,x-4,y-4,x+4,y+4,c,1.7f);Line(g,x+4,y-4,x-4,y+4,c,1.7f);}
 static void Tick(Graphics g,float x,float y,float r,Color color,float progress=1){using(var pen=new Pen(color,3){StartCap=LineCap.Round,EndCap=LineCap.Round}){float a=Math.Min(1,progress*2),b=Math.Max(0,progress*2-1);g.DrawLine(pen,x-r*.55f,y,x-r*.55f+r*.41f*a,y+r*.37f*a);if(b>0)g.DrawLine(pen,x-r*.14f,y+r*.37f,x-r*.14f+r*.75f*b,y+r*.37f-r*.81f*b);}}
 static void Cursor(Graphics g,float x,float y,float opacity=1,float pulse=0){if(opacity<=0)return;if(pulse>0){using(var pen=new Pen(A(Blue,(1-pulse)*.8),3))g.DrawEllipse(pen,x-6-pulse*25,y-6-pulse*25,12+pulse*50,12+pulse*50);}using(var p=new GraphicsPath()){p.AddPolygon(new[]{new PointF(x,y),new PointF(x+2,y+26),new PointF(x+10,y+18),new PointF(x+16,y+30),new PointF(x+21,y+27),new PointF(x+15,y+15),new PointF(x+27,y+14)});using(var b=new SolidBrush(A(White,opacity)))g.FillPath(b,p);using(var pen=new Pen(A(Ink,opacity),1.5f))g.DrawPath(pen,p);}}
 static string Typed(string text,double t,double start,double stop){int count=(int)Math.Floor(C((t-start)/(stop-start))*text.Length);return text.Substring(0,Math.Max(0,Math.Min(text.Length,count)));}
 static void MessageText(Graphics g,double t,bool finished=false){
   float x=258,y=308;string name=t<17.9?"[NAME]":t<20.1?Typed("Maya",t,18.4,20.0):"Maya";
   string link=t<23.0?"[LINK]":t<26.4?Typed("example.com/portfolio",t,23.5,26.3):"example.com/portfolio";
   bool nameSel=t>=17.45&&t<18.4,linkSel=t>=22.4&&t<23.5;
   string a=t<2.6?Typed("Hi [NAME],",t,.2,2.3):"Hi "+name+",";
   if(t>=2.6&&t<18.4&&t>2.9){float hx=x+Width(g,"Hi ",M),hw=Width(g,name,M);
     Color hl=nameSel?Color.FromArgb(190,216,255):Color.FromArgb(255,236,210);Round(g,hx-2,y-1,hw+4,33,5,hl);}
   Text(g,a,M,Ink,x,y);
   if(t<2.6)Line(g,x+Width(g,a,M)+1,y+2,x+Width(g,a,M)+1,y+31,DeepBlue,2);
   if(t>2.4){string b=t<4.4?Typed("Here is my portfolio: [LINK].",t,2.4,4.2):"Here is my portfolio: "+link+".";
     if(t>4.4&&t<23.5){float hx=x+Width(g,"Here is my portfolio: ",M);Round(g,hx-2,y+61,Width(g,link,M)+4,33,5,linkSel?Color.FromArgb(190,216,255):Color.FromArgb(255,236,210));}
     Text(g,b,M,Ink,x,y+62);if(t<4.4)Line(g,x+Width(g,b,M)+1,y+64,x+Width(g,b,M)+1,y+93,DeepBlue,2);}
   if(t>4.0){Text(g,Typed("Best,",t,4,4.55),M,Ink,x,y+126);Text(g,Typed("Alex",t,4.55,5.05),M,Ink,x,y+161);}
   if(t>=18.4&&t<20.1){float xx=x+Width(g,"Hi "+name,M);Line(g,xx+1,y+2,xx+1,y+31,Blue,2);}
   if(t>=23.5&&t<26.4){float xx=x+Width(g,"Here is my portfolio: "+link,M);Line(g,xx+1,y+64,xx+1,y+93,Blue,2);}
 }
 static void Composer(Graphics g,double t){
   Shadow(g,210,108,860,506,20);Round(g,210,108,860,506,20,White,Soft);
   Round(g,210,108,860,57,19,Color.FromArgb(238,242,247));Rect(g,210,141,860,24,Color.FromArgb(238,242,247));
   Text(g,"New message",SB,Ink,235,127);Line(g,989,138,1001,138,Sub,1.8f);Round(g,1010,132,11,11,1,Color.FromArgb(238,242,247),Sub,1.5f);Cross(g,1040,138,Sub);
   Text(g,"To",SM,Sub,238,184);Text(g,"Maya Chen",SM,Ink,333,184);Line(g,238,217,1043,217,Soft);Text(g,"Subject",SM,Sub,238,235);Text(g,"Application - Northstar",SM,Ink,333,235);Line(g,238,268,1043,268,Soft);
   MessageText(g,t);
   Round(g,238,549,145,44,22,DeepBlue);Center(g,"Simulate send",SB,White,310,560);
   
   if(t>=30.0){float p=P(t,30.0,30.48);Round(g,730,549,303,44,10,Color.FromArgb(226,249,229));Tick(g,752,571,11,Color.FromArgb(28,113,68),p);Text(g,"Simulated send allowed",SM,Color.FromArgb(30,100,65),773,559);}
 }
 static void Review(Graphics g,float cx,float cy,float scale,double t,bool chat=false){
   var st=g.Save();g.TranslateTransform(cx,cy);g.ScaleTransform(scale,scale);g.TranslateTransform(-230,-183);
   float ht=chat?275:366;Shadow(g,0,0,460,ht,18);Round(g,0,0,460,ht,18,Modal,Color.FromArgb(82,97,120));
   Text(g,"Review before sending",L,White,24,19);Text(g,chat?"1 item to review.":"2 items to review.",SM,Color.FromArgb(188,201,219),25,67);
   int count=chat?1:2;for(int i=0;i<count;i++){
     int y=109+i*87;float reveal=chat?1:P(t,12.0+i*.40,12.52+i*.40);if(reveal==0)continue;
     int dy=(int)((1-reveal)*16);
     Round(g,24,y+dy,412,78,9,A(Modal,reveal),A(Color.FromArgb(82,97,120),reveal));
     Text(g,"Message",XS,A(Color.FromArgb(188,201,219),reveal),35,y+7+dy);
     Text(g,chat?"[LINK]":i==0?"[NAME]":"[LINK]",Mono,A(Color.FromArgb(255,189,137),reveal),35,y+23+dy);
     Text(g,"Replace this template field.",XS,A(Color.FromArgb(188,201,219),reveal),36,y+53+dy);
     Round(g,366,y+18+dy,57,40,8,A(Modal,reveal),A(Color.FromArgb(82,97,120),reveal));Center(g,"Find",SB,A(White,reveal),394,y+27+dy);
   }
   float btnY=chat?214:301;
   Round(g,154,btnY,125,44,8,Modal,Color.FromArgb(82,97,120));Center(g,"Send anyway",SB,White,216,btnY+12);
   Round(g,289,btnY,147,44,8,Color.FromArgb(185,213,255));Center(g,"Review message",SB,Ink,362,btnY+12);g.Restore(st);
 }
 static void StageLabel(Graphics g,string s,float opacity=1){Center(g,s,SM,A(Color.FromArgb(173,186,207),opacity),640,674);}
 static void DrawMail(Graphics g,double t){
   g.Clear(Stage);float z=1.10f,fx=640,fy=360;
   // Camera begins in the email itself and smoothly pulls back to the exact same composer.
   if(t<4.286){z=2.7f;fx=430;fy=350;}else if(t<7){float q=P(t,4.286,7);z=Mix(2.7f,1.10f,q);fx=Mix(430,640,q);fy=Mix(350,360,q);}
   else if(t<10.714){float q=P(t,8.57,10.5);z=Mix(1.10f,1.20f,q);fx=Mix(640,530,q);fy=Mix(360,397,q);}
   else if(t<12.857){float q=P(t,10.85,12.857);z=Mix(1.20f,1.10f,q);fx=Mix(530,640,q);fy=Mix(397,360,q);}
   else if(t<17.45){float q=P(t,13.2,15.6);z=Mix(1.10f,1.22f,q);fx=640;fy=360;}
   else if(t<21.4){float q=P(t,17.45,18.1);z=Mix(1.22f,2.55f,q);fx=Mix(640,473,q);fy=Mix(360,395,q);}
   else if(t<27.5){float q=P(t,21.4,22.3);z=Mix(2.55f,2.48f,q);fx=Mix(473,540,q);fy=Mix(395,398,q);}
   else {float q=P(t,27.5,29.0);z=Mix(2.48f,1.10f,q);fx=Mix(540,640,q);fy=Mix(398,360,q);}
   var cam=g.Save();g.TranslateTransform(640,360);g.ScaleTransform(z,z);g.TranslateTransform(-fx,-fy);Composer(g,t);
   float show=P(t,10.73,11.16)*(1-P(t,17.45,17.85));
   if(show>0){Rect(g,0,0,1280,720,A(Color.FromArgb(17,33,55),.58*show));float s=Mix(.87f,1,show);Review(g,640,360+22*(1-show),s,t);}
   // Cursor is in the product-space, so camera moves do not detach it.
   if(t>7.2&&t<11){float q=P(t,7.6,10.35);float x=Mix(900,311,q),y=Mix(476,571,q);Cursor(g,x,y,P(t,7.2,7.7),C((t-10.714)/.35));}
   if(t>14.7&&t<17.56){float q=P(t,14.7,17.37);Cursor(g,Mix(780,805,q),Mix(535,321,q),1,C((t-17.45)/.35));}
   if(t>20.45&&t<23){float q=P(t,20.45,22.4);Cursor(g,Mix(415,535,q),Mix(335,387,q),1,C((t-22.4)/.35));}
   if(t>27.2&&t<30.25){float q=P(t,27.2,29.95);Cursor(g,Mix(650,311,q),Mix(420,571,q),1,C((t-30)/.33));}
   g.Restore(cam);
   if(t>=6.2&&t<17.45){float op=P(t,6.2,7.0);IconAt(g,30,24,28);Text(g,"Placeholder Guard",SB,A(White,op),67,29);StageLabel(g,"Illustrated demo � no messages sent",op);}else if(t>=28.8){StageLabel(g,"Simulated send � no message transmitted",P(t,28.8,29.3));}
 }
 static void DrawChat(Graphics g,double t){
   g.Clear(Stage);float p=P(t,32.143,33.3);float y=Mix(172,108,p);
   var chatCamera=g.Save();g.TranslateTransform(640,360);g.ScaleTransform(1.09f,1.09f);g.TranslateTransform(-640,-360);Shadow(g,310,y,660,505,21);Round(g,310,y,660,505,21,White,Soft);
   Round(g,310,y,660,62,20,Color.FromArgb(238,243,240));Rect(g,310,y+40,660,22,Color.FromArgb(238,243,240));
   Ellipse(g,335,y+13,36,36,Color.FromArgb(198,222,199));Text(g,"Project chat",SB,Ink,384,y+20);Text(g,"Illustration",SM,Sub,837,y+23);
   Round(g,346,y+110,278,53,17,Color.FromArgb(236,241,244));Text(g,"Can you share the deck?",SM,Ink,364,y+125);
   Round(g,510,y+190,430,62,17,Color.FromArgb(225,243,228));Text(g,"Of course, here it is!",SM,Ink,531,y+210);
   Round(g,336,y+411,608,65,20,White,Soft);string msg=Typed("Deck: [LINK]",t,34.1,36.15);
   if(t>36.15)Round(g,351+Width(g,"Deck: ",M),y+426,Width(g,"[LINK]",M)+5,33,4,Color.FromArgb(255,236,210));
   Text(g,msg,M,Ink,351,y+427);Ellipse(g,887,y+423,43,43,DeepBlue);Line(g,900,y+443,918,y+443,White,2);Line(g,913,y+437,919,y+443,White,2);Line(g,913,y+449,919,y+443,White,2);
   float cursor=P(t,36.4,38.45);if(t>36.2&&t<39.0)Cursor(g,Mix(700,907,cursor),Mix(y+340,y+444,cursor),1,C((t-38.57)/.33));
   g.Restore(chatCamera);float review=P(t,38.57,39.1);if(review>0){Rect(g,0,0,1280,720,A(Color.FromArgb(17,33,55),review*.66));Review(g,640,364+15*(1-review),Mix(.92f,1,review),t,true);}
   Center(g,"WhatsApp Web",L,White,640,38);StageLabel(g,"Experimental opt-in text checks � illustrated example");
 }
 static void DrawEnd(Graphics g,double t){
   g.Clear(Stage);float q=P(t,42.857,44.3);float w=Mix(660,104,q),h=Mix(505,104,q),x=640-w/2,y=360-h/2;
   if(q<1)Round(g,x,y,w,h,Mix(18,52,q),A(White,1-q));
   float mark=P(t,43.6,44.3);if(mark>0)IconAt(g,588,304,104*mark);
   if(t>=44.3&&t<49.286){
     float up=P(t,44.3,45.2);g.Clear(Stage);IconAt(g,588,Mix(304,109,up),104);
     float in1=P(t,45.0,45.65);Center(g,"Gmail + WhatsApp Web",XL,A(White,in1),640,254+20*(1-in1));
     float in2=P(t,46.0,46.65);Center(g,"No draft uploads.",L,A(Blue,in2),640,338+14*(1-in2));
     StageLabel(g,"Opt-in, experimental checks",P(t,46.7,47.3));
   }
   if(t>=49.286){
     float r=P(t,49.286,50.15);g.Clear(Stage);IconAt(g,599,105,82);
     Center(g,"Placeholder Guard",Hero,A(White,r),640,234+16*(1-r));
     float b=P(t,50.1,50.85);Center(g,"Catch it before you hit send.",L,A(Blue,b),640,342+10*(1-b));
     float c=P(t,51.2,52);Center(g,"rahulcv1003.github.io/placeholder-guard",M,A(Color.FromArgb(190,204,224),c),640,528);
   }
 }
 static void Draw(Graphics g,double t){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.ScaleTransform(W/1280f,H/720f);
   if(t<32.143){DrawMail(g,t);}else if(t<42.857){DrawChat(g,t);}else{DrawEnd(g,t);}
   // Single beat-matched wipe across the stage on the chat cut, not a fade-to-slide.
   if(t>=31.95&&t<32.35){float d=C((t-31.95)/.4);float m=(float)Math.Sin(Math.PI*d);Rect(g,0,0,1280,720,A(Stage,m));}
 }
 // Original electro-funk score: syncopated octave bass, tight dry kick/clap, swing hats, clipped electric-key stabs.
 static double Osc(double f,double t){return Math.Sin(2*Math.PI*f*t);}
 static double Hz(int n){return 440*Math.Pow(2,(n-69)/12.0);}
 static double Noise(long n){unchecked{uint v=(uint)n;v^=v<<13;v^=v>>17;v^=v<<5;return (v&65535)/32767.5-1;}}
 static double Env(double t,double decay,double attack=.003){return t<0?0:Math.Min(1,t/attack)*Math.Exp(-t/decay);}
 static readonly int[] Bass={33,-1,45,33,36,-1,40,-1,33,-1,43,45,40,-1,36,-1};
 static readonly int[] Roots={0,0,5,3};
 static readonly int[] Chord={57,60,64,67};
 static double Hit(double t,double when,double duration=0.11){double q=t-when;if(q<0||q>duration)return 0;return Env(q,.028,.001)*(.72*Osc(960,q)+.25*Osc(1920,q))*.13;}
 static void LoadNarration(string path){
   byte[] data=File.ReadAllBytes(path); int offset=12;
   while(offset+8<=data.Length){int len=BitConverter.ToInt32(data,offset+4);if(System.Text.Encoding.ASCII.GetString(data,offset,4)=="data"){Narration=new short[len/2];Buffer.BlockCopy(data,offset+8,Narration,0,len);return;}offset+=8+len+(len&1);}
   throw new InvalidDataException("No narration PCM chunk");
 }
 static void Audio(int frame){
   for(int i=0;i<S;i++){
     long sample=(long)frame*S+i;double t=sample/48000.0,phase=t/Beat;int b=(int)phase,bar=b/4,step=(int)(phase*4),sub=step%16;double beatLocal=t-b*Beat,stepLocal=t-step*Beat/4;
     int root=Roots[bar%4];double breakGain=1;
     if(t>=10.50&&t<11.05)breakGain=.09;else if(t>=11.05&&t<11.6)breakGain=.7;
     double endGain=C((Frames/(double)Fps-t)/1.2);
     double kick=0,clap=0,hat=0,bass=0,keys=0,click=0,hook=0;
     bool full=bar>=2&&bar<24;
     if(full&&(b%4==0||b%4==2))kick=Env(beatLocal,.098,.001)*Math.Sin(2*Math.PI*(49*beatLocal+5.1*(1-Math.Exp(-beatLocal/.028))))*.47;
     if(full&&(sub==7||sub==15))kick+=Env(stepLocal,.052,.001)*Math.Sin(2*Math.PI*(51*stepLocal+2.4*(1-Math.Exp(-stepLocal/.02))))*.18;
     if(full&&(b%4==1||b%4==3)){double e=Env(beatLocal,.044,.001);clap=(Noise(sample)*.67+Osc(185,beatLocal)*.33)*e*.21;if(beatLocal>.011)clap+=Noise(sample-705)*Env(beatLocal-.011,.029,.001)*.09;}
     if(sub%2==0){double h=Noise(sample)-Noise(sample-1);hat=h*Env(stepLocal,sub%4==2?.039:.018,.001)*(sub%4==2?.096:.044);}
     if(Bass[sub]>=0){double v=Hz(Bass[sub]+root);double a=Env(stepLocal,.093,.006);bass=(Osc(v,stepLocal)+.38*Osc(v*2,stepLocal)+.21*Osc(v*3,stepLocal)+.11*Osc(v*4,stepLocal))*a*.24;}
     if(full&&(sub==3||sub==6||sub==11||sub==14)){double k=0;foreach(int n in Chord){double f=Hz(n+root);k+=Osc(f,stepLocal)+.24*Osc(2*f,stepLocal)+.07*Osc(f*3,stepLocal);}keys=k*Env(stepLocal-.009,.078,.006)*.042;}
     if(full && (bar%4==1||bar%4==3) && (sub==2||sub==5||sub==9||sub==12)){int note=(sub==2?76:sub==5?79:sub==9?74:72)+root;double f=Hz(note);hook=(Osc(f,stepLocal)+.32*Osc(f*2,stepLocal)+.14*Osc(f*4,stepLocal))*Env(stepLocal,.074,.005)*.075;}
     // Rhythmic UI ticks, warning and clean-send accent, all generated in-house.
     click=Hit(t,2.30)+Hit(t,4.22)+Hit(t,10.714)+Hit(t,17.45)+Hit(t,20.08)+Hit(t,22.40)+Hit(t,26.4)+Hit(t,30.0)+Hit(t,38.57);
     double resolve=t-30;if(resolve>=0&&resolve<.65){click+=.11*(Osc(660,resolve)+.5*Osc(990,resolve))*Env(resolve,.16);}
     double narration=0;
     if(Narration!=null){int ni=(int)(sample/2);if(ni<Narration.Length){narration=Narration[ni]/32768.0; if(sample%2!=0&&ni+1<Narration.Length)narration=(narration+Narration[ni+1]/32768.0)*.5;}}
     // The existing score stays intact. Smooth side-chain ducking preserves the groove under speech.
     double target=Math.Abs(narration)>.015?.26:1.0; Duck+=(target-Duck)*(target<Duck?.003:.00012);
     double music=(bar<2?.72:1)*breakGain*endGain*Duck;
     if(bar>=24){kick=0;clap=0;hat*=.5;keys*=.35;}
     for(int channel=0;channel<2;channel++){double v=music*(kick+clap*(channel==0?.90:1.08)+bass+hat*(channel==0?.78:1.20)+keys*(channel==0?1.12:.82)+hook*(channel==0?.8:1.18))+click*(.5+.5*Duck)+narration*1.5;v=.88*Math.Tanh(v*1.12);short val=(short)(v*32767);int k=i*4+channel*2;AudioBytes[k]=(byte)val;AudioBytes[k+1]=(byte)(val>>8);}
   }
 }
 static unsafe byte Y(byte* c){return (byte)(((47*c[2]+157*c[1]+16*c[0]+128)>>8)+16);}
 static unsafe void Pixels(Bitmap bitmap){var d=bitmap.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);try{byte* start=(byte*)d.Scan0;fixed(byte* output=Video)for(int y=0;y<H;y+=2){byte* a=start+y*d.Stride;byte* b=a+d.Stride;byte* l=output+y*W;byte* c=output+W*H+y/2*W;for(int x=0;x<W;x+=2){int k=x*4;l[x]=Y(a+k);l[x+1]=Y(a+k+4);l[x+W]=Y(b+k);l[x+W+1]=Y(b+k+4);int r=(a[k+2]+a[k+6]+b[k+2]+b[k+6])/4,g=(a[k+1]+a[k+5]+b[k+1]+b[k+5])/4,bl=(a[k]+a[k+4]+b[k]+b[k+4])/4;c[x]=(byte)(((-26*r-87*g+112*bl+128)>>8)+128);c[x+1]=(byte)(((112*r-102*g-10*bl+128)>>8)+128);}}}finally{bitmap.UnlockBits(d);}}
 static int Main(string[] a){string dir=a[0];Icon=new Bitmap(a[1]);using(var bm=new Bitmap(W,H,PixelFormat.Format32bppRgb)){
   double[] shots={1.8,3.5,6.8,10.3,12.5,15.4,18.2,20.1,24.6,27.7,30.8,35.5,40,46.8,53.8};foreach(double t in shots){using(var g=Graphics.FromImage(bm))Draw(g,t);bm.Save(Path.Combine(dir,"launch-shot-"+t.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+".png"));}
   using(var g=Graphics.FromImage(bm))Draw(g,53.8);bm.Save(Path.Combine(dir,"cover-v3.png"));if(a.Length>2 && a[2]=="preview")return 0; if(a.Length>2)LoadNarration(a[2]);
   using(var enc=new Encoder(Path.Combine(dir,Narration==null?"Placeholder_Guard_Launch_V3.mp4":"Placeholder_Guard_Launch_V4.mp4"),W,H,Fps)){for(int f=0;f<Frames;f++){using(var g=Graphics.FromImage(bm))Draw(g,f/(double)Fps);Pixels(bm);Audio(f);long start=f*10000000L/Fps,duration=(f+1)*10000000L/Fps-start;enc.Write(true,Video,start,duration);enc.Write(false,AudioBytes,start,duration);if(f%180==0)Console.WriteLine("Encoded "+f/(double)Fps+" s / "+Frames/(double)Fps+" s");}}
 }Icon.Dispose();Console.WriteLine("Rendered "+Frames+" frames; "+Frames/(double)Fps+" seconds.");return 0;}
}

