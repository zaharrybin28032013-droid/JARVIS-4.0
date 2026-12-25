# JARVIS 4.0 — Architecture

## Platform order
Windows desktop is the primary implementation and validation platform. Android follows after the Windows MVP. Shared memory sync is opt-in.

## Core modules
- Desktop shell and tray lifecycle.
- Voice session manager with explicit permission, mute, and listening indicator.
- Speech recognition and text-to-speech adapters.
- Wake phrase detector.
- Hybrid AI router and local model adapter.
- Protected cloud backend adapter.
- Local-first memory and research notebook.
- Allowlisted operating-system action service.

## Hybrid routing
Use local inference for offline/private tasks when a compatible model is installed. Use cloud inference for complex tasks only when online and enabled. Never embed provider API keys in desktop or Android binaries.

## Memory and research
Persist user-approved notes, summaries, source URLs, and retrieval metadata. Distinguish sourced facts from inference. Research mode does not silently retrain model weights. Provide inspection, export, and deletion.

## Voice session
STANDBY -> ACTIVATING -> LISTENING -> THINKING -> SPEAKING -> LISTENING.
A spoken farewell such as “Всё, Джарвис, до завтра” returns to standby. The user can mute or stop the microphone at any time.

## Windows constraints
Microphone access requires user permission and a visible listening state. Launch at sign-in is optional and user-controlled. Wake phrase detection runs only while the app is running and permitted. Consequential system actions require confirmation.

## Android follow-up
Android uses a separate client with OS-compliant foreground microphone service and explicit permissions.
