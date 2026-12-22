/* Guard only trusted, cancelable send intents associated with a unique composer. */
(function(){
  'use strict';
  const site=PGSettings.site(location.href);if(!site)return;
  const ui=new PGReviewUI(),permit=new PGReview.ReviewPermit();
  let settings=null,reviewing=null,expiry=null,observer=null,revision=0,lastStatus='No verified send attempted';
  function invalidate(){permit.clear();clearTimeout(expiry);observer?.disconnect();observer=null;}
  function cancelReview(){reviewing=null;ui.close();invalidate();}
  function load(){const generation=++revision;PGSettings.load().then(s=>{if(generation===revision)settings=s;}).catch(()=>{if(generation===revision)settings=null;});}
  chrome.storage.onChanged.addListener((changes,area)=>{if(area==='local'&&changes[PGSettings.KEY]){revision++;settings=PGSettings.normalize(changes[PGSettings.KEY].newValue);cancelReview();}});
  load();
  document.addEventListener('input',e=>{if(!ui.owns(e)){invalidate();if(reviewing)cancelReview();}},true);
  for(const type of ['pointerdown','focusin'])document.addEventListener(type,e=>{if(!ui.owns(e)&&permit.token){const c=permit.token.context;if(!c.root.contains(e.target)||(type==='pointerdown'&&!c.action.contains(e.target)))invalidate();}},true);
  window.addEventListener('pagehide',cancelReview);window.addEventListener('hashchange',cancelReview);
  document.addEventListener('visibilitychange',()=>{if(document.hidden)cancelReview();});
  function handle(e){
    if(!settings?.sites[site]||ui.owns(e))return;
    if(e.type==='keydown'&&e.key!=='Enter')return;
    try{
      const action=PGAdapters.intent(site,e,location.href);if(!action){lastStatus='Limited: no eligible send intent matched';return;}
      const {context,kind}=action,draft=PGAdapters.read(context);if(!draft){lastStatus='Limited: draft unavailable';invalidate();return;}
      if(permit.consume(context,draft,kind)){lastStatus='Native retry authorized';invalidate();return;}
      const result=PGDetector.scan(draft,settings);
      lastStatus=result.partial?'Limited: partial scan':'Experimental: draft scanned';
      if(!PGDetector.blocks(result,settings)){
        if(result.partial||result.findings.length&&settings.reminders)ui.notice(result.partial?'Placeholder Guard: partial check, review manually.':result.findings.length+' possible unfinished item(s).');
        return;
      }
      // Render before preventing native action: an unexpected UI failure must not trap a send.
      const current={context,draft,kind};reviewing=current;
      const valid=()=>reviewing===current&&PGReview.sameContext(context,PGAdapters.context(site,context.action,location.href))&&PGReview.sameDraft(draft,PGAdapters.read(context));
      const finish=f=>{const ok=valid();reviewing=null;invalidate();if(ok)PGAdapters.focusFinding(context,f,draft);};
      ui.show(result,{review:()=>finish(),find:f=>finish(f),override:()=>{
        if(!valid()){finish();ui.notice('Draft changed. Review and try again.');return;}
        reviewing=null;PGAdapters.focusFinding(context,null,draft);
        permit.issue(context,draft,kind);clearTimeout(expiry);expiry=setTimeout(invalidate,15000);
        observer=new MutationObserver(invalidate);observer.observe(context.root,{childList:true,subtree:true,characterData:true});if(site==='whatsapp'){const header=document.querySelector('#main header');if(header)observer.observe(header,{childList:true,subtree:true,characterData:true});}
        ui.notice(kind==='click'?'Reviewed. Click the same Send button again within 15 seconds.':'Reviewed. Repeat the same send shortcut within 15 seconds.');
      }});
      e.preventDefault();e.stopImmediatePropagation();
    }catch{lastStatus='Limited: check unavailable';cancelReview();}
  }
  // Register on window at document_start, before page document-level handlers.
  window.addEventListener('click',handle,true);window.addEventListener('keydown',handle,true);
  chrome.runtime.onMessage.addListener((msg,sender,reply)=>{if(sender.id===chrome.runtime.id&&msg?.type==='pg-status')reply({site,enabled:!!settings?.sites[site],status:settings?lastStatus:'Settings unavailable'});});
})();
