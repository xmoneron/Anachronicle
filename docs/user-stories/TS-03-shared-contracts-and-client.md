# TS-03: WorkItem Domain Rename, Shared Contracts & Typed Client Library

- **Status**: `Completed`
- **Priority**: High
- **Type**: Technical Story (Architecture / Mutualization)
- **Target Component**: `Anachronicle.Contracts` (new), `Anachronicle.Client` (new), `Anachronicle.Api`, `Anachronicle.Dashboard`, `skills/anachronicle-mcp`

---

## 1. Context & Rationale

Anachronicle follows an API-first architecture where `Anachronicle.Api` can operate standalone and serve multiple independent clients (Blazor Dashboard, future CLI, or other frontends). Currently, `Anachronicle.Dashboard` duplicates API DTOs as ViewModels, compares status/type enums as raw strings, and embeds HTTP/SignalR client logic directly inside the Dashboard project.

In addition, naming the core domain entity `Task` / `TaskRecord` causes recurring C# naming collisions with `System.Threading.Tasks.Task` and `System.Threading.Tasks.TaskStatus` (globally imported via `ImplicitUsings`). Renaming the domain concept to **`WorkItem`** (`WRK-{Id}`) before freezing shared contracts and client APIs eliminates all .NET naming collisions while remaining universally intuitive to both developers and LLMs.

Extracting shared contracts and a reusable .NET client library eliminates DTO duplication, enables a strongly-typed SignalR hub (`Hub<IWorkItemsClient>`), and lays the foundation for TS-04 (real-time resilience) and US-04 (REST write endpoints & interactive clients).

---

## 2. Design Decisions (Agreed)

- **Domain-wide rename `Task` → `WorkItem`**:
  - Core entity `WorkItem` (`WRK-{Id}`), `WorkItemStatus`, `WorkItemType`, `WorkItemNote`, and `WorkItemIdParser` (`WRK-1`, `wrk-1`, `WRK1`, `#1`, `1`). `TodoItem` keeps its name.
  - REST route `/api/work-items` (`WorkItemsController`), SignalR hub `/hubs/work-items` (`WorkItemsHub`), and MCP tools `work_item_*` (`WorkItemTools`).
  - Squash the 3 existing dev EF Core migrations into a single clean `InitialCreate` migration (`WorkItems`, `TodoItems`, `WorkItemNotes`).
- **Two-project split**:
  - `src/Anachronicle.Contracts`: pure data contracts (DTOs, enums, `TodoProgress`, `IWorkItemsClient`) with zero HTTP or SignalR client dependencies.
  - `src/Anachronicle.Client`: typed HTTP clients (`IWorkItemClient`, `IApiHealthClient`), generic `ApiResult<T>`, and opt-in SignalR client (`IWorkItemRealtimeClient` / `WorkItemRealtimeClient`).
- **Typed enums on the wire**: Expose `WorkItemStatus` and `WorkItemType` in `Anachronicle.Contracts` serialized as JSON strings via `[JsonConverter(typeof(JsonStringEnumConverter))]` (e.g. `"InProgress"`, `"Development"`).
- **Strict Domain/Contracts decoupling**: Keep distinct `WorkItemStatus` and `WorkItemType` enums in `Anachronicle.Api.Domain.Entities`, mapped explicitly to/from Contracts via extension methods (`WorkItemContractMapper`).
- **Generic `ApiResult<T>`**: Replace ad-hoc `*FetchResult` records and `ApiHealthViewModel` with a single generic `ApiResult<T>` in `Anachronicle.Client` (ready for future US-04 write operations).
- **Opt-in SignalR & host-agnostic client**: Register HTTP (`AddAnachronicleClient`) and SignalR (`AddAnachronicleRealtimeClient`) separately in `Anachronicle.Client` so lightweight/one-shot clients (e.g., a CLI) never open a WebSocket. `WorkItemRealtimeClient` does not implement `IHostedService`; `Anachronicle.Dashboard` wraps it in a thin `WorkItemRealtimeHostedService` adapter.
- **Scope boundary with TS-04**: TS-03 is a structural rename + extraction + `Hub<IWorkItemsClient>` typing; reconnection/resync behavior changes stay in `TS-04`.
- **Pure DTOs + progress extension**: Keep contract DTOs free of UI logic and compute todo progress (`TodoProgress(CompletedCount, TotalCount, Percentage)`) via `TodoProgressExtensions.GetProgress(...)` in `Anachronicle.Contracts`, removing duplication between `WorkItemCard` and `WorkItemDetailModal`.

---

## 3. Scope & Acceptance Criteria

- [x] **AC-1 (`Anachronicle.Contracts`)**: Create `src/Anachronicle.Contracts` with shared REST/SignalR DTOs (`WorkItemDto`, `WorkItemDetailDto`, `WorkItemReferenceDto`, `TodoItemDto`, `WorkItemNoteDto`, `WorkItemNotesDto`, `HealthStatusDto`), string-serialized `WorkItemStatus` / `WorkItemType` enums, `TodoProgress` extension, and `IWorkItemsClient` (`WorkItemCreated`, `WorkItemUpdated`).
- [x] **AC-2 (API Rename, Persistence & Typed Hub)**: Rename Domain/Application/REST/MCP/SignalR from `Task` to `WorkItem` (`WRK-`, `/api/work-items`, `/hubs/work-items`, `work_item_*` MCP tools), squash EF Core migrations into a clean `InitialCreate`, map Domain enums to Contracts via extension methods, and switch `WorkItemsHub` to `Hub<IWorkItemsClient>` (no hardcoded SignalR method names).
- [x] **AC-3 (`Anachronicle.Client`)**: Create `src/Anachronicle.Client` containing `ApiResult<T>`, typed HTTP clients (`IWorkItemClient`, `IApiHealthClient`), opt-in `WorkItemRealtimeClient` (without `IHostedService`), and separate DI registration extensions for HTTP and SignalR.
- [x] **AC-4 (Dashboard Migration)**: Update `Anachronicle.Dashboard` to consume `Anachronicle.Contracts` and `Anachronicle.Client`, add the thin `WorkItemRealtimeHostedService` adapter, remove duplicated ViewModels/services, replace string status/type comparisons with typed enums, and use `GetProgress()`.
- [x] **AC-5 (Solution, Docker & Skills)**: Register the new projects in `Anachronicle.sln`, update `docker/Dockerfile.api` and `docker/Dockerfile.dashboard`, and align `skills/anachronicle-mcp/` and `.agents/skills/anachronicle-mcp/` with `work_item_*` tools and `WRK-` IDs.
- [x] **AC-6 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly with no behavioral regression.
