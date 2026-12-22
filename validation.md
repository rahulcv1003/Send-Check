# Validation — v1.1.0 candidate

Baseline: local 6780f94; reviewed GitHub master 24d8103 (README-only difference). Existing test script reported 24/24 under permissive assertions. New tests assert exact findings, confidence, fields and offsets.

## Scope

Synthetic detector, settings, permit-state and manifest tests. The demo uses the same detector and review UI; it deliberately does not simulate live Gmail or WhatsApp DOM behavior. Two explicitly authorized, fictional self-addressed sends were attempted after the initial synthetic tests. Both proceeded without a warning.

## Live platform checklist

| Platform | Scenario | Status |
|---|---|---|
| Gmail | compose, replies, multiple drafts, subject, click, shortcut, schedule, retry | Failed: click sent a fictional draft containing [NAME] and [LINK]; other paths unverified |
| WhatsApp Web | text composer, Enter, Shift+Enter, emoji, quotes, search, retry | Failed: click sent a fictional self-chat draft containing [NAME]; other paths unverified |
| Zoho / generic | broad scanning/interception | Disabled |

## Known limitations

- A unique visible English-labelled composer is required; unknown or ambiguous contexts fail open.
- Gmail inline replies not supported; WhatsApp media and scheduled sends not covered.
- A review permit expires after 15 seconds and is consumed on the next evaluated send. Edits, focus outside the composer, navigation/visibility changes and settings updates invalidate it.
- Exact rich-text selection only when rendered offsets match the text-node mapping; otherwise field focus.
- Input cap 50,000 UTF-16 units per field, finding cap 200; partial status is explicit.
- Rule corpus is synthetic, not a measure of production or user accuracy.
- No production user metrics, no actual attachment/link metadata checks, no guarantee against every unfinished draft.

## Reproduce

Run `npm test`, `npm run benchmark`, `npm run build:demo` and `npm run package`. Validate the unpacked extension in an authorized test Chrome profile, then use controlled fictional drafts before making platform support claims.

## Local execution evidence — December 22, 2026

- Node v24.11.1 / Windows / Intel Core i5-1334U. Detector and review tests, adapter doubles, manifest/syntax validation, demo build and ZIP packaging run locally.
- First benchmark (100 timed scans per size, 10 warmups): 2,000 characters p95 0.21 ms; 20,000 p95 4.26 ms; 50,000 p95 6.91 ms. Synthetic repeated text; excludes UI and browser overhead.
- Browser automation attempted using isolated headless Chrome; its debugging endpoint refused the connection. No live screenshots, video, packaged-browser E2E, install/upgrade verification, screen-reader check or real site send verification was established. These remain explicit release gates.
- Independent-style review of implementation: prioritize high-confidence overlaps over medium custom rules, expire/consume permits, invalidate on composer mutation and interaction outside the original action, refuse ambiguous contexts. No unrelated repo or portfolio changes.

## Live QA follow-up - December 22, 2026

- Gmail and WhatsApp Web both exposed the expected compose roots, editors and Send controls. Gmail uses bidi control marks in the shortcut label; adapter normalization was added and regression tested.
- Both authorized click tests sent without a warning. The installation, site-access and settings state in the exact browser profiles could not be independently confirmed. Do not infer the cause or claim live protection.
- A follow-up change registers interception earlier, at window capture and document_start, and adds a generic unmatched-intent diagnostic without retaining message content. This change requires an extension reload and fresh page loads before retesting.
- Release gate remains open. The local interactive demo is a simulation, not evidence that browser interception works.
