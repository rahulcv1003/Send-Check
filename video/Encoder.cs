using System;
using System.Runtime.InteropServices;

internal sealed class Encoder : IDisposable
{
    [DllImport("mfplat.dll")] private static extern int MFStartup(int version, int flags);
    [DllImport("mfplat.dll")] private static extern int MFShutdown();
    [DllImport("mfplat.dll")] private static extern int MFCreateMediaType(out IntPtr type);
    [DllImport("mfplat.dll")] private static extern int MFCreateSample(out IntPtr sample);
    [DllImport("mfplat.dll")] private static extern int MFCreateMemoryBuffer(int bytes, out IntPtr buffer);
    [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
    private static extern int MFCreateSinkWriterFromURL(string path, IntPtr stream, IntPtr attrs, out IntPtr writer);

    private delegate int Simple(IntPtr self);
    private delegate int SetGuid(IntPtr self, ref Guid key, ref Guid value);
    private delegate int SetInt(IntPtr self, ref Guid key, int value);
    private delegate int SetLong(IntPtr self, ref Guid key, long value);
    private delegate int AddStream(IntPtr self, IntPtr type, out int index);
    private delegate int SetInput(IntPtr self, int index, IntPtr type, IntPtr attrs);
    private delegate int WriteSample(IntPtr self, int index, IntPtr sample);
    private delegate int LockBuffer(IntPtr self, out IntPtr data, IntPtr max, IntPtr length);
    private delegate int SetLength(IntPtr self, int length);
    private delegate int SetTime(IntPtr self, long value);
    private delegate int AddBuffer(IntPtr self, IntPtr buffer);

    private static T Slot<T>(IntPtr p, int slot) where T : class
    {
        IntPtr entry = Marshal.ReadIntPtr(Marshal.ReadIntPtr(p), IntPtr.Size * slot);
        return (T)(object)Marshal.GetDelegateForFunctionPointer(entry, typeof(T));
    }

    private static void Check(int hr)
    {
        if (hr < 0) Marshal.ThrowExceptionForHR(hr);
    }

    private static readonly Guid Major = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
    private static readonly Guid Subtype = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
    private static readonly Guid Video = new Guid("73646976-0000-0010-8000-00aa00389b71");
    private static readonly Guid Audio = new Guid("73647561-0000-0010-8000-00aa00389b71");
    private IntPtr writer;
    private int videoIndex;
    private int audioIndex;

    private static void GuidValue(IntPtr media, Guid key, Guid value)
    {
        Check(Slot<SetGuid>(media, 24)(media, ref key, ref value));
    }

    private static void IntValue(IntPtr media, string name, int value)
    {
        Guid key = new Guid(name);
        Check(Slot<SetInt>(media, 21)(media, ref key, value));
    }

    private static void Pair(IntPtr media, string name, int high, int low)
    {
        Guid key = new Guid(name);
        Check(Slot<SetLong>(media, 22)(media, ref key, ((long)high << 32) | (uint)low));
    }

    private static IntPtr MediaType(Guid major, string subtype)
    {
        IntPtr media;
        Check(MFCreateMediaType(out media));
        GuidValue(media, Major, major);
        GuidValue(media, Subtype, new Guid(subtype));
        return media;
    }

    private static IntPtr VideoType(string subtype, int width, int height, int fps, bool encoded)
    {
        IntPtr media = MediaType(Video, subtype);
        Pair(media, "1652c33d-d6b2-4012-b834-72030849a37d", width, height);
        Pair(media, "c459a2e8-3d2c-4e44-b132-fee5156c7bb0", fps, 1);
        Pair(media, "c6376a1e-8d0a-4027-be45-6d9a0ad39bb6", 1, 1);
        IntValue(media, "e2724bb8-e676-4806-b4b2-a8d6efb44ccd", 2);
        if (encoded) IntValue(media, "20332624-fb0d-4d9e-bd0d-cbf6786c102e", width >= 1920 ? 1800000 : 3500000);
        else IntValue(media, "644b4e48-1e02-4516-b0eb-c01ca9d49ac6", width);
        return media;
    }

    private static IntPtr AudioType(bool encoded)
    {
        IntPtr media = MediaType(Audio, encoded ?
            "00001610-0000-0010-8000-00aa00389b71" : "00000001-0000-0010-8000-00aa00389b71");
        IntValue(media, "37e48bf5-645e-4c5b-89de-ada9e29b696a", 2);
        IntValue(media, "5faeeae7-0290-4c31-9e8a-c534f68d9dba", 48000);
        IntValue(media, "f2deb57f-40fa-4764-aa33-ed4f2d1ff669", 16);
        IntValue(media, "1aab75c8-cfef-451c-ab95-ac034b8e1731", encoded ? 12000 : 192000);
        if (!encoded) IntValue(media, "322de230-9eeb-43bd-ab7a-ff412251541d", 4);
        return media;
    }

    public Encoder(string path, int width, int height, int fps)
    {
        Check(MFStartup(0x00020070, 0));
        Check(MFCreateSinkWriterFromURL(path, IntPtr.Zero, IntPtr.Zero, out writer));
        IntPtr videoOut = VideoType("34363248-0000-0010-8000-00aa00389b71", width, height, fps, true);
        IntPtr videoIn = VideoType("3231564e-0000-0010-8000-00aa00389b71", width, height, fps, false);
        IntPtr audioOut = AudioType(true);
        IntPtr audioIn = AudioType(false);
        try
        {
            Check(Slot<AddStream>(writer, 3)(writer, videoOut, out videoIndex));
            Check(Slot<AddStream>(writer, 3)(writer, audioOut, out audioIndex));
            Check(Slot<SetInput>(writer, 4)(writer, videoIndex, videoIn, IntPtr.Zero));
            Check(Slot<SetInput>(writer, 4)(writer, audioIndex, audioIn, IntPtr.Zero));
            Check(Slot<Simple>(writer, 5)(writer));
        }
        finally
        {
            Marshal.Release(videoOut);
            Marshal.Release(videoIn);
            Marshal.Release(audioOut);
            Marshal.Release(audioIn);
        }
    }

    // Remux an existing H.264 track without transcoding; encode only new PCM audio.
    public Encoder(string path, IntPtr nativeVideo)
    {
        Check(MFStartup(0x00020070, 0));
        Check(MFCreateSinkWriterFromURL(path, IntPtr.Zero, IntPtr.Zero, out writer));
        IntPtr audioOut = AudioType(true), audioIn = AudioType(false);
        try
        {
            Check(Slot<AddStream>(writer, 3)(writer, nativeVideo, out videoIndex));
            Check(Slot<AddStream>(writer, 3)(writer, audioOut, out audioIndex));
            Check(Slot<SetInput>(writer, 4)(writer, videoIndex, nativeVideo, IntPtr.Zero));
            Check(Slot<SetInput>(writer, 4)(writer, audioIndex, audioIn, IntPtr.Zero));
            Check(Slot<Simple>(writer, 5)(writer));
        }
        finally { Marshal.Release(audioOut); Marshal.Release(audioIn); }
    }

    public void WriteNativeVideo(IntPtr sample)
    {
        Check(Slot<WriteSample>(writer, 6)(writer, videoIndex, sample));
    }

    internal static IntPtr StereoPcmType() { return AudioType(false); }

    public void Write(bool video, byte[] bytes, long time, long duration)
    {
        IntPtr sample;
        IntPtr buffer;
        Check(MFCreateSample(out sample));
        Check(MFCreateMemoryBuffer(bytes.Length, out buffer));
        try
        {
            IntPtr ptr;
            Check(Slot<LockBuffer>(buffer, 3)(buffer, out ptr, IntPtr.Zero, IntPtr.Zero));
            Marshal.Copy(bytes, 0, ptr, bytes.Length);
            Check(Slot<Simple>(buffer, 4)(buffer));
            Check(Slot<SetLength>(buffer, 6)(buffer, bytes.Length));
            Check(Slot<AddBuffer>(sample, 42)(sample, buffer));
            Check(Slot<SetTime>(sample, 36)(sample, time));
            Check(Slot<SetTime>(sample, 38)(sample, duration));
            Check(Slot<WriteSample>(writer, 6)(writer, video ? videoIndex : audioIndex, sample));
        }
        finally
        {
            Marshal.Release(buffer);
            Marshal.Release(sample);
        }
    }

    public void Dispose()
    {
        try { Check(Slot<Simple>(writer, 11)(writer)); }
        finally
        {
            Marshal.Release(writer);
            MFShutdown();
        }
    }
}
