# Placeholder Guard launch film

A 44-second 16:9 motion-design film. Visuals use a fictional application draft and a faithful reconstruction of our own review interface; no personal messages are shown. The soundtrack is original synthesized instrumental music. Voiceover is optional: add a mono/stereo PCM 16-bit WAV, aligned to the six scene windows, as `dist/video/narration.wav` before rendering. The narrated cut uses the open Kokoro neural model (Heart, American English), rendered through Rescroll. The six phrases are aligned without time stretching using `node video/align-voice.cjs dist/video/heart-raw.wav dist/video/narration.wav`. The generated WAV is not a human recording.

| Time | Narration |
|---|---|
| 0-7.5 | You've written the perfect email. All it takes is one forgotten name to turn it into an awkward moment. |
| 7.5-14.5 | Meet Placeholder Guard. A small Chrome extension that checks your draft before you send. |
| 14.5-23.5 | It spots unfinished names, links and drafting instructions, then pauses the send and tells you what needs attention. |
| 23.5-31 | Go back, fix the detail, and send as usual. Or explicitly review and retry an intentional placeholder. |
| 31-38 | Use it on Gmail and WhatsApp Web. Choose Balanced or Strict. Your drafts stay in your browser. |
| 38-44 | One small check. One less awkward message. Try Placeholder Guard. |

The renderer leaves voice headroom in the music mix. Compile using Windows .NET Framework C# and Media Foundation:

```powershell
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
New-Item -ItemType Directory -Force dist/video | Out-Null
$d = (Resolve-Path dist/video).Path
$s = (Resolve-Path video).Path
& $csc /nologo /optimize+ /unsafe /target:exe "/out:$d\Render.exe" /reference:System.Drawing.dll "$s\Render.cs" "$s\Encoder.cs"
& "$d\Render.exe" $d (Resolve-Path icons/icon128.png).Path
```

The film is designed to be understandable with captions and music only. Gmail and WhatsApp checks are opt-in and experimentally verified for the core supported text send paths. It is not a guarantee for every send route.

