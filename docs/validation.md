# What was tested

- 67 detector cases with made-up text (44 in v1.1.0, 23 added since), 15 adapter checks, plus settings and manifest tests. Run `npm test`.
- Gmail, live on v1.1.0, sending only to myself: Send click and Ctrl+Enter were blocked, corrected drafts sent, "Send anyway" worked.
- WhatsApp Web, live on v1.1.0, self-chat only: Send click and Enter were blocked, corrected text sent, "Send anyway" worked.
- An earlier live test let messages through. On WhatsApp the check was switched off in that browser profile. You have to turn it on for each site.

**Not tested:** Gmail inline replies, scheduled sends, WhatsApp media, screen readers, upgrades from older versions.

**Known limits:** it needs an English-language compose window. If it can't identify the compose box, it lets the message go.

