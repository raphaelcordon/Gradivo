# Gradivo — Current Iteration

**Updated:** 2026-11-24  
**Active milestone:** Iteration **13 — Learning Path and Evidence Foundation**  
**Status:** **IN PROGRESS**  
**Current work:** Complete the Learning Path evidence projection and Overview
experience, including the separate vocabulary-familiarity measurement.

> The project owner has authorised the Iteration 13 evidence-foundation work.
> Codex may edit repository files in its assigned scope. The project owner runs
> all builds, tests, database operations and Git commands.

## Iteration 13 evidence foundation

The Learning Path / Overview strategy is recorded in
[13_LearningPathOverviewStrategy.docx](13_LearningPathOverviewStrategy.docx).
The first implementation slice establishes a credible question bank and
balanced assessment sampling before any learner-facing competency state is
introduced.

- The planned expansion will update the existing
  `database/content/002_german_a11_questions.sql` in place: two additional
  proposed questions for each of the nine existing German A1.1 grammar topics,
  giving a target bank of 54 questions. Their vocabulary links will be updated
  in the existing `database/content/003_german_a11_vocabulary.sql`.
- Both guest and authenticated assessment journeys select up to 18 questions.
  Where the bank has sufficient coverage, selection takes two questions per
  grammar topic before randomising presentation order.
- The question script is designed for the current local-only database lifecycle:
  it may be revised in place, then applied through a clean local rebuild. It is
  not an immutable deployed-database migration.
- Assessment-session snapshots remain authoritative for already-created
  authenticated sessions; the source bank only affects newly created sessions.

Owner review is required for the new German prompts, distractors, accepted
answers, vocabulary links and database application before this slice can be
accepted. The Learning Path query service and its first Overview consumer are
implemented as a derived read path; learner-state rules remain an MVP rule to
be validated before this slice is accepted.

The A1.1 Learning Path projects its existing vocabulary curriculum as five
topic branches with factual word counts and learner-recorded vocabulary
familiarity. The vocabulary roll-up is calculated from the existing
word-by-word `NotYetKnown`, `Learning` and `Confident` records at read time;
it is not stored as a progress aggregate. A topic is `Not yet known` when no
word is marked Learning or Confident, `Learning` when there is activity but
fewer than 75% of its words are Confident, and `Confident` at 75% or more.
This remains deliberately distinct from assessment-derived competency evidence:
it is labelled as a self-assessment and does not claim demonstrated grammar
competence or CEFR achievement.

Focused PostgreSQL integration coverage for the Learning Path projection has
been added. It verifies guest evidence omission, the MVP evidence-state
thresholds, immutable snapshot-topic attribution, current-stage precedence and
vocabulary familiarity roll-ups. The project owner must run the test suite
before recording an acceptance result.

## Iteration 12 acceptance

Iteration 12 — Integrated Learner Progress and Diagnostic Diversity — is
accepted by the project owner. The completed scope, product decisions,
validation record and deliberately deferred cross-session repeat-avoidance
refinement are recorded in [Iteration12Completion.md](Iteration12Completion.md).

The historical planning material below is retained for context. Its references
to a separate `004_german_a11_additional_questions.sql` script are superseded:
the reviewed 36-question A1.1 bank is maintained in
`database/content/002_german_a11_questions.sql`, with question-to-vocabulary
links in `database/content/003_german_a11_vocabulary.sql`.

## Iteration 12 approved direction

Iteration 11 is complete. Iteration 12 joins two related product needs without
turning Gradivo into a certification product or a general mastery platform:

1. Increase the useful variety of the German A1.1 diagnostic assessment.
2. Give authenticated learners one clear view of their assessment and
   vocabulary activity.

### CEFR language and product boundary

Gradivo uses CEFR only as a **curriculum reference**. It helps learners
understand the expectations of a curriculum stage, interpret diagnostic
responses and identify what to study next. Gradivo does not certify
proficiency, award a CEFR level, issue a certificate, or replace an official
assessment.

This boundary applies to assessment results, vocabulary views, dashboards,
calls to action and any future learner-facing copy. Do not derive or display a
combined proficiency score, CEFR-achievement badge, official-level claim or
certificate from assessment responses or learner-recorded vocabulary states.

### 12A — Assessment content and diagnostic variety

- Expand the reviewed German A1.1 question bank using the existing supported
  question types: MultipleChoice and FillBlank.
- Keep the work editorially reviewed and mapped to the existing curriculum
  topics; do not silently add language levels, question types or certification
  claims.
- Design selection so a session maintains topic coverage while avoiding
  unnecessary recent repeats for the same learner when sufficient eligible
  content exists.
- Preserve immutable question snapshots: later source-content changes must not
  alter completed or in-progress historical sessions.

Changing randomization alone cannot solve repetition while the available bank
contains only twelve questions. Content expansion and selection behaviour are
therefore complementary, independently reviewable assignments.

### 12B — Integrated learner progress view

- Add an authenticated learner-facing progress view that places assessment
  activity and vocabulary activity together while retaining their distinct
  meanings.
- Assessment information may include session activity, historical results and
  diagnostic topics covered. Vocabulary information may include catalogue
  counts, learner-recorded familiarity states and practice activity.
- Provide clear, non-certifying next actions, such as resuming an assessment,
  reviewing a historical diagnostic result or continuing words marked as
  learning.
- Do not collapse these signals into a single score, mastery percentage or
  claimed language level.

### 12C — Vocabulary-practice continuity

- Refine the existing independent practice flow to favour items with no
  learner-recorded state or a Learning state.
- Avoid unnecessary repetition within a practice session.
- Make explicit state changes and return to the filtered inventory clear and
  accessible on small screens.

### Recommended implementation sequence

1. **12A.1:** define the expanded reviewed question content and its topic
   coverage.
2. **12A.2:** implement and test diversified learner-safe question selection
   against the approved content.
3. **12B:** implement the integrated progress read model and learner view.
4. **12C:** refine vocabulary-practice continuity and accessibility.
5. **12D:** reconcile learner-facing language, documentation and acceptance
   checks across the completed work.

Each assignment remains bounded. The project owner must explicitly authorize
the next implementation assignment before source, schema or content changes.

### 12A.1 implementation record

The reviewed-content expansion has been prepared in
`database/content/004_german_a11_additional_questions.sql`. It adds 24 German
A1.1 questions to the original 12, for a total catalogue of 36: 18
MultipleChoice and 18 FillBlank. Each of the nine existing grammar topics now
has four mapped questions. The additive installer recognizes and applies the
new content for an existing recognized Gradivo database.

This record does not establish that the script has been applied or validated.
The project owner must review the pedagogy, apply the content to the intended
database, and run the relevant build and test checks before accepting 12A.1.

### 12A.2 implementation record

Both assessment journeys now select a random set of up to 20 eligible German
A1.1 questions. Guest assessments keep that selection only for the current
browser session. Authenticated assessments snapshot the selected questions at
session creation, so a returning learner receives the same saved set and later
catalogue changes do not alter it. When fewer than 20 eligible questions exist,
the available questions are used.

The guest feedback view now evaluates and displays the question explanation
instead of rendering the literal text `guestQuestion.Explanation`.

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
