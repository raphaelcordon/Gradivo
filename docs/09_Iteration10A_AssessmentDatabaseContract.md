# Iteration 10A — Assessment Database Contract

## Purpose and boundary

Iteration 10A defines the clean-install PostgreSQL contract for future authenticated assessment persistence. Its database schema change is confined to `database/schema/001_initial_schema.sql`; the accompanying scaffold-template and documentation updates do not implement session creation, question selection, answer endpoints, Blazor workflows, history, or a database migration strategy. The existing anonymous assessment remains unchanged.

The authoritative ownership chain is:

```text
learner -> assessment_session -> assessment_session_question -> question_attempt
                                      |
                                      +-> source question (optional provenance only)
```

`question` remains a reusable, editable authoring template. An assigned question is a separate historical record and is sufficient to present and evaluate the delivered question even when its source template later changes, is unpublished, archived, or deleted.

## Relational contract

### `assessment_session`

| Column | Contract |
| --- | --- |
| `id` | Application-owned UUID primary key. |
| `learner_id` | Required learner owner; deletion is restricted. |
| `language_level_id` | Required assessed language level; deletion is restricted. |
| `status` | `SMALLINT`: `1` InProgress, `2` Completed, `3` Abandoned. The future matching domain contract is `AssessmentSessionStatus : short` with these exact values. |
| `started_at_utc` | Required start time. |
| `completed_at_utc`, `abandoned_at_utc` | Terminal timestamps; exactly one is required for the respective terminal status and neither is allowed while in progress. |
| `created_at_utc`, `updated_at_utc` | Standard audit timestamps. |

`uq_assessment_session_active_learner_level` is a partial unique index over `(learner_id, language_level_id) WHERE status = 1`. It permits historical completed and abandoned sessions, including across the same level, but permits only one active session for a learner and level. Interrupted sessions remain InProgress; there is no automatic expiry.

`idx_assessment_session_learner_started` supports history ordered by start date. `idx_assessment_session_completed_learner_level` supports completed-evidence and summary retrieval by learner and level.

### `assessment_session_question`

| Column | Contract |
| --- | --- |
| `id` | Application-owned UUID primary key. |
| `assessment_session_id` | Required owning session; deletion is restricted. |
| `source_question_id` | Optional authoring-template provenance. `ON DELETE SET NULL` preserves the assignment if a template is deleted. |
| `sequence` | Required positive presentation order; unique within a session. |
| `snapshot` | Required immutable JSONB document. |
| `created_at_utc` | Assignment timestamp. |

The unique `(assessment_session_id, sequence)` constraint makes order deterministic and supplies the ordered-assignment access path. There is intentionally no update timestamp: snapshots are written once and are not regenerated from templates.

### `question_attempt`

`question_attempt` now has required `assessment_session_question_id` rather than `learner_id` and `question_id`. Learner ownership follows the assigned-question and session foreign keys, avoiding redundant columns that could disagree. It retains its UUID primary key, JSONB `response`, `is_correct`, `NUMERIC(5,4)` `score` constrained from zero through one, `answered_at_utc`, and audit timestamps.

`uq_question_attempt_assessment_session_question` allows one accepted attempt for one assigned question. It supplies the assigned-question lookup, so no duplicate attempt index is added. The old learner/question attempt indexes are removed because their relationships no longer exist.

## Snapshot JSONB contract

The database validates that every snapshot is an object with a positive integer `schemaVersion`, numeric `questionType` in the stable range `1` through `4`, string `prompt`, and object `configuration`. `questionType` is numeric and matches the existing `QuestionType : short` values:

| Value | Type |
| ---: | --- |
| 1 | MultipleChoice |
| 2 | FillBlank |
| 3 | FreeText (reserved) |
| 4 | Translation (reserved) |

Schema version 1 uses the current evaluator configuration unchanged: `Options` containing stable option IDs and text, `CorrectOptionId`, `AcceptedAnswers`, and `CaseSensitive`. A complete version-1 assignment is expected to resemble:

