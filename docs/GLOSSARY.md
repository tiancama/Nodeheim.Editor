# Ubiquitous Language

Editor-owned terms. Engine terms: [engine documentation](https://github.com/tiancama/Nodeheim/blob/v0.5.0/docs/package/README.md); do not redefine.

## Rules
- Never alone: "agent" (coding agent, AI agent; world agent, `Agent` in code), "position", "reference", "type".
- "node" alone = graph node (engine `Node`). Otherwise qualify: surface node, node view model.
- MVVM: model terms have no suffix; `XViewModel` represents X, `XView` shows it.
- Reserved, do not use: "world".
- Avoid: "edge" (→ connection), "entry" (→ surface node), "entity", "request" and "selection gesture" (→ intent).

## Roles
- domain: `Editor.Domain`; always the editor's domain.
- section mapper: `Editor.Persistence`; implements the engine's section mapper interface for editor sections.
- presentation: `Editor.Presentation`; UI-framework-free view models and interaction logic.
- composition root: `Editor.Desktop`; wires all parts, hosts the views.

## Terms
- surface: the plane nodes are placed on. Holds one surface node per node ID: center ([ADR-0001](adr/0001-a-nodes-position-is-its-center.md), surface position) and optional radius overriding the default. A surface position belongs to the editor; it is not a position in the world.
- canvas: view element showing the surface; views and README only.
- connection: displays the link between two nodes; no state besides its endpoints, no direction.
- selection: the selected nodes; a connection counts as selected when both endpoints are.
- intent: input forwarded to the interaction controller; a gesture (pointer-based, meaning depends on interaction state) or a command (discrete action).
- exclusive / toggle: press without / with Ctrl; replaces / toggles the selection. grab: press on a node or connection; may start a drag.
- section `editor.surface`: belongs to the owner `editor` and stores the surface.
