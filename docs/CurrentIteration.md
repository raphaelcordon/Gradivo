# Gradivo — Current Iteration

**Updated:** 2026-11-15  
**Active milestone:** Iteration **11D — Learner Vocabulary Inventory Experience**  
**Status:** **IN PROGRESS**  
**Next planned work:** Present the A1.1 vocabulary catalogue with personal
states, topic navigation and search in the authenticated learner experience.

> This is an implementation handoff, **not a command to execute work**.
> A coding agent must follow `AGENTS.md` and receive a specific assignment from
> the project owner. No commands, builds, tests, database operations or Git
> operations are authorized for Codex.

## Verified baseline

The project owner reported:

- Local database installation completed with `database/apply.sh`.
- PostgreSQL contains **17 public** and **7 identity** tables.
- Initial German A1.1 content contains **6 MultipleChoice** and
  **6 FillBlank** questions.
- The owner ran the full test suite after the 10B.1 work: **40 tests passed**,
  including 7 PostgreSQL-backed persistent-assessment scenarios.

**Interpretation:** The isolated PostgreSQL fixture and the requested concurrent
start, same-question retry, final-answer completion, ownership and terminal-state
scenarios have been exercised by the owner.

## 10B.1 acceptance decision

The owner accepted Iteration 10B.1 on 2026-11-15 after the passing test run.
The following extra hardening coverage was explicitly deferred rather than
blocking the milestone: forced transaction failures, unrelated unique-constraint
failures, independent correct/incorrect and historical-snapshot evaluation, and
an explicit zero-assignment assertion. These are not known defects.

## Completed implementation to preserve

### Before 10B.1

- `IPersistentAssessmentService`, learner-safe session/question/submission DTOs.
- Versioned `AssessmentQuestionSnapshot` contract and serializer.
- `PersistentAssessmentService` registered as scoped in Infrastructure.
- Authenticated learner resolution; existing active-session lookup.
- Deterministic eligible question selection, assignment and snapshot persistence.
- Answer evaluation against immutable snapshots, not mutable question templates.
- Response JSONB persistence, duplicate-attempt response and automatic completion.
- Separate existing guest `IAssessmentQuestionService`, unchanged.
- Obsolete `Gradivo.Data/Configuration/README.md` scaffolding instructions corrected.

### 10B.1 concurrency changes already introduced

- Concurrent starts narrowly recognize PostgreSQL SQLSTATE `23505` on
  `uq_assessment_session_active_learner_level`; roll back, detach pending
  tracked entities, and requery the winning session.
- Submissions begin a transaction and use a parameterized Npgsql
  `SELECT id FROM assessment_session WHERE id = @sessionId
  AND learner_id = @learnerId FOR UPDATE`.
- The lock result is checked before loading mutable session/attempt state.
  Missing or inaccessible sessions return the learner-safe unavailable outcome.
- Duplicate attempts narrowly recognize SQLSTATE `23505` on
  `uq_question_attempt_assessment_session_question`; rollback and reload
  the persisted original attempt with `AcceptedNow = false`.
- An existing-attempt retry is handled before terminal-state rejection.
  Completed and Abandoned sessions cannot accept a new answer.
- Snapshot serializer unit tests were added.
- `docs/11_Iteration10B_PersistentAssessmentServices.md` was added, with a
  documented limitation around isolated PostgreSQL testing.

**Preserve these behaviours.** Inspect the actual repository before changes;
the latest uploaded service file is a review snapshot, not proof of the
current local working tree.

## Historical 10B.1 acceptance audit

### A. Completion correctness — critical

- Replace or substantiate the current in-memory calculation:
  `AssessmentSessionQuestions.Count(q => q.QuestionAttempt is not null) + 1`.
- After taking the owning session lock, determine completion using persisted
  assignment/attempt state **including the current newly accepted attempt**.
- Ensure the assigned-question count is greater than zero.
- Ensure transaction ordering, tracked entities and re-queries do not cause
  premature completion or leave a fully answered session InProgress.
- Verify final attempt and Completed status/timestamp are committed atomically.
- Assess simultaneous answers to **different** assigned questions, including
  final-answer races.

### B. Service code readability — required

The current `PersistentAssessmentService.cs` still contains compressed:
- Published-question LINQ selection.
- Object initializers and snapshot construction.
- The existing-attempt early-return branch.
- Attempt creation and completion state changes.
- `LoadSessionAsync`, `SerializeResponse` and `ToDto`.

Reformat the **whole service**, not only the recently touched locking method:
four-space indentation, Allman braces, one statement per line, readable
multiline signatures/LINQ/object initialization, approximately 120 characters
per line. Keep behaviour unchanged **except** where correctness fixes are
explicitly approved. Avoid unrelated abstraction or architecture changes.

