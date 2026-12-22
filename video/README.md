# Placeholder Guard product film — revised cut

A 44-second product walkthrough at 1280×720 / 30 fps, edited from four genuine browser captures of the standalone demo. The captures contain fictional data only, not private Gmail or WhatsApp messages. The video shows simulated sending and the actual detector/review UI; the opt-in live extensions have separately documented coverage.

The narration uses the Kokoro Fable British English neural voice generated locally in Rescroll, with explicit pauses and a restrained original instrumental bed. It is not a human voice recording. The new cut is paced to the six actual phrase boundaries (see scenes.json). Optional English captions are provided in docs/product-demo.vtt.

To rebuild, copy the four PNG files in video/assets to dist/video, generate a PCM16 mono WAV using the transcript in docs/index.html with pauses, and save it as dist/video/narration-v2.wav. The WAV must be at most 44 seconds. Compile using the Windows .NET Framework C# compiler, then render using Media Foundation.

```powershell
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
New-Item -ItemType Directory -Force dist/video | Out-Null
Copy-Item video/assets/*.png dist/video/
$d = (Resolve-Path dist/video).Path
$s = (Resolve-Path video).Path
& $csc /nologo /optimize+ /unsafe /target:exe "/out:$d\RenderV2.exe" /reference:System.Drawing.dll "$s\Render.cs" "$s\Encoder.cs"
& "$d\RenderV2.exe" $d (Resolve-Path icons/icon128.png).Path
```

The renderer generates Placeholder_Guard_Product_Demo_V2.mp4 and cover-v2.png. The old align-voice.cjs tool is archival for the previous Heart narration. No message transmission takes place during the demonstration.

