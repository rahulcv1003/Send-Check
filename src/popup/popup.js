const $=id=>document.getElementById(id);let site=null,settings=null;const toggle=$('toggle');
async function init(){
  try{const [tab]=await chrome.tabs.query({active:true,currentWindow:true});site=PGSettings.site(tab?.url);settings=await PGSettings.load();
    $('mode').textContent='Mode: '+settings.mode;
    if(!site){$('state').textContent='Unavailable';$('detail').textContent='No eligible site access or unsupported page.';return;}
    $('toggle-row').hidden=false;toggle.checked=settings.sites[site];
    let live=null;try{live=await chrome.tabs.sendMessage(tab.id,{type:'pg-status'});}catch{}
    $('state').textContent=!settings.sites[site]?'Paused':live?'Experimental':'Limited';
    $('detail').textContent=!settings.sites[site]?'Enable to try narrow, unverified send checks.':live?live.status+' · live platform not validated.':'Reload the eligible page and check site access.';
  }catch{$('state').textContent='Unavailable';$('detail').textContent='Could not read settings or page state.';}
}
toggle.onchange=async()=>{toggle.disabled=true;try{const current=await PGSettings.load();await PGSettings.save({...current,sites:{...current.sites,[site]:toggle.checked}});await init();}catch{$('detail').textContent='Could not save preference.';toggle.checked=!!settings?.sites[site];}finally{toggle.disabled=false;}};
$('open-options').onclick=()=>chrome.runtime.openOptionsPage();init();
