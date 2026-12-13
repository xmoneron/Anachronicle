# TS-03: Shared Contracts & Typed Client Library

- **Status**: `Draft`
- **Priority**: High
- **Type**: Technical Story (Architecture / Mutualization)
- **Target Component**: `Anachronicle.Contracts` (new), `Anachronicle.Client` (new), `Anachronicle.Api`, `Anachronicle.Dashboard`

---

## 1. Context & Rationale

Anachronicle follows an API-first architecture where `Anachronicle.Api` can operate standalone and serve multiple independent clients (Blazor Dashboard, future CLI, or other frontends). Currently, `Anachronicle.Dashboard` duplicates API DTOs as ViewModels, compares status/type enums as raw strings, and embeds HTTP/SignalR client logic directly inside the Dashboard project.

Extracting shared contracts and a reusable .NET client library eliminates DTO duplication, enables a strongly-typed SignalR hub (`Hub<ITasksClient>`), and lays the foundation for TS-04 (real-time resilience) and US-04 (REST write endpoints & interactive clients).

---

## 2. Design Decisions (Agreed)

- **Two-project split**:
  - `src/Anachronicle.Contracts`: pure data contracts (DTOs, enums, `ITasksClient`) with zero HTTP or SignalR client dependencies.
  - `src/Anachronicle.Client`: typed HTTP client (`AnachronicleApiClient` / `ITaskClient`, `IApiHealthClient`), generic `ApiResult<T>`, and opt-in SignalR client (`TaskRealtimeClient`).
- **Typed enums on the wire**: Expose status and type enums in `Anachronicle.Contracts` serialized as JSON strings via `[JsonConverter(typeof(JsonStringEnumConverter))]` (wire JSON stays identical, e.g. `"InProgress"`, `"Development"`).
- **Strict Domain/Contracts decoupling**: Keep distinct `TaskRecordStatus` and `TaskRecordType` enums in `Anachronicle.Api.Domain`, mapped explicitly to/from Contracts via extension methods.
- **Generic `ApiResult<T>`**: Replace the 3 ad-hoc `*FetchResult` records (`TasksFetchResult`, `TaskDetailFetchResult`, `TaskNotesFetchResult`) with a single generic `ApiResult<T>` in `Anachronicle.Client` (ready for future US-04 write operations).
- **Opt-in SignalR & host-agnostic client**: Register HTTP and SignalR separately in `Anachronicle.Client` so lightweight/one-shot clients (e.g., a CLI) never open a WebSocket. `TaskRealtimeClient` does not implement `IHostedService`; `Anachronicle.Dashboard` wraps it in a thin `IHostedService` adapter.
- **Scope boundary with TS-04**: TS-03 is a pure structural extraction + `Hub<ITasksClient>` typing; reconnection/resync behavior changes stay in `TS-04`.
- **Pure DTOs + progress extension**: Keep contract DTOs free of UI logic and compute todo progress (`CompletedCount`, `TotalCount`, `Percentage`) via an extension method, removing duplication between `TaskCard` and `TaskDetailModal`.

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (`Anachronicle.Contracts`)**: Create `src/Anachronicle.Contracts` with shared REST/SignalR DTOs (`TaskDto`, `TaskDetailDto`, `TaskReferenceDto`, `TodoItemDto`, `TaskNoteDto`, `TaskNotesDto`, `HealthStatusDto`), string-serialized status/type enums, and `ITasksClient` (`TaskCreated`, `TaskUpdated`).
- [ ] **AC-2 (API Alignment & Typed Hub)**: Map `Anachronicle.Api` Domain enums to Contracts enums via extension methods, switch `TasksHub` to `Hub<ITasksClient>`, and remove hardcoded SignalR method names (`"TaskCreated"`, `"TaskUpdated"`).
- [ ] **AC-3 (`Anachronicle.Client`)**: Create `src/Anachronicle.Client` containing `ApiResult<T>`, typed HTTP services (tasks + health), opt-in `TaskRealtimeClient` (without `IHostedService`), and separate DI registration extensions for HTTP and SignalR.
- [ ] **AC-4 (Dashboard Migration)**: Update `Anachronicle.Dashboard` to consume `Anachronicle.Contracts` and `Anachronicle.Client`, add the thin `IHostedService` adapter for SignalR, remove duplicated ViewModels, replace string status/type comparisons with typed enums, and extract the todo progress extension method.
- [ ] **AC-5 (Solution & Docker)**: Register the new projects in `Anachronicle.sln` and update `docker/Dockerfile.api` and `docker/Dockerfile.dashboard`.
- [ ] **AC-6 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly with no behavioral regression.
