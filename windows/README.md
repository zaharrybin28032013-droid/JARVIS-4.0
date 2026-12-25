# JARVIS 4.0 — Windows-first implementation

## Product goal
A Windows desktop assistant with a tray-ready shell, multi-turn voice sessions, hybrid local/cloud intelligence, persistent memory, and a later Android companion.

## MVP milestones
1. Desktop shell, status, settings, and explicit start/stop controls.
2. Microphone permission, speech-to-text, text-to-speech, continuous turns, and spoken sign-off.
3. Configurable wake phrase while the app is running, with visible listening state and mute.
4. Hybrid router: local model for offline/private tasks; protected cloud backend for complex tasks.
5. Local searchable memory and conversation summaries.
6. Research mode that saves summaries with source URLs and dates.
7. Allowlisted Windows app launching; confirmation for consequential actions.
8. Android companion after Windows MVP.

## Stack
- C# / .NET 8 WPF desktop app.
- SQLite local memory.
- Separate local-model adapter process.
- HTTPS backend for cloud credentials and optional cross-device sync.

## Privacy
- Explicit microphone permission and visible listening indicator.
- No hidden recording; no audio retention by default.
- Cloud routing disclosed and configurable.
- API secrets remain on the backend.
- Local memory can be inspected, exported, and deleted.

The first milestone is a buildable Windows shell. Voice, wake phrase, model routing, research, and sync must be implemented and tested as separate milestones. Do not claim unimplemented features are working.
