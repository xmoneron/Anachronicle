# TS-08: Dashboard Component Decoupling, Local Time & Asset Pipeline

- **Status**: `Draft`
- **Priority**: Low
- **Type**: Technical Story (Frontend Quality / UX)
- **Target Component**: `Anachronicle.Dashboard`
- **Depends On**: `TS-03`, `TS-04`

---

## 1. Context & Rationale

Even after extracting `Anachronicle.Client` (TS-03) and `TaskBoardStore` (TS-04), several frontend ergonomics and readability improvements remain ahead of US-04:
- `Home.razor` still owns all detail modal state (11 fields, CTS, version counters, paginated notes) and summary counter markup.
- Timestamps are formatted directly in UTC (`CreatedAtUtc.ToString(...)`), displaying 1–2 hours behind local time in both local dev and Docker.
- Markdown is re-parsed on every render cycle inside `TaskDetailModal`, and `MarkdownViewer.razor` is not yet extracted.
- `TodoChecklistView` re-sorts todos even though the API already returns them ordered.
- Tailwind CSS is loaded via the runtime CDN (`cdn.tailwindcss.com`), which is not recommended for production and requires network access.

---

## 2. Design Decisions (Agreed)

- **Lean `Home.razor` (~60 lines)**: Make `TaskDetailModal` autonomous (accepts `TaskId`, owns its own detail/notes loading, silent refresh, and pagination) and extract `TaskSummaryCounters.razor` so `Home.razor` is pure page composition.
- **Browser-detected local time (`<LocalTime>`)**: Add a Scoped `BrowserTimeZoneService` that queries `Intl.DateTimeFormat().resolvedOptions().timeZone` once per Blazor circuit via JS Interop (with UTC fallback before hydration) and a reusable `<LocalTime Value="..." Format="..." />` component used across `TaskCard` and `TaskDetailModal`.
- **Memoized `MarkdownViewer.razor`**: Extract `MarkdownViewer.razor` (housing `MarkdownProseClasses`) and cache/memoize rendered HTML when input Markdown is unchanged, avoiding redundant Markdig parsing on SignalR re-renders; remove redundant client-side sorting in `TodoChecklistView`.
- **Tailwind Standalone CLI**: Replace `cdn.tailwindcss.com` in `App.razor` with a compiled static `wwwroot/css/app.css` generated via Tailwind Standalone CLI (zero Node.js dependency, instant offline rendering).

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (Autonomous `TaskDetailModal` & `TaskSummaryCounters`)**: Move task detail & paginated notes state/fetching from `Home.razor` into `TaskDetailModal.razor` driven by a `TaskId` parameter, and extract `TaskSummaryCounters.razor`.
- [ ] **AC-2 (Browser Local Time)**: Implement Scoped `BrowserTimeZoneService` (single JS Interop lookup per circuit) and `<LocalTime>` component, replacing raw UTC `.ToString(...)` formatting in `TaskCard` and `TaskDetailModal`.
- [ ] **AC-3 (`MarkdownViewer` & Cleanup)**: Extract `MarkdownViewer.razor` with memoized HTML rendering on unchanged Markdown, and remove redundant `OrderBy` in `TodoChecklistView`.
- [ ] **AC-4 (Tailwind Standalone CLI)**: Replace the Tailwind CDN script in `App.razor` with compiled static CSS (`wwwroot/css/app.css`) built via Tailwind Standalone CLI and document the build command/target.
- [ ] **AC-5 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
