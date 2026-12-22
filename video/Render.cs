using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Linq;

internal static class Render {
 const int W=1280,H=720,Fps=30,S=1600;
 static readonly Color Navy=Color.FromArgb(16,28,47), Deep=Color.FromArgb(10,18,31), Ink=Color.FromArgb(24,42,64), Slate=Color.FromArgb(31,49,73), Light=Color.FromArgb(244,247,251), Muted=Color.FromArgb(176,198,220), Blue=Color.FromArgb(155,201,255), Orange=Color.FromArgb(255,190,143), Green=Color.FromArgb(154,224,194), Border=Color.FromArgb(63,83,111);
 static readonly Font Huge=new Font("Segoe UI",70,FontStyle.Bold,GraphicsUnit.Pixel), Big=new Font("Segoe UI",53,FontStyle.Bold,GraphicsUnit.Pixel), Mid=new Font("Segoe UI",33,FontStyle.Bold,GraphicsUnit.Pixel), Body=new Font("Segoe UI",25,FontStyle.Regular,GraphicsUnit.Pixel), Small=new Font("Segoe UI",19,FontStyle.Regular,GraphicsUnit.Pixel), Tiny=new Font("Segoe UI",16,FontStyle.Regular,GraphicsUnit.Pixel), Bold=new Font("Segoe UI",22,FontStyle.Bold,GraphicsUnit.Pixel);
 static readonly int[] Dur={153,246,261,180,276,204}; static int Total=Dur.Sum();
 static readonly string[] Lines={
  "Ever sent an email, then noticed you'd left the name blank?",
  "That's why I built Placeholder Guard. Watch what happens when I try to send this application.",
  "It catches the missing name and link, and stops the send. Right there, before anything leaves the browser.",
  "I'll fix those two things and hit send again. Done.",
  "It also works with supported text messages in WhatsApp Web. No account, no draft uploads.",
  "A tiny safeguard for the messages you send every day."
 };
 static Image Icon, Draft, FullDraft, Warning, Clean; static readonly byte[] Video=new byte[W*H*3/2], AudioBytes=new byte[S*4]; static short[] Voice=null; static int Rate=48000, Channels=1;
 static float Clamp(double t){return (float)Math.Max(0,Math.Min(1,t));}
 static float E(double t){float x=Clamp(t);return 1-(1-x)*(1-x)*(1-x);}
 static float In(int f,int d=0,int n=24){return E((f-d)/(double)n);}
 static Color A(Color c,double a){return Color.FromArgb((int)(255*Clamp(a)),c);}
 static void Fill(Graphics g,Color c,float x,float y,float w,float h){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
 static GraphicsPath PathRound(float x,float y,float w,float h,float r){var p=new GraphicsPath();float d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;}
 static void Card(Graphics g,float x,float y,float w,float h,float r,Color c,Color line=default(Color)){using(var p=PathRound(x,y,w,h,r))using(var b=new SolidBrush(c)){g.FillPath(b,p);if(!line.IsEmpty)using(var pen=new Pen(line,1.5f))g.DrawPath(pen,p);}}
 static void T(Graphics g,string text,Font font,Color c,float x,float y){using(var b=new SolidBrush(c))g.DrawString(text,font,b,x,y,StringFormat.GenericTypographic);}
 static void Center(Graphics g,string text,Font font,Color c,float x,float y,float w,float h){using(var fmt=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})using(var b=new SolidBrush(c))g.DrawString(text,font,b,new RectangleF(x,y,w,h),fmt);}
 static void Line(Graphics g,float x,float y,float xx,float yy,Color c,float w=1.5f){using(var p=new Pen(c,w))g.DrawLine(p,x,y,xx,yy);}
 static void Shadow(Graphics g,float x,float y,float w,float h){for(int i=16;i>=2;i-=2)Card(g,x-i,y-i+10,w+i*2,h+i*2,20+i,Color.FromArgb(12,0,0,0));}
 static void Cursor(Graphics g,float x,float y,bool click){using(var p=new GraphicsPath()){p.AddPolygon(new[]{new PointF(x,y),new PointF(x+6,y+27),new PointF(x+13,y+19),new PointF(x+22,y+24),new PointF(x+26,y+18)});using(var b=new SolidBrush(Light))g.FillPath(b,p);using(var pen=new Pen(Ink,2))g.DrawPath(pen,p);}if(click)using(var pen=new Pen(Blue,3))g.DrawEllipse(pen,x-14,y-14,28,28);}
 static readonly Color Paper=Color.FromArgb(241,240,234), Dark=Color.FromArgb(22,30,37), Gray=Color.FromArgb(87,96,102), Accent=Color.FromArgb(27,83,123);
 static readonly Font Med44=new Font("Segoe UI",44,FontStyle.Bold,GraphicsUnit.Pixel), Lg67=new Font("Segoe UI",67,FontStyle.Bold,GraphicsUnit.Pixel), Reg40=new Font("Segoe UI",40,FontStyle.Regular,GraphicsUnit.Pixel), Editorial=new Font("Segoe UI",56,FontStyle.Bold,GraphicsUnit.Pixel), SubTitle=new Font("Segoe UI",26,FontStyle.Regular,GraphicsUnit.Pixel);
 static void Photo(Graphics g,Image shot,RectangleF crop,RectangleF dest,float zoom){
   float w=crop.Width/zoom,h=crop.Height/zoom;
   var src=new RectangleF(crop.X+(crop.Width-w)/2,crop.Y+(crop.Height-h)/2,w,h);
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.DrawImage(shot,dest,src,GraphicsUnit.Pixel);
 }
 static void Footer(Graphics g,string a,string b){Line(g,52,649,1228,649,Color.FromArgb(190,195,193));T(g,a,Bold,Dark,52,669);T(g,b,Small,Gray,892,671);}
 static void Draw(Graphics g,int scene,int f){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
   g.Clear(Paper);float t=f/(float)Dur[scene];float ease=E(t);
   if(scene==0){
     T(g,"A message can look finished",Editorial,Dark,52,44);T(g,"until you notice this.",Editorial,Dark,52,111);
     var rect=new RectangleF(52,215,1176,342);Photo(g,Draft,new RectangleF(151,507,608,177),rect,1+.015f*ease);
     // Real draft crop, an editorial underline marking the overlooked tokens.
     if(f>55){using(var pen=new Pen(Color.FromArgb(192,80,35),4))g.DrawLine(pen,121,285,227,285);}
     Footer(g,"The problem: unfinished template fields","Fictional example");
   }else if(scene==1){
     T(g,"Placeholder Guard",Editorial,Dark,52,42);g.DrawImage(Icon,1164,44,60,60);
     T(g,"A quick check at the moment you send.",SubTitle,Gray,55,118);
     Photo(g,FullDraft,new RectangleF(128,109,1114,466),new RectangleF(102,156,1076,450),1);float move=E((f-Dur[scene]*.55)/(Dur[scene]*.28));Cursor(g,880+(644-880)*move,380+(550-380)*move,f>Dur[scene]*.9);
     Footer(g,"The actual browser demo","No real message sent");
   }else if(scene==2){
     g.Clear(Dark);
     T(g,"Two details caught.",Editorial,Light,52,43);
     T(g,"Before the draft leaves your browser.",SubTitle,Muted,54,114);
     float zoom=E(f/42.0);RectangleF src=new RectangleF(128+(445-128)*zoom,55+(170-55)*zoom,1114+(478-1114)*zoom,485+(365-485)*zoom);float dw=1076+(630-1076)*zoom,dh=468+(481-468)*zoom;Photo(g,Warning,src,new RectangleF((1280-dw)/2,161,dw,dh),1+.01f*ease);
     T(g,"Actual review dialog",Small,Muted,52,665);
     T(g,"Not an automatic rewrite",Small,Muted,982,665);
   }else if(scene==3){
     T(g,"Fix it. Then send.",Editorial,Dark,52,44);
     T(g,"You're in control.",SubTitle,Gray,55,117);
     Photo(g,Clean,new RectangleF(132,9,1106,405),new RectangleF(52,175,1176,431),1+.02f*ease);
     Footer(g,"Corrected draft; send permitted","Simulated send");
   }else if(scene==4){
     T(g,"For the messages you send every day.",Med44,Dark,52,57);
     T(g,"Opt in to supported text-compose checks.",SubTitle,Gray,54,120);
     Fill(g,Dark,52,199,565,260);Fill(g,Accent,646,199,582,260);
     T(g,"Gmail",Editorial,Light,82,248);T(g,"Subject and message",Body,Muted,85,330);
     T(g,"WhatsApp Web",Med44,Light,676,252);T(g,"Text composer",Body,Light,679,330);
     T(g,"No account. No draft uploads.",Mid,Dark,53,505);
     Footer(g,"Local browser checks","Experimental, opt-in");
   }else{
     g.Clear(Dark);
     g.DrawImage(Icon,75,80,104,104);
     T(g,"Placeholder Guard",Lg67,Light,75,218);
     T(g,"Catch it before you hit send.",Reg40,Blue,80,322);
     Line(g,80,455,1198,455,Border);
     T(g,"Try the working demo",Mid,Light,80,500);
     T(g,"rahulcv1003.github.io/placeholder-guard",Body,Muted,80,557);
   }
   // Hard editorial cuts, with only a restrained continuous camera move.
 }
 static unsafe void Pixels(Bitmap bitmap){var d=bitmap.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);try{byte* start=(byte*)d.Scan0;fixed(byte* output=Video)for(int y=0;y<H;y+=2){byte* a=start+y*d.Stride;byte* b=a+d.Stride;byte* l=output+y*W;byte* c=output+W*H+y/2*W;for(int x=0;x<W;x+=2){int k=x*4;l[x]=Y(a+k);l[x+1]=Y(a+k+4);l[x+W]=Y(b+k);l[x+W+1]=Y(b+k+4);int r=(a[k+2]+a[k+6]+b[k+2]+b[k+6])/4,g=(a[k+1]+a[k+5]+b[k+1]+b[k+5])/4,bl=(a[k]+a[k+4]+b[k]+b[k+4])/4;c[x]=(byte)(((-26*r-87*g+112*bl+128)>>8)+128);c[x+1]=(byte)(((112*r-102*g-10*bl+128)>>8)+128);}}}finally{bitmap.UnlockBits(d);}}
 static unsafe byte Y(byte* c){return (byte)(((47*c[2]+157*c[1]+16*c[0]+128)>>8)+16);}
 static void LoadVoice(string path){if(!File.Exists(path))return;byte[] b=File.ReadAllBytes(path);int p=12,fmt=0,data=0,len=0;while(p+8<=b.Length){int n=BitConverter.ToInt32(b,p+4);string id=Encoding.ASCII.GetString(b,p,4);if(n<0||p+n+8>b.Length)break;if(id=="fmt ")fmt=p+8;if(id=="data"){data=p+8;len=n;break;}p+=8+((n+1)&~1);}if(fmt==0||data==0||BitConverter.ToInt16(b,fmt)!=1||BitConverter.ToInt16(b,fmt+14)!=16)throw new Exception("Narration must be PCM16 WAV");Channels=BitConverter.ToInt16(b,fmt+2);Rate=BitConverter.ToInt32(b,fmt+4);if(Channels!=1&&Channels!=2)throw new Exception("Voice must be mono or stereo");Voice=new short[len/2];Buffer.BlockCopy(b,data,Voice,0,len);if(Voice.Length/(double)(Channels*Rate)>Total/(double)Fps+.05)throw new Exception("Voice longer than film");}
 static double Osc(double n,double t){return Math.Sin(6.28318530718*n*t);}static double Hz(int n){return 440*Math.Pow(2,(n-69)/12.0);}
 static int[,] Chords={{45,57,60,64,71},{48,55,60,64,67},{43,55,59,62,69},{41,53,57,60,67}};static double duck=0;
 static void Audio(int frame){for(int i=0;i<S;i++){double t=(frame*S+i)/48000.0,beat=.66,phase=t/beat;int step=(int)(phase*2),chord=((int)phase/4)%4;double local=t-step*beat/2,bar=t-((int)phase/4)*4*beat,fade=Math.Min(1,Math.Min(t/.7,(Total/(double)Fps-t)/1.4));double env=Math.Min(1,bar/.3)*Math.Min(1,(4*beat-bar)/.3);double pad=0;for(int j=1;j<5;j++)pad+=Osc(Hz(Chords[chord,j]),t)*.012*env;double freq=Hz(Chords[chord,1+step%4]+12),pluck=(Osc(freq,local)+.14*Osc(freq*2,local))*Math.Min(1,local/.008)*Math.Exp(-local/.13)*.035;double bass=Osc(Hz(Chords[chord,0]),t)*.034*env;double voice=0;if(Voice!=null){double pos=t*Rate;int k=(int)pos;if((k+1)*Channels<Voice.Length)voice=(Voice[k*Channels]+(Voice[(k+1)*Channels]-Voice[k*Channels])*(pos-k))/32768.0;}duck+=(Math.Min(1,Math.Abs(voice)*8)-duck)*.001;double gain=Voice==null?.25:.14-.065*duck;for(int channel=0;channel<2;channel++){double v=(pad+bass+pluck*(channel==0?.86:1.1))*fade*gain+voice*.94;short sample=(short)(Math.Max(-.93,Math.Min(.93,v))*32767);int p=i*4+channel*2;AudioBytes[p]=(byte)sample;AudioBytes[p+1]=(byte)(sample>>8);}}}
 static int Main(string[] a){string dir=a[0];Icon=Image.FromFile(a[1]);Draft=Image.FromFile(System.IO.Path.Combine(dir,"demo-draft.png"));FullDraft=Image.FromFile(System.IO.Path.Combine(dir,"demo-full-draft.png"));Warning=Image.FromFile(System.IO.Path.Combine(dir,"demo-review.png"));Clean=Image.FromFile(System.IO.Path.Combine(dir,"demo-clean.png"));LoadVoice(System.IO.Path.Combine(dir,"narration-v2.wav"));using(var bm=new Bitmap(W,H,PixelFormat.Format32bppRgb)){for(int s=0;s<Dur.Length;s++){using(var g=Graphics.FromImage(bm))Draw(g,s,Dur[s]*2/3);bm.Save(System.IO.Path.Combine(dir,"scene-"+(s+1)+".png"));}using(var g=Graphics.FromImage(bm))Draw(g,2,120);bm.Save(System.IO.Path.Combine(dir,"cover-v2.png"));if(a.Length>2)return 0;int n=0;using(var enc=new Encoder(System.IO.Path.Combine(dir,"Placeholder_Guard_Product_Demo_V2.mp4"),W,H,Fps)){for(int s=0;s<Dur.Length;s++){for(int f=0;f<Dur[s];f++,n++){using(var g=Graphics.FromImage(bm))Draw(g,s,f);Pixels(bm);Audio(n);long start=n*10000000L/Fps,duration=(n+1)*10000000L/Fps-start;enc.Write(true,Video,start,duration);enc.Write(false,AudioBytes,start,duration);}Console.WriteLine("Scene "+(s+1)+" at "+(n/(float)Fps)+" seconds");}}}Icon.Dispose();Console.WriteLine("Rendered "+Total/(float)Fps+" seconds. Narration "+(Voice==null?"not supplied":"included"));return 0;}
}

