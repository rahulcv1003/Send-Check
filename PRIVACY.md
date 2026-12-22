# Privacy

Placeholder Guard processes eligible authored draft fields locally during a recognized send attempt on explicitly enabled experimental sites. It does not transmit drafts, collect analytics, store message history, read attachment contents, or send messages itself.

Preferences (site toggles, confidence mode, custom literals and exceptions) are stored using Chrome local extension storage. On first use, valid legacy custom phrases are copied from Chrome sync storage; original sync data is left unchanged. New preferences are not synchronized. Do not enter credentials, private messages or sensitive identifiers as personal rules.

The only extension API permission is storage. Exact HTTPS host access is requested for Gmail and WhatsApp Web for content-script messaging and status. Scripts run in the top frame; the extension is disabled on both sites by default. Unsupported sites and frames are not scanned. Review snippets and short-lived authorization exist in memory only. The host application's own traffic and storage are outside this extension's control.

The standalone demo runs local detection on text typed into its fictional form; it never sends a message or stores drafts. Links to GitHub are external destinations.

Contact: issues in https://github.com/rahulcv1003/placeholder-guard (use sanitized reproduction steps).
