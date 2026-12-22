(function(root){
  'use strict';
  const KEY='pgSettings', HOSTS={'mail.google.com':'gmail','web.whatsapp.com':'whatsapp'};
  const defaults=()=>({mode:'balanced',sites:{gmail:false,whatsapp:false},customPhrases:[],ignorePhrases:[],customSeverity:'medium',reminders:true});
  const clean=list=>[...new Set((Array.isArray(list)?list:[]).filter(x=>typeof x==='string').map(x=>x.trim().toLowerCase()).filter(x=>x.length>=2&&x.length<=100))].slice(0,50);
  function normalize(raw={}){
    raw=raw||{};
    return {mode:raw.mode==='strict'?'strict':'balanced',sites:{gmail:raw.sites?.gmail===true,whatsapp:raw.sites?.whatsapp===true},customPhrases:clean(raw.customPhrases),ignorePhrases:clean(raw.ignorePhrases),customSeverity:raw.customSeverity==='high'?'high':'medium',reminders:raw.reminders!==false};
  }
  async function load(storage=chrome.storage){
    const stored=await storage.local.get(KEY);
    if(stored[KEY]) return normalize(stored[KEY]);
    const legacy=await storage.sync.get('customPhrases');
    const result=normalize({...defaults(),customPhrases:legacy.customPhrases});
    const latest=await storage.local.get(KEY);
    if(latest[KEY]) return normalize(latest[KEY]);
    await storage.local.set({[KEY]:result}); return result;
  }
  async function save(value,storage=chrome.storage){const settings=normalize(value);await storage.local.set({[KEY]:settings});return settings;}
  function site(url){try{const parsed=new URL(url);return parsed.protocol==='https:'?HOSTS[parsed.hostname]||null:null;}catch{return null;}}
  const api={KEY,defaults,normalize,load,save,site};
  if(typeof module!=='undefined'&&module.exports)module.exports=api;else root.PGSettings=api;
})(globalThis);
