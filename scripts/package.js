const fs=require('node:fs'),path=require('node:path'),{execFileSync}=require('node:child_process');
const stage='dist/extension';fs.mkdirSync(stage,{recursive:true});
for(const p of ['manifest.json','src','icons'])fs.cpSync(p,path.join(stage,p),{recursive:true});
const archive=path.resolve('dist/placeholder-guard.zip');
if(process.platform==='win32')execFileSync('powershell.exe',['-NoProfile','-Command',"Compress-Archive -Path '"+path.resolve(stage).replace(/'/g,"''")+"\\*' -DestinationPath '"+archive.replace(/'/g,"''")+"' -Force"]);
else execFileSync('zip',['-qr',archive,'.'],{cwd:stage});
console.log('Unpacked extension and ZIP created in dist/');
