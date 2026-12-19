# Frontend Design System & Architecture Spec (As-Built)

> **Target**: `src/Anachronicle.Dashboard` (Blazor InteractiveServer, .NET 10)  
> **Future View Snippets**: `docs/designs/mockups/`

## 1. Visual Identity & Color Tokens

High-density **Dark Operations / Monitoring** theme using Tailwind CSS Slate + semantic accents:

| Role | Tailwind Token | Hex | Usage |
|---|---|---|---|
| **Global Canvas** | `bg-slate-950` | `#020617` | Page background (`body`, recessed panels) |
| **Cards & Surfaces** | `bg-slate-900` | `#0f172a` | Task cards, header, detail modal |
| **Borders** | `border-slate-800` / `hover:border-cyan-700/70` | `#1e293b` | Card frames, dividers, interactive hover |
| **Primary Text** | `text-slate-100` | `#f8fafc` | Headings, task titles, key counters |
| **Secondary Text** | `text-slate-400` | `#94a3b8` | Subtitles, metadata, timestamps |
| **Muted Text** | `text-slate-500` | `#64748b` | Empty states, labels, footers |

### Semantic Accents
- **Cyan (`text-cyan-400`, `bg-cyan-950/60`, `border-cyan-800`)**: Active workflow (`Open`, `InProgress`), `WRK-n` IDs, `LIVE` SignalR badge, progress bars.
- **Emerald (`text-emerald-400`, `bg-emerald-950/50`)**: `Completed` status, healthy API/PostgreSQL indicator, future Deliverables library.
- **Amber (`text-amber-300`, `bg-amber-950/40`)**: `Paused` status, `Analysis` task type, `RECONNEXION` badge.
- **Rose (`text-rose-400`, `bg-rose-950/50`)**: `Blocked` status, API disconnected indicator, error banners.
- **Indigo (`text-indigo-300`, `bg-indigo-950/60`)**: `Development` task type.

## 2. Typography

Loaded in `Components/App.razor`:
- **UI Sans**: `Plus Jakarta Sans` (`400`, `500`, `600`, `700`, `800`) — navigation, titles, body copy.
- **Monospace**: `JetBrains Mono` (`400`, `500`, `700`) — work item IDs (`WRK-n`), note IDs (`[#id]`), status badges, timestamps, code blocks.

## 3. Current Component Architecture (As-Built)

```text
src/Anachronicle.Dashboard/
├── Components/
│   ├── Common/
│   │   ├── ProgressBar.razor          # Todo completion progress bar (0–100%)
│   │   ├── PulseIndicator.razor       # Animated status dot
│   │   ├── RealtimeStatusBadge.razor  # LIVE / RECONNEXION / CONNEXION / OFFLINE
│   │   └── StatusBadge.razor          # Task Type (Development/Analysis/General) & Status pill
│   ├── Layout/
│   │   └── MainLayout.razor           # Sticky header, SignalR badge, API/PostgreSQL health
│   ├── Pages/
│   │   └── Home.razor                      # Active/All work items board, counters, detail modal host
│   └── WorkItems/
│       ├── WorkItemCard.razor              # Work item summary card with progress & checklist
│       ├── WorkItemDetailModal.razor(.cs)  # Full context (Markdown), todos, notes host, links
│       ├── WorkItemNotesPanel.razor        # Paginated activity journal notes panel
│       └── TodoChecklistView.razor         # Read-only checklist display
├── Services/
│   ├── IMarkdownRenderer.cs                # Markdown sanitization contract
│   ├── MarkdownRenderer.cs                 # Markdig with DisableHtml() + safe URL scheme filter
│   └── WorkItemRealtimeHostedService.cs    # Thin IHostedService adapter for IWorkItemRealtimeClient
├── wwwroot/
│   └── app.css                             # `.markdown-prose` styling rules
```

### Security & Dependencies
- **Markdown**: Rendered via `Markdig` with `.DisableHtml()` and strict `http`/`https`/`mailto` URL allowlisting in `MarkdownRenderer.cs` (no `HtmlSanitizer` package needed).
- **CSS**: Currently loaded via Tailwind CDN in `App.razor`; planned migration to Tailwind Standalone CLI (`TS-08`).

## 4. Vision & Future Views (`docs/designs/mockups/`)

Unimplemented future views are kept as small, standalone HTML layout references (no mock JS):
- `docs/designs/mockups/deliverables.html` — Future Artifacts / Deliverables library (master-detail Markdown reader).
- `docs/designs/mockups/daily-standup.html` — Future Daily Standup summary view (`US-05`).
- Planned UI improvements: `WorkItemBoardStore` & SignalR resilience (`TS-04`), autonomous `WorkItemDetailModal` & `<LocalTime>` (`TS-08`), interactive human fallback (`US-04`), and context revision diff timeline (`US-06`).
