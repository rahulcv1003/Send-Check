# Placeholder Guard launch film

The current cut is a 55.7-second, 1920x1080 / 30 fps animated product illustration. It follows a fictional draft through an unfinished-template warning, user correction and simulated retry, followed by a short chat example. The review interaction is based on the extension's actual behavior; this film is not live-site evidence. No private messages or accounts are used.

The original music is generated directly by LaunchFilm.cs: 112 BPM electro-funk, syncopated bass, drums and keys with a short break for the first warning, timed interface cues and a closing flourish. There is no voiceover or externally licensed music.

Rebuild on Windows using .NET Framework and Media Foundation:

```powershell
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
New-Item -ItemType Directory -Force dist/video | Out-Null
$d = (Resolve-Path dist/video).Path
$s = (Resolve-Path video).Path
& $csc /nologo /optimize+ /unsafe /target:exe "/out:$d\LaunchFilm.exe" /reference:System.Drawing.dll "$s\LaunchFilm.cs" "$s\Encoder.cs"
& "$d\LaunchFilm.exe" $d (Resolve-Path icons/icon128.png).Path
```

The renderer produces Placeholder_Guard_Launch_V3.mp4 and cover-v3.png. Use the optional preview argument to produce selected storyboard frames instead. Render.cs, assets and align-voice.cjs are retained as archival sources of earlier cuts. The actual interactive detector remains available on the product site.

