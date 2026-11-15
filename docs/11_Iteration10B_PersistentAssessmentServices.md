# Iteration 10B — Persistent assessment services

`IPersistentAssessmentService` is the authenticated persistence boundary. It is separate from the
existing guest `IAssessmentQuestionService`; Iteration 10B does not alter guest assessment behavior.

## Session creation and snapshots

The service resolves the learner through `IAuthenticatedLearnerService`; callers never supply a trusted
learner identifier. It reuses an InProgress session for the requested language level or atomically creates
one session plus all assigned questions. Eligible questions are published, non-archived, executable
MultipleChoice or FillBlank templates for the selected published level, ordered by `sort_order` then UUID.

Each assignment stores a version-1 JSON snapshot with the numeric question type, prompt, complete existing
`QuestionConfiguration`, explanation, source template ID, and every grammar-topic classification. The
snapshot, not the mutable source template, is used for all later evaluation. Correct-option and accepted-answer
data remain server-side and are never returned in learner DTOs.

The database partial unique index `uq_assessment_session_active_learner_level` is the final active-session
safeguard. A narrowly identified PostgreSQL `23505` for that constraint rolls back and re-queries the winning
session; unrelated uniqueness errors are not converted to successful outcomes.

## Submission, locking, and retries

Submission begins a transaction and issues a parameterized `SELECT ... FOR UPDATE` against
`assessment_session`, filtered by both session ID and authenticated learner ID. A missing lock result is the
same learner-safe unavailable outcome used for an inaccessible session. Mutable session state and attempts are
read only after the lock is acquired.

The first accepted response is serialized as a typed JSON object (`multipleChoice` with `selectedOptionId`, or
`fillBlank` with `submittedText`) and evaluated using the stored snapshot. The database unique constraint
`uq_question_attempt_assessment_session_question` remains the final duplicate-attempt safeguard. A known
`23505` for this constraint rolls back, clears pending EF tracking, reloads the persisted original attempt, and
returns it with `AcceptedNow = false`. Identical and conflicting retries therefore preserve the original answer,
score, and correctness.

Completed and Abandoned sessions reject a new unanswered answer. An existing attempt may still be returned as
an idempotent retry without changing the session.

## Completion and limitations

While holding the session lock, the service records the attempt and completes only when the assignment count is
positive and every assigned question has an accepted attempt. The attempt and completion timestamp/status are
saved in the same transaction.

PostgreSQL integration tests use a disposable Testcontainers PostgreSQL database initialized from the
authoritative schema and content scripts. Each test receives a database cloned from that initialized template,
so the normal development database is never reset. Owner-run coverage verifies the authoritative schema,
concurrent starts through the active-session partial unique index, same-question retries, competing final
answers, learner ownership, terminal behaviour, and transactional completion.

The current integration tests do not inject unrelated unique-constraint failures or forced transaction failures,
and the test evaluator intentionally does not independently prove correct/incorrect scoring or historical
snapshot evaluation. Zero-assignment sessions are prevented by the service's eligible-question guard rather
than created as a test fixture state. No schema migration, UI integration, resume flow, or history UI is
implemented here.
