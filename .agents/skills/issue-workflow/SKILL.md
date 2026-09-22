---
name: issue-workflow
description: >-
  GitHub issue-driven development workflow.
  Use this skill when a GitHub issue is mentioned or when a development
  task needs to be initiated. Covers impact analysis, implementation
  planning, development, and verification.
---

# Issue → Implementation Workflow

This workflow defines the complete development cycle starting from a GitHub issue.
**Each phase ends with a mandatory STOP for user review.**

## Phase 1 — Impact Analysis

1. Read and understand the GitHub issue (title, description, labels, comments)
2. Identify impacted files, modules, and dependencies
3. Assess complexity and risks
4. Produce an impact analysis document (artifact) containing:
   - Issue summary
   - Impacted files (with links)
   - Dependencies and side effects
   - Identified risks
5. **⛔ STOP — Wait for user review and feedback**

## Phase 2 — Implementation Plan

1. Detail modifications file by file (creations, modifications, deletions)
2. Propose implementation order (dependencies first)
3. Identify tests to write (TU + TI)
4. Produce the implementation plan (artifact) with:
   - Changes grouped by component
   - [NEW], [MODIFY], [DELETE] markers per file
   - Verification plan
5. **⛔ STOP — Wait for explicit user approval**

## Phase 3 — Development

1. Implement **only** according to the approved plan
2. Follow project conventions and architecture
3. Verify compilation: `DOTNET_CLI_HOME=.dotnet dotnet build`
4. If a deviation from the plan is needed, **STOP and inform the user**

## Phase 4 — Tests & Verification

1. Write unit tests (TU) and integration tests (TI)
2. Run the test suite: `DOTNET_CLI_HOME=.dotnet dotnet test`
3. Verify full build
4. Produce a walkthrough of changes (artifact)
5. Report results to the user
