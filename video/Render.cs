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
 static readonly int[] Dur={225,210,270,225,210,180}; static int Total=Dur.Sum();
 static readonly string[] Lines={
  "You've written the perfect email. All it takes is one forgotten name to turn it into an awkward moment.",
  "Meet Placeholder Guard. A small Chrome extension that checks your draft before you send.",
  "It spots unfinished names, links and drafting instructions, then pauses the send and tells you what needs attention.",
  "Go back, fix the detail, and send as usual. Or explicitly review and retry an intentional placeholder.",
  "Use it on Gmail and WhatsApp Web. Choose Balanced or Strict. Your drafts stay in your browser.",
  "One small check. One less awkward message. Try Placeholder Guard."
 };
 static Image Icon; static readonly byte[] Video=new byte[W*H*3/2], AudioBytes=new byte[S*4]; static short[] Voice=null; static int Rate=48000, Channels=1;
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
 static void Background(Graphics g){using(var b=new LinearGradientBrush(new Rectangle(0,0,W,H),Deep,Navy,30))g.FillRectangle(b,0,0,W,H);using(var p=new GraphicsPath()){p.AddEllipse(600,-140,930,860);using(var b=new PathGradientBrush(p)){b.CenterColor=Color.FromArgb(62,48,100,159);b.SurroundColors=new[]{Color.FromArgb(0,48,100,159)};g.FillPath(b,p);}}}
 static void Brand(Graphics g,float x,float y,float size){g.DrawImage(Icon,x,y,size,size);}
 static void Heading(Graphics g,int f,string top,string a,string b,string sub){float v=In(f),dy=20*(1-v);T(g,top,Small,A(Blue,v),64,89+dy);T(g,a,Big,A(Light,v),60,147+dy);T(g,b,Big,A(Light,v),60,210+dy);T(g,sub,Body,A(Muted,In(f,13)),64,303+dy);}
 static void Composer(Graphics g,float x,float y,float scale,bool fixedDraft,bool submitted,bool highlight){
 var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
 Shadow(g,0,0,560,365);Card(g,0,0,560,365,18,Light);Card(g,0,0,560,50,16,Color.FromArgb(223,232,243));Fill(g,Color.FromArgb(223,232,243),0,26,560,24);
 T(g,"New message",Bold,Ink,21,12);for(int i=0;i<3;i++)Card(g,485+i*20,21,8,8,4,Color.FromArgb(125,148,176));
 T(g,"To",Small,Color.FromArgb(87,104,125),23,69);T(g,"Alex Chen",Small,Ink,96,69);Line(g,22,99,537,99,Color.FromArgb(204,215,228));
 T(g,"Subject",Small,Color.FromArgb(87,104,125),23,112);T(g,"Portfolio introduction",Small,Ink,96,112);Line(g,22,142,537,142,Color.FromArgb(204,215,228));
 T(g,"Hi",Body,Ink,23,166);if(!fixedDraft && highlight)Card(g,54,163,105,37,6,Color.FromArgb(255,221,187));
 T(g,fixedDraft?"Alex,":"[NAME],",Body,fixedDraft?Ink:Color.FromArgb(151,61,25),55,166);
 T(g,"Here's my portfolio:",Body,Ink,23,213);if(!fixedDraft && highlight)Card(g,252,211,89,36,6,Color.FromArgb(255,221,187));
 T(g,fixedDraft?"example.com":"[LINK]",Body,fixedDraft?Color.FromArgb(38,92,150):Color.FromArgb(151,61,25),253,213);
 T(g,"Thanks, Sam",Body,Ink,23,263);Card(g,22,308,112,39,10,submitted?Color.FromArgb(39,118,94):Color.FromArgb(34,82,138));Center(g,submitted?"Sent":"Send",Bold,Light,22,308,112,39);
 g.Restore(state);
 }
 static void Review(Graphics g,float x,float y,float scale,int f){var st=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);Shadow(g,0,0,420,316);Card(g,0,0,420,316,18,Slate,Border);T(g,"Review before sending",Mid,Light,20,20);T(g,"2 items to review.",Small,Muted,22,64);
 for(int i=0;i<2;i++){int yy=100+i*72;Card(g,20,yy,380,62,8,Navy,Border);T(g,"Message",Tiny,Muted,31,yy+6);T(g,i==0?"[NAME]":"[LINK]",Bold,Orange,31,yy+27);Card(g,333,yy+13,54,36,7,Slate,Border);Center(g,"Find",Small,Light,333,yy+13,54,36);}
 Card(g,124,260,115,38,7,Navy,Border);Center(g,"Send anyway",Tiny,Light,124,260,115,38);Card(g,249,260,151,38,7,Blue);Center(g,"Review message",Tiny,Ink,249,260,151,38);g.Restore(st);}
 static void Cursor(Graphics g,float x,float y,bool click){using(var p=new GraphicsPath()){p.AddPolygon(new[]{new PointF(x,y),new PointF(x+6,y+27),new PointF(x+13,y+19),new PointF(x+22,y+24),new PointF(x+26,y+18)});using(var b=new SolidBrush(Light))g.FillPath(b,p);using(var pen=new Pen(Ink,2))g.DrawPath(pen,p);}if(click)using(var pen=new Pen(Blue,3))g.DrawEllipse(pen,x-14,y-14,28,28);}
 static void Caption(Graphics g,int scene,int f){float op=In(f,8,16);Card(g,120,610,1040,70,16,A(Deep,.74*op));using(var fmt=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})using(var b=new SolidBrush(A(Light,op)))g.DrawString(Lines[scene],Small,b,new RectangleF(150,615,980,60),fmt);}
 static void Draw(Graphics g,int scene,int f){g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;Background(g);
 if(scene==0){Heading(g,f,"THE PROBLEM","Great draft.","Wrong details.","A single leftover field changes everything.");float v=In(f,16,35);Composer(g,610+60*(1-v),103,1.04f,false,false,f>55);float move=In(f,75,45);Cursor(g,1020+(685-1020)*move,335+(441-335)*move,f>120&&f<136);if(f>137){float k=In(f,138);Card(g,670,515+12*(1-k),486,47,12,A(Color.FromArgb(91,46,37),k),A(Orange,.6*k));Center(g,"That wasn't meant to be sent.",Bold,A(Orange,k),670,515,486,47);}}
 else if(scene==1){Heading(g,f,"A BETTER LAST STEP","Catch it","before it leaves.","Local pre-send checks for Chrome.");float v=In(f,8,36);Brand(g,765,150+38*(1-v),174);Center(g,"Placeholder Guard",Mid,A(Light,v),619,339,480,60);Center(g,"Review    Correct    Send",Body,A(Muted,In(f,36)),619,406,480,50);Card(g,721,473,277,43,12,Slate,Border);Center(g,"Opt-in browser protection",Small,Blue,721,473,277,43);}
 else if(scene==2){Heading(g,f,"THE CHECK","Stop the","unfinished draft.","See what needs attention.");float v=In(f,7,27);Composer(g,616,107,1.04f,false,false,true);if(f>48){float r=In(f,48,30);Fill(g,A(Deep,.65*r),598,86,630,505);Review(g,678,135+35*(1-r),1.16f,f);}}
 else if(scene==3){Heading(g,f,"THE FIX","You're still","in control.","No automatic rewriting or sending.");bool fixedDraft=f>64,submitted=f>151;Composer(g,610,104,1.04f,fixedDraft,submitted,true);if(f<64){Card(g,644,506,475,46,9,Slate,Border);Center(g,"Find the unfinished field",Small,Blue,644,506,475,46);}else if(f<151){Card(g,644,506,475,46,9,Slate,Border);Center(g,"Replace the placeholders",Small,Green,644,506,475,46);}else{Card(g,644,506,475,46,9,Color.FromArgb(25,75,64));Center(g,"Corrected draft sent",Bold,Green,644,506,475,46);}}
 else if(scene==4){Heading(g,f,"MADE FOR EVERYDAY USE","Your message.","Your rules.","No draft uploads. No message history.");float m=In(f,10,30);Card(g,630,110+20*(1-m),565,118,14,Slate,Border);T(g,"Gmail",Mid,Light,650,128);T(g,"Subject and message checks",Small,Muted,650,178);Card(g,1082,140,90,40,10,Color.FromArgb(27,87,73));Center(g,"Opt-in",Small,Green,1082,140,90,40);
 Card(g,630,244,565,118,14,Slate,Border);T(g,"WhatsApp Web",Mid,Light,650,260);T(g,"Text composer checks",Small,Muted,650,310);Card(g,1082,274,90,40,10,Color.FromArgb(27,87,73));Center(g,"Opt-in",Small,Green,1082,274,90,40);
 Card(g,630,379,565,114,14,Slate,Border);T(g,"Balanced",Bold,Light,649,398);T(g,"Clear placeholders",Small,Muted,650,435);Line(g,903,400,903,473,Border);T(g,"Strict",Bold,Light,930,398);T(g,"Also drafting notes",Small,Muted,930,435);}
 else{float v=In(f,0,36);Brand(g,576,79+20*(1-v),128);Center(g,"One small check.",Huge,A(Light,v),65,236,1150,100);Center(g,"One less awkward message.",Big,A(Blue,In(f,14,32)),80,337,1120,76);Card(g,442,461,396,59,15,Blue);Center(g,"Try Placeholder Guard",Mid,Ink,442,461,396,59);Center(g,"rahulcv1003.github.io/placeholder-guard",Small,Muted,230,538,820,40);}
 Caption(g,scene,f);float fade=Math.Min(In(f,0,12),Clamp((Dur[scene]-f)/14.0));Fill(g,A(Deep,1-fade),0,0,W,H);
 }
 static unsafe void Pixels(Bitmap bitmap){var d=bitmap.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);try{byte* start=(byte*)d.Scan0;fixed(byte* output=Video)for(int y=0;y<H;y+=2){byte* a=start+y*d.Stride;byte* b=a+d.Stride;byte* l=output+y*W;byte* c=output+W*H+y/2*W;for(int x=0;x<W;x+=2){int k=x*4;l[x]=Y(a+k);l[x+1]=Y(a+k+4);l[x+W]=Y(b+k);l[x+W+1]=Y(b+k+4);int r=(a[k+2]+a[k+6]+b[k+2]+b[k+6])/4,g=(a[k+1]+a[k+5]+b[k+1]+b[k+5])/4,bl=(a[k]+a[k+4]+b[k]+b[k+4])/4;c[x]=(byte)(((-26*r-87*g+112*bl+128)>>8)+128);c[x+1]=(byte)(((112*r-102*g-10*bl+128)>>8)+128);}}}finally{bitmap.UnlockBits(d);}}
 static unsafe byte Y(byte* c){return (byte)(((47*c[2]+157*c[1]+16*c[0]+128)>>8)+16);}
 static void LoadVoice(string path){if(!File.Exists(path))return;byte[] b=File.ReadAllBytes(path);int p=12,fmt=0,data=0,len=0;while(p+8<=b.Length){int n=BitConverter.ToInt32(b,p+4);string id=Encoding.ASCII.GetString(b,p,4);if(n<0||p+n+8>b.Length)break;if(id=="fmt ")fmt=p+8;if(id=="data"){data=p+8;len=n;break;}p+=8+((n+1)&~1);}if(fmt==0||data==0||BitConverter.ToInt16(b,fmt)!=1||BitConverter.ToInt16(b,fmt+14)!=16)throw new Exception("Narration must be PCM16 WAV");Channels=BitConverter.ToInt16(b,fmt+2);Rate=BitConverter.ToInt32(b,fmt+4);if(Channels!=1&&Channels!=2)throw new Exception("Voice must be mono or stereo");Voice=new short[len/2];Buffer.BlockCopy(b,data,Voice,0,len);if(Voice.Length/(double)(Channels*Rate)>Total/(double)Fps+.05)throw new Exception("Voice longer than film");}
 static double Osc(double n,double t){return Math.Sin(6.28318530718*n*t);}static double Hz(int n){return 440*Math.Pow(2,(n-69)/12.0);}
 static int[,] Chords={{45,57,60,64,71},{48,55,60,64,67},{43,55,59,62,69},{41,53,57,60,67}};static double duck=0;
 static void Audio(int frame){for(int i=0;i<S;i++){double t=(frame*S+i)/48000.0,beat=.66,phase=t/beat;int step=(int)(phase*2),chord=((int)phase/4)%4;double local=t-step*beat/2,bar=t-((int)phase/4)*4*beat,fade=Math.Min(1,Math.Min(t/.7,(Total/(double)Fps-t)/1.4));double env=Math.Min(1,bar/.3)*Math.Min(1,(4*beat-bar)/.3);double pad=0;for(int j=1;j<5;j++)pad+=Osc(Hz(Chords[chord,j]),t)*.012*env;double freq=Hz(Chords[chord,1+step%4]+12),pluck=(Osc(freq,local)+.14*Osc(freq*2,local))*Math.Min(1,local/.008)*Math.Exp(-local/.13)*.035;double bass=Osc(Hz(Chords[chord,0]),t)*.034*env;double voice=0;if(Voice!=null){double pos=t*Rate;int k=(int)pos;if((k+1)*Channels<Voice.Length)voice=(Voice[k*Channels]+(Voice[(k+1)*Channels]-Voice[k*Channels])*(pos-k))/32768.0;}duck+=(Math.Min(1,Math.Abs(voice)*8)-duck)*.001;double gain=Voice==null?1:.57-.28*duck;for(int channel=0;channel<2;channel++){double v=(pad+bass+pluck*(channel==0?.86:1.1))*fade*gain+voice*.89;short sample=(short)(Math.Max(-.93,Math.Min(.93,v))*32767);int p=i*4+channel*2;AudioBytes[p]=(byte)sample;AudioBytes[p+1]=(byte)(sample>>8);}}}
 static int Main(string[] a){string dir=a[0];Icon=Image.FromFile(a[1]);LoadVoice(System.IO.Path.Combine(dir,"narration.wav"));using(var bm=new Bitmap(W,H,PixelFormat.Format32bppRgb)){for(int s=0;s<Dur.Length;s++){using(var g=Graphics.FromImage(bm))Draw(g,s,Dur[s]*2/3);bm.Save(System.IO.Path.Combine(dir,"scene-"+(s+1)+".png"));}using(var g=Graphics.FromImage(bm))Draw(g,5,85);bm.Save(System.IO.Path.Combine(dir,"cover.png"));if(a.Length>2)return 0;int n=0;using(var enc=new Encoder(System.IO.Path.Combine(dir,"Placeholder_Guard_Product_Demo.mp4"),W,H,Fps)){for(int s=0;s<Dur.Length;s++){for(int f=0;f<Dur[s];f++,n++){using(var g=Graphics.FromImage(bm))Draw(g,s,f);Pixels(bm);Audio(n);long start=n*10000000L/Fps,duration=(n+1)*10000000L/Fps-start;enc.Write(true,Video,start,duration);enc.Write(false,AudioBytes,start,duration);}Console.WriteLine("Scene "+(s+1)+" at "+(n/(float)Fps)+" seconds");}}}Icon.Dispose();Console.WriteLine("Rendered "+Total/(float)Fps+" seconds. Narration "+(Voice==null?"not supplied":"included"));return 0;}
}

