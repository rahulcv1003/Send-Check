using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Replace the audio only. The original H.264 samples go straight to the MP4 muxer.
internal static class RemixFilm
{
    [DllImport("mfplat.dll")] static extern int MFStartup(int version, int flags);
    [DllImport("mfplat.dll")] static extern int MFShutdown();
    [DllImport("mfreadwrite.dll", CharSet=CharSet.Unicode)]
    static extern int MFCreateSourceReaderFromURL(string path, IntPtr attrs, out IntPtr reader);
    delegate int Selection(IntPtr self, int stream, int selected);
    delegate int NativeType(IntPtr self, int stream, int index, out IntPtr type);
    delegate int SetType(IntPtr self, int stream, IntPtr reserved, IntPtr type);
    delegate int Read(IntPtr self, int stream, int control, out int actual, out int flags, out long time, out IntPtr sample);
    delegate int GetBuffer(IntPtr self, out IntPtr buffer);
    delegate int LockBuffer(IntPtr self, out IntPtr data, out int max, out int used);
    delegate int Simple(IntPtr self);
    static T Slot<T>(IntPtr p,int n) where T:class {
        return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(p),n*IntPtr.Size),typeof(T));
    }
    static void Check(int hr,string action) { if(hr<0) throw new COMException(action,hr); }
    static IntPtr Open(string path,int stream,IntPtr type) {
        IntPtr r; Check(MFCreateSourceReaderFromURL(path,IntPtr.Zero,out r),"Open "+path);
        Check(Slot<Selection>(r,4)(r,-2,0),"Deselect streams");
        Check(Slot<Selection>(r,4)(r,stream,1),"Select stream");
        if(type!=IntPtr.Zero) Check(Slot<SetType>(r,7)(r,stream,IntPtr.Zero,type),"Set reader media format");
        return r;
    }
    static IntPtr Next(IntPtr r,int stream,out long time) {
        int actual,flags; IntPtr p;
        do {
            Check(Slot<Read>(r,9)(r,stream,0,out actual,out flags,out time,out p),"Read sample");
            if((flags&2)!=0) { if(p!=IntPtr.Zero) Marshal.Release(p); return IntPtr.Zero; }
        } while(p==IntPtr.Zero);
        return p;
    }
    static byte[] Bytes(IntPtr p) {
        IntPtr b,d; int max,n;
        Check(Slot<GetBuffer>(p,41)(p,out b),"Get sample buffer");
        Check(Slot<LockBuffer>(b,3)(b,out d,out max,out n),"Lock sample buffer");
        var bytes=new byte[n]; Marshal.Copy(d,bytes,0,n);
        Check(Slot<Simple>(b,4)(b),"Unlock"); Marshal.Release(b); return bytes;
    }
    static short[] Music(string path,int frames) {
        IntPtr type=Encoder.StereoPcmType(),r=Open(path,-3,type);
        Marshal.Release(type);
        using(var data=new MemoryStream()) {
            long t; IntPtr p;
            while(data.Length<frames*4L && (p=Next(r,-3,out t))!=IntPtr.Zero) {
                var b=Bytes(p); Marshal.Release(p); data.Write(b,0,b.Length);
            }
            Marshal.Release(r);
            if(data.Length<frames*4L) throw new InvalidDataException("Music is too short");
            var result=new short[frames*2]; Buffer.BlockCopy(data.ToArray(),0,result,0,frames*4);return result;
        }
    }
    static short[] Narration(string path) {
        using(var r=new BinaryReader(File.OpenRead(path))) {
            r.ReadBytes(12); int hz=0,ch=0,bits=0;
            while(r.BaseStream.Position+8<=r.BaseStream.Length) {
                string tag=new string(r.ReadChars(4)); int n=r.ReadInt32();
                long end=r.BaseStream.Position+n+(n&1);
                if(tag=="fmt ") { if(r.ReadInt16()!=1)throw new InvalidDataException("Not PCM"); ch=r.ReadInt16();hz=r.ReadInt32();r.ReadInt32();r.ReadInt16();bits=r.ReadInt16(); }
                if(tag=="data"){if(hz!=24000||ch!=1||bits!=16)throw new InvalidDataException("Expected 24 kHz mono PCM16");var s=new short[n/2];Buffer.BlockCopy(r.ReadBytes(n),0,s,0,n);return s;}
                r.BaseStream.Position=end;
            }
        }
        throw new InvalidDataException("No WAV data");
    }
    static byte[] Mix(short[] voice,short[] music,int frames) {
        var pcm=new byte[frames*4]; double squares=0, voiceSq=0, musicSq=0;int peak=0;
        for(int i=0;i<music.Length;i++) {double x=music[i]/32768.0;squares+=x*x;}
        double rms=Math.Sqrt(squares/music.Length);
        double gain=Math.Min(.55,.083/Math.Max(.001,rms)), env=0;
        for(int i=0;i<frames;i++) {
            int j=Math.Min(voice.Length-1,i/2),k=Math.Min(voice.Length-1,j+1);
            double v=(voice[j]+(i%2)*.5*(voice[k]-voice[j]))/32768.0*1.5;
            // Smooth voice-keyed duck, with a conservative backing level and no new cue sounds.
            int ahead=Math.Min(voice.Length-1,j+2400);
            double key=Math.Max(Math.Abs(v),Math.Abs(voice[ahead]/32768.0*1.5));
            double target=Math.Min(1,key*12);
            env+=(target-env)*(target>env?.0012:.00008);
            double fade=Math.Min(1,i/14400.0)*Math.Min(1,(frames-i)/48000.0);
            double g=gain*(1-.60*env)*fade;
            for(int c=0;c<2;c++){
                double m=music[i*2+c]/32768.0*g;
                double x=.88*Math.Tanh((v+m)*1.12);
                short q=(short)Math.Round(x*32767); int p=4*i+2*c;
                pcm[p]=(byte)q;pcm[p+1]=(byte)(q>>8);peak=Math.Max(peak,Math.Abs((int)q));musicSq+=m*m;voiceSq+=v*v;
            }
        }
        Console.WriteLine("Mix: music input RMS {0:F3}, gain {1:F3}, voice RMS {2:F3}, backing RMS {3:F3}, PCM peak {4}",rms,gain,Math.Sqrt(voiceSq/(2*frames)),Math.Sqrt(musicSq/(2*frames)),peak);
        return pcm;
    }
    static string HashVideo(string path) {
        IntPtr r=Open(path,-4,IntPtr.Zero);long time;IntPtr p;
        using(var sha=SHA256.Create()){
            int count=0;
            while((p=Next(r,-4,out time))!=IntPtr.Zero){var b=Bytes(p);Marshal.Release(p);sha.TransformBlock(b,0,b.Length,b,0);count++;}
            sha.TransformFinalBlock(new byte[0],0,0);Marshal.Release(r);
            return count+" samples "+BitConverter.ToString(sha.Hash).Replace("-","");
        }
    }
    static void Main(string[] args) {
        Check(MFStartup(0x00020070,0),"Start media foundation");
        try{
            if(args.Length==2&&args[0]=="--hash"){Console.WriteLine(HashVideo(args[1]));return;}
            var pcm=Mix(Narration(args[1]),Music(args[2],2673600),2673600);
            IntPtr r=Open(args[0],-4,IntPtr.Zero),native;
            Check(Slot<NativeType>(r,5)(r,-4,0,out native),"Get native H.264 type");
            int count=0;long time;IntPtr p;int a=0;
            using(var w=new Encoder(args[3],native)){
                while((p=Next(r,-4,out time))!=IntPtr.Zero){
                    w.WriteNativeVideo(p);Marshal.Release(p);count++;
                    // 48 kHz stereo, exactly 1600 frames for each 30 fps video frame.
                    if(a<pcm.Length){int n=Math.Min(6400,pcm.Length-a);var b=new byte[n];Buffer.BlockCopy(pcm,a,b,0,n);long start=(long)a*10000000/192000,end=(long)(a+n)*10000000/192000;w.Write(false,b,start,end-start);a+=n;}
                }
            }
            Marshal.Release(native);Marshal.Release(r);
            if(a!=pcm.Length||count!=1671)throw new InvalidDataException("Incomplete remux");
            Console.WriteLine("Remuxed {0} unchanged H.264 samples and {1} stereo PCM frames",count,a/4);
            Console.WriteLine("Original video: "+HashVideo(args[0]));Console.WriteLine("Remuxed video: "+HashVideo(args[3]));
        } finally {MFShutdown();}
    }
}
