/* Deterministic scanner: original UTF-16 offsets, no DOM, storage or network. */
(function (root) {
  'use strict';
  const MAX_TEXT = 50000, MAX_FINDINGS = 200;
  const fields = 'name|first name|last name|full name|recipient|recipient name|customer|customer name|your name|company|company name|organization|email|email address|phone|phone number|mobile|address|date|time|location|title|role|designation|signature|subject|amount|price|number|reference|reference number|project|project id|link|url|file|attachment|details|description|placeholder|custom field|your data|insert here|insert text|to be filled|job title|job role|job id|job reference|position|position title|role name|role title|hiring manager|hiring manager name|recruiter|recruiter name|interviewer|interviewer name|manager name|contact name|contact person|department|team name|company website|start date|end date|joining date|notice period|current ctc|expected ctc|salary|portfolio link|linkedin url';
  const known = new Set(fields.split('|'));
  const normal = s => s.trim().toLowerCase().replace(/[_\s-]+/g, ' ');
  // [Date/Time] and [Name / Company] count when every part is a known field.
  const isField = s => { const v=normal(s); return known.has(v) || (v.includes('/') && v.split('/').every(x=>known.has(x.trim()))); };
  // [your phone number], [insert role]: instructions to the writer, whatever the noun.
  const isPrompt = s => /^(?:your|insert) \p{L}[\p{L}'’ /-]{1,40}$/u.test(normal(s));
  // Strict mode only: any other short bracketed phrase. Leaves [1], [x], [sic], [EXT], [ABC-12] and [text](url) alone.
  const ordinary = new Set(['sic','ext','external','internal','urgent','fyi','action required','confidential','redacted','link removed']);
  const isShortPhrase = m => { const v=m[1].trim(); return /^\p{L}[\p{L}\p{M}'’&./ -]*$/u.test(v) && v.length>1 && v.split(/\s+/).length<=4 && !ordinary.has(v.toLowerCase()) && m.input[m.index+m[0].length]!=='('; };
  const escape = s => s.replace(/[.*+?^{}$()|[\]\\]/g, '\\$&');
  const rules = [
    { id:'template.token', category:'template', severity:'high', re:/\{\{([^{}\r\n]{1,64})\}\}|\[([^\[\]\r\n]{1,64})\]|<([^<>\r\n]{1,64})>|\{([^{}\r\n]{1,64})\}/gu, test:m=>isField(m[1]||m[2]||m[3]||m[4]) || isPrompt(m[1]||m[2]||m[4]||'') || (m[1] && /^[a-z][\w-]{0,63}$/i.test(m[1])), explanation:'Replace this template field.' },
    { id:'instruction.explicit', category:'instruction', severity:'high', re:/\b(?:insert (?:your )?(?:name|date|time|link|url|amount|details|company name|email|phone number) here|add (?:details|your name|appropriate text|subject) here|replace (?:this text|everything in brackets)|fill (?:in )?the placeholders)\b/giu, explanation:'Complete this drafting instruction.' },
    { id:'instruction.ambiguous',category:'instruction',severity:'medium',re:/\b(?:insert (?:your )?(?:name|link|url|date|email|phone number)|replace with (?:your name|correct date)|update this before sending|lorem ipsum|dummy text)\b/giu, explanation:'Check whether this is an intentional instruction.' },
    { id:'unfinished.marker',category:'unfinished',severity:'medium',re:/\b(?:TBD|TBC|TODO|TBA)\b/giu, explanation:'Check this unfinished marker.' },
    { id:'unfinished.xxx',category:'unfinished',severity:'medium',re:/(?<![\w-])X{3,}(?![\w-])/gu,explanation:'Check this unfinished marker.' },
    { id:'unfinished.blank',category:'unfinished',severity:'medium',re:/_{3,}/gu,explanation:'Check this blank value.' }
  ];
  const strictRules = [
    { id:'template.bracket',category:'template',severity:'medium',re:/\[([^\[\]\r\n]{1,64})\]/gu,test:isShortPhrase,explanation:'Check this bracketed text. Strict mode flags any short bracketed phrase.' }
  ];
  function literals(list) {
    return [...new Set((Array.isArray(list)?list:[]).filter(x=>typeof x==='string').map(x=>x.trim()).filter(x=>x.length>=2&&x.length<=100).map(x=>x.toLowerCase()))].slice(0,50);
  }
  function codeRanges(text) {
    return [...text.matchAll(/(^|\n)[ \t]*\x60{3}[^\n]*\n[\s\S]*?(?:\n[ \t]*\x60{3}(?=\n|$)|$)|\x60[^\x60\n]+\x60/g)].map(m=>[m.index,m.index+m[0].length]);
  }
  function scan(draft, settings={}) {
    const findings=[]; let partial=false;
    const custom=literals(settings.customPhrases), ignore=new Set(literals(settings.ignorePhrases));
    const customRules=custom.map(s=>({id:'custom.literal',category:'custom',severity:settings.customSeverity==='high'?'high':'medium',re:new RegExp('(?<![\\p{L}\\p{N}_])'+escape(s)+'(?![\\p{L}\\p{N}_])','giu'),explanation:'Matches your personal rule.'}));
    for(const field of ['subject','body']) {
      const source=typeof draft?.[field]==='string'?draft[field]:'';
      if(source.length>MAX_TEXT) partial=true;
      const text=source.slice(0,MAX_TEXT), excluded=codeRanges(text), candidates=[];
      for(const rule of [...rules,...(settings.mode==='strict'?strictRules:[]),...customRules]) {
        for(const m of text.matchAll(rule.re)) {
          const start=m.index,end=start+m[0].length;
          if(rule.test&&!rule.test(m)) continue;
          if(ignore.has(m[0].toLowerCase())||excluded.some(([a,b])=>start>=a&&end<=b)) continue;
          candidates.push({ruleId:rule.id,category:rule.category,severity:rule.severity,field,start,end,text:m[0],explanation:rule.explanation});
          if(candidates.length>=MAX_FINDINGS*4){partial=true;break;}
        }
        if(candidates.length>=MAX_FINDINGS*4) break;
      }
      candidates.sort((a,b)=>(a.severity===b.severity?0:a.severity==='high'?-1:1) || (b.end-b.start)-(a.end-a.start) || a.start-b.start);
      const selected=[];
      for(const item of candidates) {
        if(selected.some(x=>x.start<item.end&&item.start<x.end)) continue;
        selected.push(item);
      }
      findings.push(...selected.sort((a,b)=>a.start-b.start));
    }
    if(findings.length>MAX_FINDINGS) partial=true;
    if(partial&&findings.length>MAX_FINDINGS){const high=findings.filter(f=>f.severity==='high'),medium=findings.filter(f=>f.severity!=='high');const kept=new Set([...high,...medium].slice(0,MAX_FINDINGS));return {findings:findings.filter(f=>kept.has(f)),partial};}
    return {findings,partial};
  }
  function blocks(result,settings={}) { return result.findings.some(f=>f.severity==='high'||settings.mode==='strict'); }
  const api={scan,blocks,literals,MAX_TEXT,MAX_FINDINGS};
  if(typeof module!=='undefined'&&module.exports) module.exports=api; else root.PGDetector=api;
})(globalThis);
