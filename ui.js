(function(root){
  'use strict';
  const css=`
    :host{all:initial;color-scheme:light dark;font:14px/1.5 system-ui,sans-serif}
    dialog{box-sizing:border-box;width:min(460px,calc(100vw - 28px));max-height:85vh;overflow:auto;padding:24px;border:1px solid #cbd5e1;border-radius:18px;background:#fff;color:#14243a;box-shadow:0 20px 70px #0005}
    dialog::backdrop{background:#11213795} h2{font-size:22px;line-height:1.2;margin:0 0 8px} p{margin:0 0 16px;color:#526178}
    ul{list-style:none;padding:0;margin:16px 0;display:grid;gap:8px} li{display:flex;gap:12px;align-items:center;justify-content:space-between;border:1px solid #dce2ea;border-radius:9px;padding:10px}
    .detail{min-width:0} small{display:block;color:#526178} code{display:block;overflow-wrap:anywhere;color:#9a3412;font-size:14px;font-weight:650}
    button{font:inherit;font-weight:650;cursor:pointer;border:1px solid #b9c2d1;border-radius:8px;padding:8px 12px;background:#fff;color:#22354f} button:focus-visible{outline:3px solid #4c8bfa;outline-offset:2px}
    .actions{display:flex;flex-wrap:wrap;justify-content:flex-end;gap:9px;margin-top:20px}.primary{background:#193b66;color:white;border-color:#193b66}.notice{position:fixed;bottom:18px;right:18px;z-index:2147483647;max-width:min(350px,calc(100vw - 36px));padding:12px 16px;border:1px solid #aab9c9;background:#fff;color:#14243a;border-radius:10px;box-shadow:0 8px 30px #0003;pointer-events:none}
    @media(prefers-color-scheme:dark){dialog,.notice,button{background:#172235;color:#edf3fc;border-color:#526178}p,small{color:#bbc8db}li{border-color:#526178}code{color:#ffbd89}.primary{background:#b9d5ff;color:#10233e}}
  `;
  class ReviewUI{
    constructor(doc=document){this.doc=doc;this.host=null;this.modal=null;this.timer=null;}
    ensure(){if(this.host?.isConnected)return;this.host=this.doc.createElement('div');this.host.style.cssText='position:fixed;z-index:2147483647;inset:0;pointer-events:none';this.shadow=this.host.attachShadow({mode:'closed'});const style=this.doc.createElement('style');style.textContent=css;this.shadow.append(style);this.doc.body.append(this.host);}
    owns(event){return this.host&&event.composedPath().includes(this.host);}
    node(tag,text,cls){const n=this.doc.createElement(tag);if(text!==undefined)n.textContent=text;if(cls)n.className=cls;return n;}
    close(){if(this.modal){this.modal.close();this.modal.remove();this.modal=null;}}
    notice(text){this.ensure();clearTimeout(this.timer);this.shadow.querySelector('.notice')?.remove();const n=this.node('div',text,'notice');n.setAttribute('role','status');this.shadow.append(n);this.timer=setTimeout(()=>n.remove(),5000);}
    show(result,{review,override,find}){
      this.ensure();this.close();this.shadow.querySelector('.notice')?.remove();
      const d=this.node('dialog');d.style.pointerEvents='auto';d.setAttribute('aria-labelledby','pg-title');d.setAttribute('aria-describedby','pg-desc');
      const title=this.node('h2','Review before sending');title.id='pg-title';
      const desc=this.node('p',result.findings.length+' item'+(result.findings.length===1?'':'s')+' to review'+(result.partial?' • partial check; some text was not scanned.':'.'));desc.id='pg-desc';
      const list=this.node('ul');for(const f of result.findings){const li=this.node('li'),detail=this.node('div',undefined,'detail');detail.append(this.node('small',f.field==='subject'?'Subject':'Message'),this.node('code',f.text),this.node('small',f.explanation));const b=this.node('button','Find');b.type='button';b.setAttribute('aria-label','Find '+f.text+' in '+f.field);b.addEventListener('click',()=>{this.close();find(f);});li.append(detail,b);list.append(li);}
      const actions=this.node('div',undefined,'actions'),skip=this.node('button','Send anyway'),edit=this.node('button','Review message','primary');skip.type=edit.type='button';
      skip.addEventListener('click',()=>{this.close();override();});edit.addEventListener('click',()=>{this.close();review();});d.addEventListener('cancel',e=>{e.preventDefault();this.close();review();});
      actions.append(skip,edit);d.append(title,desc,list,actions);this.shadow.append(d);this.modal=d;d.showModal();edit.focus();
    }
  }
  root.PGReviewUI=ReviewUI;
})(globalThis);
