const fs=require('node:fs'),assert=require('node:assert/strict'),path=require('node:path'),{execFileSync}=require('node:child_process');
const m=require('../manifest.json');assert.equal(m.manifest_version,3);assert.deepEqual(m.permissions,['storage']);assert.equal(m.content_scripts[0].all_frames,false);assert.equal(m.content_scripts[0].run_at,'document_start');assert.deepEqual(m.content_scripts[0].matches,m.host_permissions);assert(!JSON.stringify(m).includes('<all_urls>'));
const paths=[...m.content_scripts[0].js,m.options_ui.page,m.action.default_popup,...Object.values(m.icons)];
for(const p of paths)assert(fs.existsSync(p),p);
for(const [size,p] of Object.entries(m.icons)){const b=fs.readFileSync(p);assert.equal(b.readUInt32BE(16),Number(size),p+' width');assert.equal(b.readUInt32BE(20),Number(size),p+' height');}
function walk(dir){for(const e of fs.readdirSync(dir,{withFileTypes:true})){const p=path.join(dir,e.name);if(e.isDirectory())walk(p);else if(e.name.endsWith('.js'))execFileSync(process.execPath,['--check',p]);}}walk('src');walk('docs');console.log('Manifest, icon dimensions, required files and JS syntax validated.');
