# Placeholder Guard launch film

The current cut is a 55.7-second, 1920x1080 / 30 fps animated product illustration. It follows a fictional draft through an unfinished-template warning, user correction and simulated retry, followed by a short chat example. The review interaction is based on the extension's actual behavior; this film is not live-site evidence. No private messages or accounts are used.

The original music is generated directly by LaunchFilm.cs: 112 BPM electro-funk, syncopated bass, drums and keys with a short break for the first warning, timed interface cues and a closing flourish. The narrated cut retains the original score, with smooth side-chain ducking and seven scene-timed spoken cues generated with Kokoro Bella. Version 5 replaces that score with a licensed instrumental; the animation and seven aligned voice cues are unchanged.

Rebuild on Windows using .NET Framework and Media Foundation:

```powershell
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
New-Item -ItemType Directory -Force dist/video | Out-Null
$d = (Resolve-Path dist/video).Path
$s = (Resolve-Path video).Path
& $csc /nologo /optimize+ /unsafe /target:exe "/out:$d\LaunchFilm.exe" /reference:System.Drawing.dll "$s\LaunchFilm.cs" "$s\Encoder.cs"
node video/align-launch-voice.cjs video/assets/narration-bella.wav "$d\narration-v4.wav"
& "$d\LaunchFilm.exe" $d (Resolve-Path icons/icon128.png).Path "$d\narration-v4.wav"
```

The included raw 24 kHz mono PCM16 narration has seven spoken cues separated by explicit two-second pauses (see the caption file). The renderer produces Placeholder_Guard_Launch_V4.mp4 and cover-v3.png; omit the narration argument for the instrumental cut. The 1080p encoder target was raised from 0.9 to 1.8 Mbps. Use the optional preview argument to produce selected storyboard frames instead. Render.cs, assets and align-voice.cjs are retained as archival sources of earlier cuts. The actual interactive detector remains available on the product site.

## Soundtrack-only revision (V5)

Music: [Funky Chunk](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1500054) by Kevin MacLeod (incompetech.com), licensed [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The first 55.7 seconds are excerpted, faded and smoothly ducked beneath the original voice track. The source MP3 can be downloaded from the artist's page rather than duplicating it in this repository.

After rebuilding V4 above, download the source MP3 as Funky-Chunk.mp3 in the output directory, then use the remuxer:

    & $csc /nologo /optimize+ /target:exe "/out:$d\RemixFilm.exe" "$s\RemixFilm.cs" "$s\Encoder.cs"
    & "$d\RemixFilm.exe" "$d\Placeholder_Guard_Launch_V4.mp4" "$d\narration-v4.wav" "$d\Funky-Chunk.mp3" "$d\Placeholder_Guard_Launch_V5.mp4"

Only AAC audio is encoded. The H.264 sample stream is copied without transcoding; the remuxer prints hashes for both video streams for comparison.