### C. Focused tests — required

Add tests covering:

- Concurrent starts return one active session, with complete assignments.
- Narrow handling of known unique violations; unrelated failures propagate.
- First submission, identical retry, different retry and immutable first answer.
- Concurrent submissions to the same question (same/different responses).
- Concurrent submissions to different questions, including completion.
- Completed/Abandoned sessions reject new answers but return prior attempts.
- Learner ownership for both session reads and answer submissions.
- Correct and incorrect scores; snapshot-only historical evaluation.
- Atomic failure/rollback and no partial assignment/attempt state.
- Zero-assignment sessions are never marked Completed.

### D. Isolated PostgreSQL integration testing — required

- Provide a safe fixture (using existing patterns or Testcontainers if already
  available) that **cannot reset the normal `gradivo` development database**.
- Tests should cover actual partial unique indexes, attempt uniqueness,
  row-level locking, transactional completion and concurrent requests.
- Keep test infrastructure narrowly scoped; do not introduce a general
  testing framework.
- Do not execute or initialize the fixture during Codex editing.
- If integration-test setup genuinely needs an owner decision or unavailable
  dependency, document the exact blocker and leave the requirement open.

### E. Reconcile service documentation — required

- Review `docs/11_Iteration10B_PersistentAssessmentServices.md` against the
  *actual* final implementation.
- Correct its completion section if the code does not yet establish a
  positive assignment count and persisted attempt-count check.
- Record tested versus untested database guarantees accurately.
- Complete a requirement-by-requirement review before handoff.

## Recommended bounded assignments for a fresh Codex conversation

Do not ask Codex to implement the entire roadmap in one prompt. Use a fresh
coding task for one **complete** assignment at a time:

1. **10B.1-A — Service correctness + readability:** finish the persisted
   completion check and concurrency review; fully reformat the service.
2. **10B.1-B — Behavioural tests:** add retry, terminal-state, ownership and
   completion tests against the available test infrastructure.
3. **10B.1-C — PostgreSQL fixture + live concurrency tests:** safely isolate
   database-backed testing and cover SQL-level invariants.
4. **10B.1-D — Documentation and acceptance audit:** reconcile claims with code
   and report remaining limits.

These are planning subdivisions, **not automatically accepted milestones**.
Keep 10B.1 open until its full acceptance criteria are satisfied.

## Deferred beyond 10B.1

- **10B.2:** Repository-wide `.editorconfig` adoption, coding-standard
  documentation and readability cleanup, including existing Fluent API
  configurations. Root `.editorconfig` and `AGENTS.md` have been prepared for
  adoption; do not assume every source file already conforms.
- **10C:** Authenticated Blazor integration, retaining guest assessment.
- **10D:** Learner-facing resume, history and historical summaries.
- Not approved here: adaptive assessment, AI grading, new question types,
  general mastery calculation, CEFR certification or dashboard expansion.

## 10C implementation in progress

- `/check` now selects its journey from the signed-in state: authenticated
  learners use `IPersistentAssessmentService`; visitors continue to use the
  existing `GuestAssessmentSession` unchanged.
- The authenticated journey starts or resumes the learner's active German A1.1
  session, submits answers through the persistent service, reloads the session
  after a submission, and shows a saved completion summary. Learners can also
  explicitly abandon an active session or abandon it and begin a new one.
- The German A1.1 language-level identifier is the stable identifier supplied
  by `database/content/001_german_a11_foundation.sql`; it is kept in one Web
  layer value rather than being repeated in the page.
- This work deliberately does not add learner-facing history or historical
  summaries. Those remain part of 10D.
- Tests that call an API accepting `CancellationToken` must pass
  `TestContext.Current.CancellationToken`. The PostgreSQL fixture and
  persistent-assessment integration tests follow this convention so xUnit can
  cancel a running test promptly.

Before 10C can be accepted, the project owner must build and manually verify
both routes: a signed-out guest journey remains unsaved, and a signed-in learner
can leave and return to the same persisted assessment with submitted attempts.

## 10C acceptance and 10D start

The project owner verified the authenticated resume, restart and abandonment
journeys, and confirmed that the cancellation-token warnings were resolved.
10C is therefore accepted. Iteration 10D now adds account-scoped assessment
history at `/results` and read-only historical summaries at `/results/{id}`.
It preserves guest results as session-only and does not introduce mastery,
adaptive assessment or dashboard calculations.

An authenticated visit to `/check` resumes an existing in-progress session but
does not create one. Starting a new persisted assessment requires the learner's
explicit action.

