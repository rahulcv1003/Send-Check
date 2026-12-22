/* Align Kokoro Heart voice to the six original visual beats, without time stretching. */
const fs = require('fs');
const input = fs.readFileSync(process.argv[2]);
let rate, channels, bits, voice;
for(let p=12; p+8<=input.length; ) {
  const id=input.toString('ascii',p,p+4), n=input.readUInt32LE(p+4);
  if(id==='fmt '){channels=input.readUInt16LE(p+10);rate=input.readUInt32LE(p+12);bits=input.readUInt16LE(p+22);}
  if(id==='data') voice=input.subarray(p+8,p+8+n);
  p+=8+n+(n&1);
}
if(channels!==1 || bits!==16 || rate!==24000 || !voice) throw Error('Expected mono 24 kHz PCM16 WAV');
const source=new Int16Array(voice.buffer,voice.byteOffset,voice.length/2);
const parts=[
  [0.24,6.42,0.21],
  [7.60,13.30,7.74],
  [14.52,21.76,14.77],
  [23.02,30.40,23.55],
  [31.66,38.62,31.02],
  [39.84,45.665,38.05]
];
const out=Buffer.alloc(44*rate*2);
let peak=0;
for(const [start,end,destination] of parts) {
  const src=Math.round(start*rate), count=Math.round((end-start)*rate), dst=Math.round(destination*rate);
  if(dst+count>44*rate)throw Error('Narration exceeds film');
  for(let i=0;i<count;i++){
    const fade=Math.min(1,i/(rate*.018),(count-1-i)/(rate*.018));
    const x=Math.round((source[src+i]||0)*1.35*fade);
    peak=Math.max(peak,Math.abs(x)); if(Math.abs(x)>32767)throw Error('Clipped sample');
    out.writeInt16LE(x,(dst+i)*2);
  }
}
const h=Buffer.alloc(44); h.write('RIFF');h.writeUInt32LE(36+out.length,4);h.write('WAVEfmt ',8);h.writeUInt32LE(16,16);h.writeUInt16LE(1,20);h.writeUInt16LE(1,22);h.writeUInt32LE(rate,24);h.writeUInt32LE(rate*2,28);h.writeUInt16LE(2,32);h.writeUInt16LE(16,34);h.write('data',36);h.writeUInt32LE(out.length,40);
fs.writeFileSync(process.argv[3],Buffer.concat([h,out]));
console.log('Aligned six phrases into 44 seconds. Peak:',peak);

