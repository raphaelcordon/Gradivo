# Iteration 10 — Assessment Persistence Scope

## Status and purpose

This is the approved design and implementation-scope record for Iteration 10. Iteration 10A now defines the clean-install SQL database contract; it does **not** implement assessment persistence services or change the current anonymous assessment workflow.

Gradivo is a language competency assessment and diagnostic application. It evaluates existing knowledge and accumulates assessment evidence; it is not principally a language-teaching or gamified learning platform. The existing German A1.1 questions remain a technical and educational prototype, not a validated CEFR proficiency assessment.

German A1.1 is the sole implemented assessment for the foreseeable MVP. Future vocabulary and audio assessments inform extensibility only and are out of scope for the initial implementation.

## Proposed stages

### 10A — Database contract

Design the database contract for authenticated assessment evidence, including:

- assessment-session ownership and lifecycle;
- deterministic assigned-question order;
- immutable assigned-question snapshots;
- relationships to reusable `question` templates and existing `question_attempt` records;
- completion, abandonment, and interruption semantics;
- referential integrity, concurrency control, and duplicate-submission prevention.

The 10A contract selects restrictive evidence-bearing relationships and nullable `source_question_id` provenance with `ON DELETE SET NULL`. See [the 10A database contract](09_Iteration10A_AssessmentDatabaseContract.md) for the exact constraints and application-layer responsibilities.

### 10B — Application and infrastructure services

Implement later:

- creation of authenticated assessment sessions;
- selection, assignment, and snapshotting of published questions;
- server-authoritative answer evaluation;
- persistence of evaluated attempts;
- session completion; and
- learner-ownership enforcement.

### 10C — Blazor integration

Implement later:

- a persistent assessment flow for authenticated learners;
- continued anonymous assessment support;
- clear feedback about which results are saved; and
- no automatic import of guest results.

### 10D — History and recovery

Implement later:

- resume of incomplete sessions;
- retrieval of completed assessments;
- assessment-level results and historical summaries; and
- preservation of historical question context.

## Preferred data direction

`question` records are reusable authoring templates. When a question is assigned to an assessment, the delivered content and scoring configuration must remain independent of future template edits or archival.

The preferred ownership chain is:

```text
question → assessment_session_question → question_attempt
              ↑
       assessment_session
```

Each `assessment_session_question` is one immutable assigned-question record. It contains relational ownership and a JSONB snapshot of the question content and evaluation configuration relevant to the delivered assessment. The snapshot should preserve:

- prompt and question type;
- presented answer options and stable option identifiers;
- accepted answers or correct-option identifiers;
- case sensitivity and other evaluation configuration;
- explanation;
- relevant diagnostic-topic metadata; and
- source-template identity or provenance where available.

Correctness metadata must never be exposed in learner-facing DTOs. Original-template changes must not alter an assigned assessment or its evaluation. The design must preserve historical evidence if source templates are later archived or eventually deleted.

A single JSONB document containing all assessment questions was considered but is not the preferred first direction, because Gradivo requires question-level querying and diagnostic analysis. The recommended hybrid is relational session/question/attempt ownership with per-question JSONB snapshots.

## Explicit exclusions

Iteration 10 must not introduce:

- formal CEFR certification;
- advanced competency or mastery calculations;
- AI grading;
- complex adaptive testing;
- teacher or administrator dashboards;
- production deployment infrastructure;
- new curriculum content or question types; or
- an Iteration 10 persistence service, UI, or history feature before its later stage.

## Decisions resolved by 10A and deferred implementation work

The database resolves the session-state values, active-session uniqueness, one-attempt boundary, provenance deletion action, snapshot structural validation, and evidence-retention foreign keys. Iteration 10B must still implement transactional state transitions, ownership authorization, published-question eligibility, snapshot construction, race-safe submission/completion handling, and an idempotent retry policy. Retention, privacy/erasure, archival scheduling, and assessment-summary/analytics boundaries remain future product decisions.

