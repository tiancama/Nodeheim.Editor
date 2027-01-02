# Nodeheim.Editor

## Architecture
- Direct references, at most:
  - `Editor.Domain`: `Nodeheim.Domain`
  - `Editor.Persistence`: `Editor.Domain`, `Nodeheim.Persistence.Abstractions`
  - `Editor.Presentation`: `Editor.Domain`, `Nodeheim.Persistence`
  - `Editor.Desktop`: everything; the only project that knows Avalonia
- Where code belongs: makes sense without a screen → Domain; survives a change of UI framework → Presentation; otherwise → Desktop.
- The editor edits the engine's graph; it does not keep its own.
- Every state has one owner that changes it; everything else mirrors it.
- The selection belongs to the presentation and is not saved.

## Code
- Member order: StyleCop SA1201 to SA1204.
- Use the terms in `docs/GLOSSARY.md`.
- Change `docs/adr/` only when the task says so.
