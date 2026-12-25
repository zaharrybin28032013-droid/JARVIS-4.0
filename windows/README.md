# JARVIS 4.0 — Windows-first implementation

Windows is the first target. The current project is a WPF desktop shell only; voice capture, wake-word detection, model inference, research, and memory sync are not yet implemented.

## Build
Install the .NET 8 SDK on Windows, open a terminal in this folder, and run:
dotnet build Jarvis.Windows.csproj

## Milestones
1. Desktop shell and status.
2. Multi-turn voice session with visible microphone status and mute.
3. Wake phrase while running.
4. Local/cloud hybrid AI router using a protected backend.
5. Local memory and sourced research notebook.
6. Confirmed, allowlisted Windows actions.
7. Android companion and opt-in encrypted sync.

Never embed provider API keys in the desktop application. No background audio recording without clear user permission and indication.
