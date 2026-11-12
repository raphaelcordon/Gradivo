# Iteration 10 — Assessment Persistence Scope

## Status and purpose

This is an approved design and implementation-scope record for Iteration 10. It does **not** implement assessment persistence, generate a SQL schema, or change the current anonymous assessment workflow.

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

No final foreign-key deletion behaviour is selected until the current SQL schema and historical-evidence requirements are reviewed.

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
- a generated Iteration 10 SQL schema before 10A review.

## Decisions to resolve before 10A

1. Session state model, including expiry, abandonment, completion, and whether interrupted sessions may be resumed indefinitely.
2. The authoritative duplicate-submission boundary and idempotency strategy for answer submission.
3. Final foreign-key deletion behaviours for source templates, assigned snapshots, and attempts.
4. Snapshot versioning, validation, and how future question types evolve without exposing correctness data.
5. Published-question eligibility, ordering, and deterministic re-assignment rules.
6. Concurrency rules for multiple browser tabs and ownership checks.
7. Retention, archival, and deletion requirements for historical assessment evidence.
8. The exact boundary between assessment-level results, diagnostic summaries, and later analytics.

