/* Measure and align the seven spoken cues without changing the voice's pitch or speed. */
const fs = require('fs');
const buf=fs.readFileSync(process.argv[2]); let rate,channel,bits,pcm;
for(let i=12;i+8<=buf.length;){let n=buf.readUInt32LE(i+4),id=buf.toString('ascii',i,i+4);if(id==='fmt '){channel=buf.readUInt16LE(i+10);rate=buf.readUInt32LE(i+12);bits=buf.readUInt16LE(i+22);}if(id==='data')pcm=buf.subarray(i+8,i+8+n);i+=8+n+(n&1);}
if(!pcm||bits!==16||channel!==1||rate!==24000)throw Error('Expected mono 24kHz PCM16');
const source=new Int16Array(pcm.buffer,pcm.byteOffset,pcm.length/2);
const step=240,frames=Math.ceil(source.length/step),active=[];
for(let i=0;i<frames;i++){let sum=0;for(let j=0;j<step&&i*step+j<source.length;j++){let v=source[i*step+j];sum+=v*v;}active.push(Math.sqrt(sum/step)>85);}
let regions=[],start=-1,end=-1;
for(let i=0;i<frames;i++){if(active[i]){if(start<0)start=i;end=i;}else if(start>=0&&i-end>125){regions.push([Math.max(0,start-12)/100,Math.min(frames,end+13)/100]);start=-1;end=-1;}}
if(start>=0)regions.push([Math.max(0,start-12)/100,Math.min(frames,end+13)/100]);
console.log('Source duration:',source.length/rate,'Detected cues:',JSON.stringify(regions));
if(!process.argv[3])process.exit(0);
if(regions.length!==7)throw Error('Expected seven complete phrase groups. Inspect the source timing.');
const slots=[[.8,8.5],[11.4,17.25],[18.35,27.3],[29.7,32.1],[34.1,42.6],[43.6,50.9],[51.0,55.55]];
const texts=["You've got the email ready. Except... you missed two little things.","Before it goes out, Placeholder Guard catches the unfinished name and link.","You're in control. Fix what's missing, then try again.","And now, you're ready to send.","The same check can catch a forgotten link in supported WhatsApp messages.","It runs right in your browser. No draft uploads. No message history.","Placeholder Guard. Catch it before you hit send."];
const out=Buffer.alloc(1671*800*2), timings=[];
for(let i=0;i<7;i++){
 const [a,b]=regions[i], [start,limit]=slots[i];let n=Math.round((b-a)*rate),src=Math.round(a*rate),dst=Math.round(start*rate);
 if(start+n/rate>limit){console.warn('Cue extends beyond preferred window:',i+1,(start+n/rate).toFixed(2));if(i===6||start+n/rate>slots[i+1][0]-.12)throw Error('Cue overlaps next cue');}
 let sq=0,peak=0;for(let j=0;j<n;j++){let v=source[src+j]||0;peak=Math.max(peak,Math.abs(v));sq+=v*v;}
 const gain=Math.min(1.35,24500/Math.max(1,peak),3900/Math.max(1,Math.sqrt(sq/n)));
 for(let j=0;j<n;j++){const fade=Math.min(1,j/(rate*.025),(n-1-j)/(rate*.025));out.writeInt16LE(Math.round((source[src+j]||0)*gain*fade),(dst+j)*2);}
 timings.push({start,end:start+n/rate,text:texts[i]});
}
let h=Buffer.alloc(44);h.write('RIFF');h.writeUInt32LE(36+out.length,4);h.write('WAVEfmt ',8);h.writeUInt32LE(16,16);h.writeUInt16LE(1,20);h.writeUInt16LE(1,22);h.writeUInt32LE(rate,24);h.writeUInt32LE(rate*2,28);h.writeUInt16LE(2,32);h.writeUInt16LE(16,34);h.write('data',36);h.writeUInt32LE(out.length,40);
fs.writeFileSync(process.argv[3],Buffer.concat([h,out]));fs.writeFileSync(process.argv[3]+'.json',JSON.stringify(timings,null,2));console.log(timings);

