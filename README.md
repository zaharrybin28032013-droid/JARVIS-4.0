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

## Design & Engineering Studio
Planned creative and engineering workspace:
- Generate concept images and visual references from text prompts.
- Create parametric 3D concepts and editable geometry for parts and assemblies.
- Produce dimensioned technical drawings, sections, exploded views, and bills of materials.
- Export suitable deliverables such as STL, OBJ, STEP, and drawing formats when supported by the selected CAD pipeline.
- Iterate by voice or text; preserve dimensions, units, revisions, and design assumptions.
- MARK 42 is a concept-design use case. Generated designs must be reviewed and validated before any real-world manufacture or load-bearing use.

This module is planned, not yet implemented. Complex CAD requires integration with a geometry/CAD engine; an image alone is not an editable or validated 3D model.

## Android companion
Planned after the Windows MVP, sharing the same API and (with consent) synchronized knowledge.

## Honest platform limits
Wake-word listening requires microphone permission and a visible/tray status. Windows startup is opt-in. Local model performance depends on hardware and model size. Research mode stores sourced notes; it does not silently retrain model weights. No feature is considered complete until its build and behavior are tested.

See the Windows implementation and architecture documents.
