# Placeholder Guard

Catch unfinished template fields and drafting instructions before sending a message. Placeholder Guard is a lightweight, local-first Chrome Manifest V3 extension. This repository contains the v1.1.0 experimental candidate, not a Chrome Web Store release.

## Product film and case study

[![Watch the 56-second narrated Placeholder Guard product film](https://rahulcv1003.github.io/placeholder-guard/product-demo-cover.png?v=4)](https://rahulcv1003.github.io/placeholder-guard/#film)

**[Explore the product case study](https://rahulcv1003.github.io/placeholder-guard/)** | [Watch or download the video](https://rahulcv1003.github.io/placeholder-guard/product-demo.mp4?v=5) | [Try the interactive check](https://rahulcv1003.github.io/placeholder-guard/#demo)

The standalone page explains the problem, target use cases, product decisions and trade-offs, platform coverage, validation and installation. The 56-second launch film illustrates the review and correction flow with fictional drafts, continuous motion graphics, a licensed funk instrumental and a scene-timed voiceover. Music: [Funky Chunk](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1500054) by Kevin MacLeod (incompetech.com), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), excerpted and mixed under narration. The interactive demo separately runs the actual detector and review UI; the film does not transmit messages.

## Try it

- **[Try the live interactive demo](https://rahulcv1003.github.io/placeholder-guard/)**, or run `npm run build:demo`, then serve `dist/demo` with a local static server or open its index.html. The interactive demonstration uses the actual detector and review dialog on fictional messages; no messages are sent.
- Install from source: open `chrome://extensions`, enable Developer mode, choose **Load unpacked**, and select the repository (or `dist/extension` after packaging). Open the extension popup on Gmail or WhatsApp Web, tick **Enable experimental checks here**, and refresh the page. Repeat separately for every Chrome profile; Paused means no protection.
- In an eligible composer, try `Hi [NAME], please see [LINK].` Review the findings, fix the draft, or explicitly authorize one unchanged native retry.

## What's different

- Structured findings with confidence, field, original character ranges and explanation.
- Balanced mode pauses high-confidence findings; Strict also pauses medium confidence.
- Narrow, compose-scoped interception, exact-draft retry authorization, no automatic sending.
- Local custom literals and exact ignore rules, live preferences, safe accessible review dialog.
- No broad page/iframe scanning, arbitrary HTML rendering, draft storage, telemetry or backend.

## Compatibility

| Platform | Candidate scope | Verification |
|---|---|---|
| Gmail | English compose dialog; subject/body; Send click and Ctrl/Cmd+Enter candidates | Experimental, opt-in; live click, Ctrl+Enter, correction and shortcut retry passed |
| WhatsApp Web | Main text footer; Send click and Enter candidates | Experimental, opt-in; live click, Enter, correction and shortcut retry passed |
| Zoho Mail, other sites | None | Removed broad fallback |
| Scheduled sends, inline replies, media, programmatic actions | None promised | Unverified |

The extension fails open if it cannot identify a unique eligible composer. It cannot guarantee interception of all send paths. Medium reminders may be shown after a native send has proceeded. Quoted/signature exclusion is limited to recognized structures; complex formatted text may focus the field without selecting the exact occurrence.

## Develop and validate

Node.js 24 recommended; no runtime dependencies.

```sh
npm test
npm run benchmark
npm run build:demo
npm run package
```

See [validation](docs/validation.md), [privacy](PRIVACY.md), and [changelog](CHANGELOG.md). The ZIP includes only extension runtime files. Report bugs using fictional drafts, not private messages.

## Repository

- `src/core`: detector, settings, single-use retry state
- `src/content`: adapters, interception, review UI
- `src/options`, `src/popup`: preferences and status
- `tests`: regression and package validation
- `docs`: standalone demo source and evidence
- `scripts`: reproducible demo and package build

The public demo is deployed from the static `gh-pages` branch, independently of runtime releases. Update it from `npm run build:demo`; the CI checks build the demo and extension package.
