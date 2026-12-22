const assert=require('node:assert/strict');
const A=require('../src/content/adapters');
function element(attrs={},text=''){return {attrs,textContent:text,innerText:text,isConnected:true,hidden:false,getAttribute(k){return this.attrs[k]??null;},getClientRects(){return [1]},querySelector(){return null;},contains(n){return n===this;}};}
function fixture(body,subject=''){
 const r=element(),e=element({},body),s=element(),b=element({'aria-label':'Send'},'Send'),child=element();
 s.value=subject;const members=[r,e,s,b,child];r.contains=n=>members.includes(n);
 for(const n of members)n.closest=selector=>selector==='[role="dialog"]'?r:selector==='button,[role="button"]'&&(n===b||n===child)?b:null;
 r.querySelectorAll=selector=>selector.includes('contenteditable')?[e]:selector.includes('subjectbox')?[s]:[b];
 return {r,e,s,b,child};
}
const a=fixture('[NAME]','[LINK]'),b=fixture('Clean');
const click=target=>({type:'click',target,button:0,isTrusted:true,cancelable:true});
assert.equal(A.intent('gmail',click(a.child),'route').context.editor,a.e);
assert.equal(A.read(A.intent('gmail',click(a.b),'route').context).body,'[NAME]');
assert.equal(A.read(A.intent('gmail',click(b.b),'route').context).body,'Clean');
assert.equal(A.read(A.context('gmail',a.e,'route')).subject,'[LINK]');
assert.equal(A.intent('gmail',click(a.e),'route'),null);
assert.equal(A.intent('gmail',{...click(a.b),isTrusted:false},'route'),null);
assert.equal(A.intent('gmail',{type:'keydown',target:a.e,key:'Enter',ctrlKey:true,cancelable:true,isTrusted:true},'route').kind,'shortcut');
assert.equal(A.intent('gmail',{type:'keydown',target:a.e,key:'Enter',ctrlKey:true,isComposing:true,cancelable:true,isTrusted:true},'route'),null);
assert.equal(A.intent('gmail',{type:'keydown',target:a.e,key:'Enter',ctrlKey:true,repeat:true,cancelable:true,isTrusted:true},'route'),null);
assert.equal(A.context('zoho',a.e,'route'),null);
const live=fixture('[NAME]');live.b.attrs['data-tooltip']='Send \u202A(Ctrl-Enter)\u202C';live.b.attrs['aria-label']=live.b.attrs['data-tooltip'];
assert.equal(A.intent('gmail',click(live.b),'route').context.editor,live.e);
live.b.attrs['data-tooltip']='Send later';assert.equal(A.intent('gmail',click(live.b),'route'),null);
const original=a.r.querySelectorAll;a.r.querySelectorAll=s=>s.includes('contenteditable')?[a.e,b.e]:original(s);
assert.equal(A.intent('gmail',click(a.b),'route'),null);
a.r.querySelectorAll=original;a.e.isConnected=false;assert.equal(A.context('gmail',a.b,'route'),null);
const search=element({},'[NAME]');search.closest=()=>null;assert.equal(A.context('gmail',search,'route'),null);
console.log('15 synthetic adapter assertions passed (DOM doubles, not browser E2E).');