```json
{
  "schemaVersion": 1,
  "questionType": 1,
  "prompt": "___ heiße Anna.",
  "configuration": {
    "Options": [{ "Id": "…", "Text": "Ich" }],
    "CorrectOptionId": "…",
    "AcceptedAnswers": null,
    "CaseSensitive": false
  },
  "explanation": "Use ich with the first-person singular form heiße.",
  "diagnostic": {
    "grammarTopics": [{ "id": "…", "code": "personal-pronouns", "name": "Personal pronouns", "weight": 1.0 }]
  }
}
```

The snapshot must include all presentation, explanation, diagnostic, and evaluation information needed to reconstruct and evaluate the historical assignment. A future version may add fields but must retain the version marker and must be understood by the application before it is assigned or evaluated. The structural database check deliberately does not encode every evaluator rule; the existing evaluator remains the authoritative semantic validator.

Snapshots are server-side evidence and may contain correct-answer metadata. Future learner-facing DTOs must project only safe presentation fields and must never expose `CorrectOptionId`, `AcceptedAnswers`, or equivalent correctness data before evaluation.

## Referential actions and retention

Evidence-bearing foreign keys use `ON DELETE RESTRICT`: learner to session, language level to session, session to assignment, and assignment to attempt. An accepted attempt therefore cannot be silently erased by deleting its assignment or session, and learner deletion cannot cascade into assessment evidence. The sole provenance exception is `source_question_id ON DELETE SET NULL`; an authoring-template deletion cannot delete an assigned snapshot or its attempt.

The contract does not implement account deletion, privacy erasure, retention schedules, archival jobs, or permissions that prevent direct SQL updates. Production database roles should restrict direct updates to assigned snapshots. Until such permissions are designed, snapshot immutability is a required application and operational contract.

## PostgreSQL guarantees

- valid session-status values and status/timestamp shape;
- at most one InProgress session per learner and language level;
- required learner, level, session, assigned-question, and attempt ownership links;
- positive, deterministic per-session assignment sequences;
- JSONB snapshot structural floor and stable numeric question-type range;
- one accepted attempt per assigned question;
- score range; and
- retention-safe foreign-key actions.

## Responsibilities deferred to Iteration 10B

The future persistence service must enforce these transactional rules:

- authenticate the caller and verify session ownership for every read and write;
- create a session and all snapshots atomically from eligible published templates;
- select questions and construct snapshots using the existing evaluator envelope and diagnostic metadata;
- reject submissions to Completed or Abandoned sessions;
- evaluate responses server-side only and project safe learner-facing data;
- handle the unique-attempt violation as an idempotent/retry outcome without persisting contradictory answers;
- serialize or otherwise coordinate concurrent submission and completion requests from multiple browser tabs;
- complete only when every assigned question has an accepted attempt, while making the status transition race-safe; and
- retain historical snapshots rather than regenerating them on resume, submit, template edits, unpublishing, or archive.

Ordinary SQL CHECK constraints cannot express state-transition history, session ownership through multiple joins, or the all-assigned-questions-complete condition. Those invariants require an application transaction with appropriate concurrency handling.

## Clean-install and scaffold procedure

The owner should rebuild only a disposable local database, apply `001_initial_schema.sql`, `002_identity_schema.sql`, and `003_learner_identity_fk.sql` in that order, then apply reviewed curriculum content. The expected table counts are 17 in `public` and 7 in `identity`.

After applying the database baseline, validate the hand-maintained EF Core model documented in [`docs/10_ExplicitEfCorePersistenceModel.md`](10_ExplicitEfCorePersistenceModel.md). `assessment_session` and `assessment_session_question` are `Base` entities. No scaffolding or generated model files are used.

Useful owner-run verification queries are:

```sql
SELECT count(*)
FROM information_schema.tables
WHERE table_schema = 'public' AND table_type = 'BASE TABLE';

SELECT count(*)
FROM information_schema.tables
WHERE table_schema = 'identity' AND table_type = 'BASE TABLE';

SELECT indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND tablename = 'assessment_session';
```
