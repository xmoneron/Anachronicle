# US-06: Context Summary Versioning, Grounding & Evolution History

- **Status**: `Draft`
- **Priority**: Medium
- **Linked Use Cases**: `UC-01`, `UC-03`
- **Target Component**: Domain, EF Core Persistence, MCP Server, REST API, Blazor Dashboard

---

## 1. User Story

> **As a** Developer monitoring multi-agent sessions,  
> **I want** every `ContextSummary` update to be versioned with strict reference grounding and freshness tracking,  
> **So that** agents cannot hallucinate note citations, I can study how summaries evolve (or degrade) across LLMs over time, and I can safely roll back a faulty summary without losing audit history.

---

## 2. Context & Scenarios

Because `ContextSummary` is a living Markdown summary rewritten by different AI agents across sessions, its quality depends on each model's summarization behavior. Keeping an immutable revision history and validating references against persisted records protects against hallucinations and silent information loss.

### Scenario A — Grounded Context Update & Extensible Citations
1. An agent investigates `TSK-42`, logs local note `#14`, and also discovers a prior root-cause analysis in `TSK-7` note `#12`.
2. The agent calls `task_update_context` citing both `[note #14]` and `[TSK-7/note #12]`.
3. Anachronicle parses structured citations using an extensible grammar (`[<kind> #<id>]` for local, `[TSK-X/<kind> #<id>]` for cross-task, starting with `kind = note` and ready for future `artifact` citations).
4. If a local `[note #12]` actually belongs to `TSK-7`, Anachronicle rejects the write with a clear guidance error (`"Note #12 belongs to TSK-7, not TSK-42. Cite it as [TSK-7/note #12]."`). If a cited note does not exist, the write is rejected (`Error.Validation`).
5. On success, Anachronicle persists a full snapshot as revision `vN` (`Version`, `Content`, `Author`, `Source`, `CoveredUpToNoteId`, `CreatedAtUtc`) — no extra `ChangeSummary` prose required from the LLM.

### Scenario B — Freshness (Drift) Detection
1. `ContextSummary` is at `v3` (`CoveredUpToNoteId = 13`).
2. Two new local notes (`#14`, `#15`) are appended without refreshing `ContextSummary`.
3. The next agent calls `task_get(TSK-42)` and sees `Context (v3 — 2 newer notes since v3)` (and the Dashboard shows a discrete freshness badge), signaling that newer notes should be read via `task_list_notes`.

### Scenario C — Studying Evolution & Append-Only Rollback
1. The developer opens `TSK-42` in the Blazor Dashboard, inspects the revision timeline (`v1`, `v2`, `v3`) with author/source metadata, and compares `v2` vs `v3` via an on-the-fly visual diff.
2. Noticing that `v3` dropped a key constraint, the developer restores `v2`.
3. Anachronicle creates `v4` (`Source = Rollback`, `RestoredFromVersion = 2`) in append-only mode — `v3` remains preserved for analysis.

---

## 3. Acceptance Criteria

- [ ] **AC-1 (Immutable Revision Snapshots)**: Every initial non-empty context (`task_initialize` → `v1`) and subsequent `ContextSummary` update persists a full snapshot (`Version`, `Content`, `Author`, `Source`: `Agent`/`Human`/`AutoSummarizer`/`Rollback`, `RestoredFromVersion?`, `CoveredUpToNoteId?`, `CreatedAtUtc`).
- [ ] **AC-2 (Extensible Citation Grounding)**: Parse `[<kind> #<id>]` and `[TSK-X/<kind> #<id>]` citations in `ContextSummary`; strictly validate `kind = note` against PostgreSQL (reject missing notes and guide misattributed cross-task notes) without interfering with standard Markdown links.
- [ ] **AC-3 (Automatic Freshness Tracking)**: Automatically record `CoveredUpToNoteId` (latest local note ID at write time) on each revision, and surface the count of newer unsummarized local notes in `task_get` and the Blazor Dashboard.
- [ ] **AC-4 (Append-Only Rollback via REST & Dashboard)**: Expose a REST rollback endpoint and Dashboard action that restores a prior revision by creating a new revision (`Source = Rollback`, `RestoredFromVersion = N`) while keeping all prior revisions intact.
- [ ] **AC-5 (Token-Safe MCP Surface)**: Keep `task_get` lightweight (current summary + `vN` + freshness indicator only) and add a read-only paginated MCP tool `task_context_history` for on-demand revision inspection (rollback remains REST/Dashboard-only).
- [ ] **AC-6 (Dashboard Timeline & Visual Diff)**: Display the revision timeline (`v1..vN` with author, source, timestamp) and an on-the-fly diff view between two revisions in the task detail view.
- [ ] **AC-7 (Verification)**: Unit and PostgreSQL integration tests cover citation validation (local, cross-task, invalid), freshness calculation, append-only rollback, and `task_context_history`; `format`, `build`, and `test` pass cleanly.

---

## 4. Technical Refinement & Architecture Notes

*(To be elaborated with `dev-arch`)*
