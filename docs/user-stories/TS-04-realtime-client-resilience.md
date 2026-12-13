# TS-04: Real-Time SignalR Client Resilience & State Synchronization

- **Status**: `Draft`
- **Priority**: High
- **Type**: Technical Story (Reliability / Bugfix)
- **Target Component**: `Anachronicle.Client`, `Anachronicle.Dashboard`
- **Depends On**: `TS-03`

---

## 1. Context & Rationale

The singleton `HubConnection` model in Blazor Server is sound, but several resilience and synchronization gaps remain around the connection lifecycle:
- Events emitted while disconnected are lost and state is not reconciled after reconnection (or after initial API outage).
- `DispatchTaskEventAsync` awaits all subscribers via the SignalR receive loop, so a slow modal HTTP refetch blocks event delivery to other circuits.
- `MainLayout` checks API health only once on initialization, leaving `"API Déconnectée"` permanently displayed even after the API recovers.
- Two overlapping reconnection loops (`WithAutomaticReconnect()` + manual retry in `Closed`) mutate shared state without synchronization, and clicking "Actualiser" does not wake up a sleeping retry delay.
- `ITaskRealtimeService` exposes `StartAsync`, `StopAsync`, and `IAsyncDisposable` to UI components, and `Home.razor` mixes SignalR subscriptions directly with UI rendering.

---

## 2. Design Decisions (Agreed)

- **Single interruptible reconnect loop**: Remove `WithAutomaticReconnect()` in favor of a single thread-safe, interruptible retry loop with capped exponential backoff (`1s → 2s → 5s → 10s → 15s` max) used for both initial startup and mid-session drops. Expose `RequestReconnect()` to cancel the current wait immediately when triggered manually (clicking the `OFFLINE`/`RECONNEXION` badge) or automatically when an HTTP refresh succeeds while SignalR is disconnected.
- **Interface segregation (`ITaskRealtimeFeed` vs. `ITaskRealtimeClient`)**:
  - `ITaskRealtimeFeed`: read-only `State`, `IsConnected`, events, and safe `RequestReconnect()` for UI/store consumers.
  - `ITaskRealtimeClient : ITaskRealtimeFeed, IAsyncDisposable`: adds `StartAsync`/`StopAsync` exclusively for the Dashboard's `IHostedService` adapter (or a future CLI `watch` command).
- **Scoped `TaskBoardStore` (state-manager pattern)**: Introduce a Scoped `TaskBoardStore` per Blazor circuit that is the sole subscriber to `ITaskRealtimeFeed` for board state, owns tasks/loading/filter/error state, enforces the `UpdatedAtUtc` stale-event guard, and notifies Blazor components via `OnStateChanged` (shrinking `Home.razor` and decoupling UI components from SignalR/HTTP).
- **Smart HTTP resync on reconnect**: Trigger an HTTP resync in `TaskBoardStore` when transitioning to `Connected` **only** after a disconnect or an initial load failure — avoiding a redundant double GET on nominal first page load.
- **Non-blocking event dispatch**: Use synchronous `Action<TaskDto>` events on `ITaskRealtimeFeed` (with per-subscriber exception isolation) so slow async work (e.g., modal detail HTTP refetch) runs in the background and never stalls SignalR's receive loop for other circuits.
- **Simple HTTP health polling**: Poll API/PostgreSQL health via a `PeriodicTimer` (e.g., every 30s) in `MainLayout` with zero coupling to SignalR, and remove the redundant empty `catch` block.
- **Pure xUnit tests**: Test `TaskRealtimeClient` and `TaskBoardStore` with xUnit + NSubstitute (no `bUnit` yet; defer `bUnit` to US-04 interactive UI).

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (Single Interruptible Reconnect Loop & Wake-Up)**: Refactor `TaskRealtimeClient` to use a single thread-safe retry loop with capped exponential backoff (`1s → 2s → 5s → 10s → 15s` max) and `RequestReconnect()`, triggered on badge click and on successful HTTP refresh while disconnected.
- [ ] **AC-2 (Interface Segregation & Non-Blocking Dispatch)**: Split `ITaskRealtimeFeed` (read-only + `RequestReconnect()`) from `ITaskRealtimeClient` (lifecycle), switch event delegates to non-blocking `Action<TaskDto>` with per-subscriber error isolation, and decouple modal silent refresh from the SignalR receive loop.
- [ ] **AC-3 (Scoped `TaskBoardStore` & Smart Resync)**: Create Scoped `TaskBoardStore` owning task list state, `IncludeCompleted` filter, `UpdatedAtUtc` stale-event guard, and smart HTTP resync on reconnect/recovery; refactor `Home.razor` to consume `TaskBoardStore`.
- [ ] **AC-4 (Health Polling)**: Replace the one-shot health check in `MainLayout.razor` with a `PeriodicTimer` (30s) cleanly cancelled on disposal, and remove the empty `catch` block.
- [ ] **AC-5 (Unit Tests)**: Add pure xUnit + NSubstitute tests covering backoff/wake-up and isolated dispatch in `TaskRealtimeClient`, plus reconnect resync, stale-event guard, and `Completed` filtering in `TaskBoardStore`.
- [ ] **AC-6 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, and `dotnet test` pass cleanly.
