const {scan}=require('../src/core/detector');const {performance}=require('node:perf_hooks');const os=require('node:os');
console.log(process.version,os.platform(),os.cpus()[0]?.model);
for(const size of [2000,20000,50000]){const body=('A normal professional update. [LINK] '.repeat(Math.ceil(size/37))).slice(0,size);const times=[];for(let i=0;i<110;i++){const t=performance.now();scan({body});if(i>=10)times.push(performance.now()-t);}times.sort((a,b)=>a-b);console.log(size+' chars: median '+times[49].toFixed(2)+'ms, p95 '+times[94].toFixed(2)+'ms (100 scans)');}
