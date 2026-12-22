using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

internal static class Verify
{
    [DllImport("mfplat.dll")] private static extern int MFStartup(int version, int flags);
    [DllImport("mfplat.dll")] private static extern int MFShutdown();
    [DllImport("mfplat.dll")] private static extern int MFCreateMediaType(out IntPtr type);
    [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
    private static extern int MFCreateSourceReaderFromURL(string path, IntPtr attrs, out IntPtr reader);
    private delegate int GetType(IntPtr self, int stream, int typeIndex, out IntPtr mediaType);
    private delegate int Selection(IntPtr self, int stream, int selected);
    private delegate int SetGuid(IntPtr self, ref Guid key, ref Guid value);
    private delegate int SetType(IntPtr self, int stream, IntPtr reserved, IntPtr mediaType);
    private delegate int Read(IntPtr self, int stream, int control, out int actual, out int flags, out long time, out IntPtr sample);
    private delegate int GetBuffer(IntPtr self, out IntPtr buffer);
    private delegate int LockBuffer(IntPtr self, out IntPtr start, out int max, out int used);
    private delegate int Unlock(IntPtr self);

    private static T Slot<T>(IntPtr p, int n) where T : class
    {
        IntPtr address = Marshal.ReadIntPtr(Marshal.ReadIntPtr(p), n * IntPtr.Size);
        return (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
    }

    private static void Check(int error, string action)
    {
        if (error < 0) throw new COMException(action, error);
    }

    private static IntPtr Open(string file, int stream, string majorId, string subtypeId)
    {
        IntPtr reader, media;
        Check(MFCreateSourceReaderFromURL(file, IntPtr.Zero, out reader), "Open MP4");
        Check(Slot<Selection>(reader, 4)(reader, -2, 0), "Deselect streams");
        Check(Slot<Selection>(reader, 4)(reader, stream, 1), "Select validation stream");
        Check(Slot<GetType>(reader, 5)(reader, stream, 0, out media), "Read native type");
        Marshal.Release(media);
        Check(MFCreateMediaType(out media), "Create decode format");
        Guid majorAttr = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
        Guid subtypeAttr = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
        Guid major = new Guid(majorId), subtype = new Guid(subtypeId);
        Check(Slot<SetGuid>(media, 24)(media, ref majorAttr, ref major), "Set major type");
        Check(Slot<SetGuid>(media, 24)(media, ref subtypeAttr, ref subtype), "Set decode subtype");
        Check(Slot<SetType>(reader, 7)(reader, stream, IntPtr.Zero, media), "Configure decoder");
        Marshal.Release(media);
        return reader;
    }

    private static byte[] Sample(IntPtr reader, int stream, out long time)
    {
        int actual, flags;
        IntPtr sample;
        do
        {
            Check(Slot<Read>(reader, 9)(reader, stream, 0, out actual, out flags, out time, out sample), "Decode sample");
            if ((flags & 2) != 0) return null;
        } while (sample == IntPtr.Zero);
        IntPtr buffer, ptr;
        int max, size;
        Check(Slot<GetBuffer>(sample, 41)(sample, out buffer), "Get sample bytes");
        Check(Slot<LockBuffer>(buffer, 3)(buffer, out ptr, out max, out size), "Lock sample buffer");
        byte[] bytes = new byte[size];
        Marshal.Copy(ptr, bytes, 0, size);
        Check(Slot<Unlock>(buffer, 4)(buffer), "Unlock sample buffer");
        Marshal.Release(buffer);
        Marshal.Release(sample);
        return bytes;
    }

    private static int VideoWidth=1280, VideoHeight=720;
    private static void Still(byte[] frame, string path)
    {
        int w = VideoWidth, h = VideoHeight;
        int stride=0,padded=0; foreach(int candidate in new[]{w,w+64,w+128,2048,2560}) { foreach(int height in new[]{h,(h+15)/16*16,(h+31)/32*32,(h+63)/64*64,(h+127)/128*128}) { if(frame.Length==candidate*height*3/2){stride=candidate;padded=height;break;} } if(stride!=0) break; } if(stride==0) throw new InvalidDataException("Unexpected decoded NV12 geometry: "+frame.Length+" bytes"); Console.WriteLine("Decoded NV12 buffer {0}x{1}; extracting visible {2}x{3}",stride,padded,w,h);
        using (var image = new Bitmap(w, h, PixelFormat.Format24bppRgb))
        {
            var bits = image.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            var rgb = new byte[bits.Stride * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int uv = stride*padded + y/2*stride + (x & ~1);
                    int p = y * bits.Stride + x * 3;
                    int l = (frame[y*stride+x] - 16) * 298;
                    int u = frame[uv] - 128, v = frame[uv + 1] - 128;
                    rgb[p] = Clamp((l + 541 * u + 128) >> 8);
                    rgb[p + 1] = Clamp((l - 55 * u - 136 * v + 128) >> 8);
                    rgb[p + 2] = Clamp((l + 459 * v + 128) >> 8);
                }
            Marshal.Copy(rgb, 0, bits.Scan0, rgb.Length);
            image.UnlockBits(bits);
            image.Save(path, ImageFormat.Png);
        }
    }

    private static byte Clamp(int value) { return (byte)Math.Max(0, Math.Min(255, value)); }

    private static void Main(string[] args)
    {
        Check(MFStartup(0x00020070, 0), "Media initialization");
        try
        {
            const int video = -4, audio = -3;
            IntPtr reader = Open(args[0], video, "73646976-0000-0010-8000-00aa00389b71", "3231564e-0000-0010-8000-00aa00389b71");
            bool hd=Array.IndexOf(args,"--1080")>=0; if(hd){VideoWidth=1920;VideoHeight=1080;} var targets = hd ? new[] { 2, 7, 11, 15, 20, 25, 30, 35, 40, 47, 53 } : args.Length > 1 ? new[] { 1 } : new[] { 2, 10, 18, 24, 29, 35, 42 };
            int index = 0, frames = 0;
            long time, last = 0;
            byte[] bytes;
            while ((bytes = Sample(reader, video, out time)) != null)
            {
                frames++;
                last = time;
                if (index < targets.Length && time >= targets[index] * 10000000L)
                {
                    Still(bytes, "launch-decoded-" + targets[index] + ".png");
                    index++;
                }
            }
            Marshal.Release(reader);
            if (index != targets.Length || (hd && frames < 1670) || (args.Length == 1 && frames < 1320)) throw new InvalidDataException("Video is incomplete");
            Console.WriteLine("Decoded {0} frames, last at {1:0.00}s", frames, last / 10000000.0);
            reader = Open(args[0], audio, "73647561-0000-0010-8000-00aa00389b71", "00000001-0000-0010-8000-00aa00389b71");
            int peak = 0, count = 0; long audioLast=0;
            double squares = 0;
            while ((bytes = Sample(reader, audio, out time)) != null)
            {
                audioLast=time; for (int k = 0; k < bytes.Length; k += 2)
                {
                    int sample = BitConverter.ToInt16(bytes, k);
                    peak = Math.Max(peak, Math.Abs(sample));
                    squares += (double)sample * sample;
                    count++;
                }
            }
            Marshal.Release(reader);
            double rms = Math.Sqrt(squares / count);
            if (peak < 800 || peak >= 32767 || double.IsNaN(rms) || rms < 200) throw new InvalidDataException("Audio is unexpectedly quiet or clipping");
            Console.WriteLine("Decoded {0:N0} audio samples; peak {1:N0}, RMS {2:N0}; audio last at {3:0.000}s", count, peak, rms,audioLast/10000000.0);
        }
        finally { MFShutdown(); }
    }
}