The final question shows its correctness feedback before the learner continues
to the saved summary. That summary links to the historical result rather than
enrolling the learner in another assessment.

## 10D acceptance and 11A start

The project owner manually verified the learner history, historical summary,
final-question feedback and keyboard focus journey, then committed the completed
work. Iteration 10D is accepted.

Iteration 11A begins the vocabulary inventory foundation. It does not create a
new quiz, a learner-facing page, a curated German vocabulary list, a mastery
score, or a verb-conjugation engine. It establishes a separately owned
learner-to-vocabulary-item record with these explicit states:

- `NotYetKnown = 1`
- `Learning = 2`
- `Confident = 3`

No row means that the learner has not recorded a personal state. The state is
an editable self-assessment, not proof of mastery and not a replacement for
exercise evidence.

The authoritative additive schema script is
`database/schema/004_learner_vocabulary_inventory.sql`. It adds the
`learner_vocabulary_item` table with learner and vocabulary-item foreign keys,
a unique learner/item pair, a SMALLINT status constraint and supporting
indexes. Clean databases receive it through `database/apply.sh`; the disposable
PostgreSQL fixture applies it before reference content. The installer recognizes
an existing Gradivo baseline and applies this additive upgrade without resetting
content; it refuses unknown existing databases. Codex must not perform that
operation.

The service only reads and updates records belonging to the authenticated
learner, and only for published, non-archived vocabulary items. It deliberately
does not return the central vocabulary catalogue; the following inventory UI
slice will combine catalogue data with these personal states. State writes use
an atomic database upsert, so concurrent changes to the same learner/word pair
cannot create duplicate records.

## 11A acceptance and 11B start

The project owner built the application, ran all tests, applied the additive
schema upgrade to the existing development database and confirmed that the
application runs correctly. Iteration 11A is accepted.

Iteration 11B introduces `database/content/003_german_a11_vocabulary.sql`:
90 German A1.1 vocabulary items across five topics. The first slice includes
20 verbs, 25 nouns, personal pronouns, articles, question words, adjectives,
adverbs, prepositions, conjunctions and numbers one through seven. Every item
is linked to A1.1 and one vocabulary topic. Verb lexical JSON preserves the
infinitive, regular/irregular classification, auxiliary and past participle;
it is preparation for a future verb-form engine, not that engine itself.

The project owner confirmed that the vocabulary items are installed in the
database. Iteration 11B is accepted.

Iteration 11C adds a learner-safe catalogue query that combines the A1.1
curriculum catalogue with only the authenticated learner's personal vocabulary
states. The project owner built the application and ran the tests successfully;
Iteration 11C is accepted.

## Acceptance gate

**10B.1 was accepted by the owner with the documented deferred coverage above.**
The following is retained as the historical acceptance checklist:

- [ ] Service logic is fully readable and follows repo formatting conventions.
- [ ] Completion uses a robust persisted-state calculation.
- [ ] Concurrent starts and attempts are safe, with narrowly handled database conflicts.
- [ ] Ownership and terminal-state behaviours are explicitly tested.
- [ ] Concurrent final answers cannot create inconsistent session status.
- [ ] Rollback and retry paths are covered.
- [ ] Disposable PostgreSQL-backed integration coverage exists and is run by
      the project owner.
- [ ] Implementation documentation matches real behaviour.
- [ ] The project owner has built and run the applicable tests and accepted
      the milestone.

**Owner-reported passing tests satisfy only the coverage that currently exists.**

## Manual validation and reporting boundary

The project owner handles all builds, tests, PostgreSQL connections, schema
installation/reset, formatting commands and Git operations. Codex may create
or edit tests and documentation but **must not execute anything**.

For each bounded assignment, Codex's final report must identify:

1. Exact files changed.
2. Acceptance criteria addressed and deferred.
3. Tests written (not executed).
4. Any concrete unresolved blocker.
5. Manual verification steps for the owner.
6. Explicit confirmation that no commands or Git operations were executed.

Do not describe a partial implementation report as iteration completion.

## Reference files

- Repository root: `AGENTS.md`, `.editorconfig`
- `docs/ProjectContext.md`
- `docs/11_Iteration10B_PersistentAssessmentServices.md`
- `src/Gradivo.Infrastructure/Assessments/PersistentAssessmentService.cs`
- `src/Gradivo.Application/Assessments/IPersistentAssessmentService.cs`
- `src/Gradivo.Application/Assessments/AssessmentQuestionSnapshot.cs`
- `database/schema/001_initial_schema.sql`
- `database/README.md`

Repository paths and file names should be verified in the actual working tree.
