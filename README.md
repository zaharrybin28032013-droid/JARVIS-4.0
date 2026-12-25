# JARVIS 4.0

JARVIS 4.0 is a cross-device personal assistant. **Development priority: Windows desktop first; Android companion second.**

## Windows-first MVP
- Explicit start/stop voice session and multi-turn free conversation.
- Configurable wake phrase ("Привет, Джарвис") while the app is running.
- Natural spoken sign-off returns the assistant to standby.
- Hybrid AI router: local model when available, cloud backend for complex tasks.
- Local persistent memory and research notes.
- User-approved Windows app launching and basic system actions.
- Optional launch at sign-in, controlled by the user.

## Android companion
Planned after the Windows MVP, sharing the same API and (with consent) synchronized knowledge.

## Honest platform limits
Wake-word listening requires microphone permission and a visible/tray status. Windows startup is opt-in. Local model performance depends on hardware and model size. Research mode stores sourced notes; it does not silently retrain model weights.

See the Windows implementation and architecture documents.
