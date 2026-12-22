const fs=require('node:fs'),path=require('node:path');
const dest='dist/demo';fs.mkdirSync(dest,{recursive:true});
for(const name of ['index.html','style.css','demo.js','validation.md','product-demo.vtt'])fs.copyFileSync(path.join('docs',name),path.join(dest,name));
for(const [source,target] of [['src/core/detector.js','detector.js'],['src/content/ui.js','ui.js'],['icons/icon128.png','icon.png']])fs.copyFileSync(source,path.join(dest,target));
console.log('Standalone demo built in '+dest);

