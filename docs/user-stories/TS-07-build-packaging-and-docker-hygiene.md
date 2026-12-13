# TS-07: Build, Packaging & Docker Hygiene

- **Status**: `Draft`
- **Priority**: Medium
- **Type**: Technical Story (Infrastructure / DevEx)
- **Target Component**: Solution Root, `docker/`, `skills/`, `.agents/skills/`

---

## 1. Context & Rationale

Several packaging and infrastructure details create drift or fragility:
- NuGet versions use wildcards (`ModelContextProtocol.AspNetCore` is `*`; EF Core and `SignalR.Client` are `9.*` on `net10.0` while `Mvc.Testing` is `10.*`), risking surprise breaking changes on restore.
- `anachronicle-mcp/SKILL.md` is duplicated verbatim in `.agents/skills/` and `skills/`, inviting silent drift.
- PostgreSQL credentials are baked into `docker/Dockerfile.api` (`ENV`) and hardcoded without override support in `docker/docker-compose.yml`.
- `.dockerignore` lists `.dotnet_home/` instead of `.dotnet/`, `.local/`, `Library/`, and `.ai/`, leaking local artifacts into Docker build contexts.
- `docker/Dockerfile.dashboard` lacks a `HEALTHCHECK` and omits `--no-restore` on `dotnet publish`.

---

## 2. Design Decisions (Agreed)

- **Central Package Management + .NET 10 alignment**: Introduce `Directory.Packages.props`, pin all NuGet packages to exact versions (removing `*` / `9.*` wildcards), and upgrade EF Core, Npgsql, and `SignalR.Client` to `10.x` to align with `net10.0`.
- **Single skill source of truth (`skills/`)**: Keep `skills/anachronicle-mcp/` as the canonical distributable skill source (packaged by `Anachronicle.Api.csproj` and `Dockerfile.api`) and replace `.agents/skills/anachronicle-mcp` with a symlink pointing to `../../skills/anachronicle-mcp`.
- **All-in-one Docker Compose with overridable defaults**: Remove hardcoded `ConnectionStrings__DefaultConnection` from `docker/Dockerfile.api`, use overridable defaults (`${POSTGRES_USER:-postgres}`, `${POSTGRES_PASSWORD:-postgres}`, `${POSTGRES_DB:-anachronicle}`) in `docker/docker-compose.yml` so `docker compose up` works out-of-the-box, and add a `.env.example` documenting overrides.
- **Docker build & health parity**: Align `.dockerignore` (`.dotnet/`, `.local/`, `Library/`, `.ai/`), and add `HEALTHCHECK` + `--no-restore` to `docker/Dockerfile.dashboard`.

---

## 3. Scope & Acceptance Criteria

- [ ] **AC-1 (Central Package Management)**: Add `Directory.Packages.props`, remove `Version` attributes from all `.csproj` files, pin exact versions (including `ModelContextProtocol.AspNetCore`), and upgrade EF Core / Npgsql / SignalR packages to `10.x`.
- [ ] **AC-2 (Single Skill Source of Truth)**: Keep `skills/anachronicle-mcp/` as the sole source file and replace `.agents/skills/anachronicle-mcp` with a symlink to `../../skills/anachronicle-mcp`.
- [ ] **AC-3 (Docker Hygiene & All-in-One Compose)**: Remove hardcoded `ConnectionStrings__DefaultConnection` from `docker/Dockerfile.api`, parameterize `docker/docker-compose.yml` with overridable defaults + `.env.example`, update `.dockerignore`, and add `HEALTHCHECK` + `--no-restore` to `docker/Dockerfile.dashboard`.
- [ ] **AC-4 (Verification)**: `dotnet format --verify-no-changes`, `dotnet build`, `dotnet test`, and `docker compose build` pass cleanly.
