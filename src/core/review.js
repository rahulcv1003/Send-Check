/* A permit never dispatches a send; it authorizes one identical native retry. */
(function(root){
  'use strict';
  const sameContext=(a,b)=>!!a&&!!b&&a.root===b.root&&a.editor===b.editor&&a.subject===b.subject&&a.action===b.action&&a.route===b.route;
  const sameDraft=(a,b)=>!!a&&!!b&&a.body===b.body&&a.subject===b.subject;
  class ReviewPermit {
    constructor(now=()=>Date.now()){this.now=now;this.clear();}
    clear(){this.token=null;}
    issue(context,draft,kind){this.token={context,draft,kind,until:this.now()+15000};}
    consume(context,draft,kind){const t=this.token;this.clear();return !!t&&this.now()<t.until&&sameContext(t.context,context)&&sameDraft(t.draft,draft)&&t.kind===kind;}
  }
  const api={ReviewPermit,sameContext,sameDraft};
  if(typeof module!=='undefined'&&module.exports)module.exports=api;else root.PGReview=api;
})(globalThis);
