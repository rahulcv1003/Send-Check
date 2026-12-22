/* Deliberately narrow English-locale selectors. No document-wide draft fallback. */
(function(root){
  'use strict';
  // Gmail embeds directional marks around localized shortcut hints.
  const sendLabel=b=>(b.getAttribute('data-tooltip')||b.getAttribute('aria-label')||b.textContent||'').replace(/\p{Bidi_Control}/gu,'').trim();
  const specs={
    gmail:{root:'[role="dialog"]',editor:'[contenteditable="true"][aria-label="Message Body"]',subject:'input[name="subjectbox"]',button:'button,[role="button"]',send:b=>/^(send)(?:\s*\([^)]*\))?$/i.test(sendLabel(b)),quote:'.gmail_quote,.gmail_signature,blockquote',shortcut:e=>(e.ctrlKey||e.metaKey)&&!e.shiftKey&&!e.altKey},
    whatsapp:{root:'#main footer',editor:'[contenteditable="true"][role="textbox"]',subject:null,button:'button,[role="button"]',send:b=>/^send$/i.test((b.getAttribute('aria-label')||b.getAttribute('title')||'').trim())||!!b.querySelector('[data-icon="send"]'),quote:'[data-quoted-message]',shortcut:e=>!e.ctrlKey&&!e.metaKey&&!e.shiftKey&&!e.altKey}
  };
  const visible=el=>!!el&&el.isConnected&&!el.hidden&&el.getAttribute('aria-hidden')!=='true'&&(!el.getClientRects||el.getClientRects().length>0);
  function unique(elements){const list=Array.from(elements).filter(visible);return list.length===1?list[0]:null;}
  function context(site,target,route){
    const spec=specs[site]; if(!spec||!target?.closest) return null;
    const container=target.closest(spec.root); if(!visible(container))return null;
    const editor=unique(container.querySelectorAll(spec.editor));
    const action=unique(Array.from(container.querySelectorAll(spec.button)).filter(spec.send));
    const subjects=spec.subject?Array.from(container.querySelectorAll(spec.subject)).filter(visible):[];
    if(!editor||!action||subjects.length>1)return null;
    return {root:container,editor,subject:subjects[0]||null,action,route,site};
  }
  function intent(site,event,route){
    if(event.defaultPrevented||!event.cancelable||!event.isTrusted) return null;
    const spec=specs[site]; if(!spec)return null;
    const ctx=context(site,event.target,route);if(!ctx)return null;
    if(event.type==='click'&&event.button===0&&event.target.closest(spec.button)===ctx.action&&!event.ctrlKey&&!event.metaKey&&!event.shiftKey&&!event.altKey)return {context:ctx,kind:'click'};
    if(event.type==='keydown'&&event.key==='Enter'&&!event.isComposing&&event.keyCode!==229&&!event.repeat&&spec.shortcut(event)&& (ctx.editor.contains(event.target)||ctx.subject===event.target))return {context:ctx,kind:'shortcut'};
    return null;
  }
  function read(ctx){
    if(!visible(ctx.root)||!visible(ctx.editor)||!visible(ctx.action)||!ctx.root.contains(ctx.editor)||!ctx.root.contains(ctx.action))return null;
    if(ctx.subject&&(!visible(ctx.subject)||!ctx.root.contains(ctx.subject)))return null;
    const spec=specs[ctx.site]; let body;
    if(ctx.editor.querySelector(spec.quote)){
      const copy=ctx.editor.cloneNode(true);copy.querySelectorAll(spec.quote).forEach(n=>n.remove());
      body=Array.from(copy.childNodes).map(n=>n.nodeType===1&&/^(DIV|P|BR)$/.test(n.tagName)?n.textContent+'\n':n.textContent).join('');
    }else body=ctx.editor.innerText??ctx.editor.textContent??'';
    return {body,subject:ctx.subject?.value||''};
  }
  function focusFinding(ctx,finding,snapshot){
    const field=finding?.field==='subject'?ctx.subject:ctx.editor;
    if(!visible(field)||!ctx.root.contains(field))return false;
    field.focus();field.scrollIntoView?.({block:'nearest'});
    if(!finding)return true;
    if(field===ctx.subject&&field.value===snapshot.subject){field.setSelectionRange(finding.start,finding.end);return true;}
    if(field===ctx.editor&&field.textContent===snapshot.body&&!field.querySelector(specs[ctx.site].quote)){
      const doc=field.ownerDocument, walker=doc.createTreeWalker(field,4);let node,offset=0,start,end;
      while((node=walker.nextNode())){const next=offset+node.length;if(!start&&finding.start<next)start=[node,finding.start-offset];if(!end&&finding.end<=next){end=[node,finding.end-offset];break;}offset=next;}
      if(start&&end){const range=doc.createRange();range.setStart(...start);range.setEnd(...end);const sel=doc.defaultView.getSelection();sel.removeAllRanges();sel.addRange(range);return true;}
    }
    return false;
  }
  const api={context,intent,read,focusFinding,visible};
  if(typeof module!=='undefined'&&module.exports)module.exports=api;else root.PGAdapters=api;
})(globalThis);
