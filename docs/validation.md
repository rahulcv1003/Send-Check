# Validation — v1.1.0 candidate

Baseline: local 6780f94; reviewed GitHub master 24d8103 (README-only difference). Existing test script reported 24/24 under permissive assertions. New tests assert exact findings, confidence, fields and offsets.

## Scope

44 synthetic detector cases, 15 adapter assertions, settings, permit-state and manifest tests. The demo uses the same detector and review UI; it does not reproduce live Gmail or WhatsApp DOM behavior. Controlled live QA used fictional drafts sent only to the signed-in user or WhatsApp self-chat.

## Live platform checklist

| Platform | Scenario | Status |
|---|---|---|
| Gmail | compose, replies, multiple drafts, subject, click, shortcut, schedule, retry | Passed: compose click, subject/body findings, exact subject selection, corrected click send, Ctrl+Enter block and explicit shortcut retry. Other paths unverified. |
| WhatsApp Web | text composer, Enter, Shift+Enter, emoji, quotes, search, retry | Passed: text composer click, Enter block, corrected Enter send, explicit Enter retry. Find focused the composer; exact rich-text selection not confirmed. Other paths unverified. |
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
- Browser automation attempted using isolated headless Chrome; its debugging endpoint refused the connection. This initial headless attempt did not establish real-site verification. Subsequent live Chrome QA is documented below. Upgrade, screen-reader, broader coverage and video evidence remain outstanding.
- Independent-style review of implementation: prioritize high-confidence overlaps over medium custom rules, expire/consume permits, invalidate on composer mutation and interaction outside the original action, refuse ambiguous contexts. No unrelated repo or portfolio changes.

## Live QA follow-up - December 22, 2026

- Gmail and WhatsApp Web both exposed the expected compose roots, editors and Send controls. Gmail uses bidi control marks in the shortcut label; adapter normalization was added and regression tested.
- Both authorized click tests sent without a warning. The installation, site-access and settings state in the exact browser profiles could not be independently confirmed. Do not infer the cause or claim live protection.
- A follow-up change registers interception earlier, at window capture and document_start, and adds a generic unmatched-intent diagnostic without retaining message content. This change requires an extension reload and fresh page loads before retesting.
- At this stage the release gate was open. The standalone interactive demo is a simulation, not evidence that browser interception works.

## Enabled-profile live retest - December 22, 2026

- Earlier tests sent without warnings. A user-provided popup screenshot confirmed WhatsApp protection was paused in its separate Chrome profile. Both sites require explicit per-profile opt-in; earlier Gmail settings were not independently observed. After enabling, the following scenarios passed on live sites.
- WhatsApp Web: Send click blocked a draft containing [NAME]; Find returned focus to composer (exact selection not confirmed), corrected text sent with Enter, Enter blocked [LINK], Send anyway followed by same keyboard action within the review window sent the unchanged fictional draft.
- Gmail: Send click blocked subject [NAME] and body [LINK], Find selected exactly [NAME] in Subject, corrected click sent and appeared in inbox, Ctrl+Enter blocked [LINK], Send anyway followed by Ctrl+Enter sent unchanged draft and appeared in inbox.
- Actual warning dialogs visually confirmed in both sites. No other recipients were contacted. No private screenshots are included in the repository.
- Standalone Pages demo was separately verified: 3 high-confidence findings, exact selection, clean simulated send, Balanced reminder, Strict blocking, and simulated explicit retry.
- Candidate scope: narrow opt-in text composers only. Not a guarantee of all send routes; wider scenarios, install/upgrade matrix, screen-reader checks and video still pending.

## Product film and portfolio presentation - December 22, 2026

- The 44-second product film is published on GitHub Pages, with a neural English voiceover, original music and on-screen captions. It illustrates fictional drafts; it does not show or disclose actual personal messages.
- Video validation decoded 1,320 frames at 1280 × 720 / 30 fps and confirmed a full audio track with no clipping. Browser playback was verified on the published page.
- This product film is explanatory evidence, not an additional live-platform test. No broader compatibility claims follow from it.
- The product case-study page describes the verified scope, alternatives, trade-offs and proposed user-validation plan. Rebuilding the site and rerunning the extension regression suite passed.

## Revised film

The revised edit uses captured browser demo states: two findings, the actual review dialog and a clean simulated send. The script is a shorter conversational narration using the Kokoro Fable voice. No live messages or personal data are shown.

## Music-led launch film

The initial 56-second cut was an animated reconstruction using fictional messages, with a 112 BPM original instrumental score and no speech. It illustrates the actual review and user correction flow; simulated sends are explicitly indicated. The decoded MP4 contains 1,671 frames at 1920 x 1080 / 30 fps, with a complete audio stream (peak 18,139 out of 32,767; no clipping). The standalone demo build and extension regression suite passed again.

## Narrated launch film - December 23, 2026

The 55.7-second cut retains the same animation and original soundtrack, with seven conversational Kokoro Bella voice cues aligned to the illustrated interaction and optional English captions. The score is smoothly attenuated during speech; the narration is not a human recording. The encoder target increased from 0.9 to 1.8 Mbps. The new MP4 is 9,731,056 bytes and decodes all 1,671 video frames at 1920 x 1080 / 30 fps. The complete decoded audio has a peak of 25,843 out of 32,767 and RMS of 4,114. No clipping was detected. A comparison against the exact uncompressed rendered frames at 11 times found mean luminance RMSE decreased from 2.599 to 1.641, with six frames improved, four unchanged and one slightly worse. This is a sampled fidelity check, not a perceptual quality guarantee. The detector regression suite and standalone demo build passed; product scope and live-platform verification are unchanged.
## Soundtrack-only revision - December 23, 2026

V5 replaces only the original music with an excerpt of Funky Chunk (Kevin MacLeod, CC BY 4.0), faded and ducked under the same aligned narration. H.264 sample SHA-256 is identical before and after remux (37CB48489F347E7E88E47B75E1A57CD94B5B35BE0444C61C60FA1068753B06DD). The updated 9,730,515-byte MP4 decodes all 1,671 original video frames at 1920 x 1080 / 30 fps, with full 48 kHz stereo audio, peak 25,918/32,767 and RMS 3,832; no digital clipping detected. Narration timing and captions remain unchanged. This is a technical validation, not a subjective listening assessment.