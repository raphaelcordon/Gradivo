# Gradivo — Project Handoff and Frontend Context

**Prepared:** 24 October 2026  
**Coverage:** Development decisions and outcomes through Iteration 07; transition into Iteration 08  
**Intended audience:** A separate Gradivo Project conversation dedicated to frontend architecture, UX, visual identity, and Blazor implementation  
**Status:** Reference summary of this project's discussion. Read it alongside the latest repository source code and SQL schema, which remain authoritative for implementation details.

---

## 1. Executive summary

Gradivo is a German language-learning application under development in **.NET 10, Blazor Interactive Server, and PostgreSQL**, organized as a modular monolith with a strict **database-first** persistence strategy. The project has progressed through its infrastructure, curriculum, and basic question-evaluation stages. The next milestone, **Iteration 08**, will implement the **first learner-facing experience** in Blazor.

At the end of Iteration 07:

- The solution, domain foundation, database schema, EF Core scaffolding pipeline, dependency injection, and curriculum read services are in place.
- The development database contains the German language (`de`), one curriculum subdivision (`A1.1`, CEFR A1), nine grammar topics, and nine grammar-topic-to-level associations.
- The database also contains **12 German A1.1 exercises**, split into **six multiple-choice** and **six fill-in-the-blank** questions.
- A synchronous, stateless, database-independent question evaluator has been implemented in `Gradivo.Application`.
- The user reported that the evaluator's xUnit unit tests **all passed** in Rider. An earlier test-discovery problem was an IDE issue, not a missing `.sln` project reference.
- The user manually applied both content SQL scripts and confirmed the resulting records through read-only SQL. For the final question script, the user showed a query returning six rows of each question type. The SQL result does not independently demonstrate a complete end-to-end EF Core question retrieval/evaluation round trip; that is work for the next iteration.
- No functional learner-facing question UI, question retrieval service, learner attempt persistence, authentication, adaptive learning, or mastery computation was implemented in these iterations.

**Central handoff decision:** Before starting Iteration 08 implementation, the user wants a **separate discussion focused on frontend UX and visual style**. No final color palette, typography, navigation, component system, design references, or visual identity has yet been selected in this conversation. A previous assistant rendered illustrative interactive exercise mockups in chat; those were **not** actual Gradivo code or an approved visual specification.

---

## 2. Product vision and boundaries

### 2.1 Current product direction

Gradivo is a learning platform whose educational content is organized around languages, curriculum levels, reusable grammar topics, and questions. The currently populated content is a small foundational German A1.1 slice, deliberately narrower than an entire A1 course. The architecture anticipates future levels, other question formats, learner attempts, and eventual mastery tracking, but these features have not been delivered.

The product experience currently envisioned for Iteration 08 is a first **playable German A1.1 exercise flow**:

1. Retrieve the existing twelve exercises from PostgreSQL.
2. Present one question at a time in Blazor.
3. Support both multiple-choice selection and fill-in-the-blank text entry.
4. Submit each response to the existing trusted server-side evaluator.
5. Show whether the response was correct and provide relevant explanation/feedback.
6. Proceed to the next question.

This is a **proposed minimum scope**, not yet a signed-off detailed frontend specification. Open decisions include question sequencing, retries, feedback presentation, persistence policy, navigation, mobile layouts, and UI styling.

### 2.2 Avoid unnecessary product expansion

Prior iterations deliberately avoided implementing entire adjacent systems prematurely. Particularly relevant for the frontend work: do not introduce login, profiles, adaptive question selection, long-term mastery algorithms, answer history persistence, free-text/translation grading, or administrative CMS features by default. Their inclusion must be explicitly decided and scoped.

---

## 3. Technology and solution structure

### 3.1 Stack

- **Runtime / language:** .NET 10, C#.
- **Frontend:** Blazor **Interactive Server**, housed in `Gradivo.Web`.
- **Database:** PostgreSQL.
- **Data access:** EF Core through a database-first scaffolding workflow.
- **Testing:** xUnit in a database-independent application unit-test project.
- **Architecture:** Modular monolith separated into domain, application, generated data access, infrastructure, and web/presentation projects.

### 3.2 Projects

```text
Gradivo/
├── src/
│   ├── Gradivo.Domain/
│   ├── Gradivo.Application/
│   ├── Gradivo.Data/
│   ├── Gradivo.Infrastructure/
│   └── Gradivo.Web/
├── tests/
│   └── Gradivo.Application.UnitTests/
├── database/
│   ├── schema/
│   │   └── 001_initial_schema.sql
│   ├── content/
│   │   ├── 001_german_a11_foundation.sql
│   │   └── 002_german_a11_questions.sql
│   ├── scaffold.sh
│   └── README.md
└── docs/
    ├── 04_German_A11_CurriculumFoundation.md
    └── 05_German_A11_Questions.md
```

The location/naming of other existing documents and test files should be checked in the current repository. Above names reflect the discussed files, not an exhaustive manifest.

### 3.3 Layer responsibilities

**`Gradivo.Domain`** contains base entities, enums, and the existing question JSON configuration model, including `QuestionConfiguration` and `QuestionOption`.

**`Gradivo.Application`** contains application-facing contracts, DTOs, educational evaluation logic, and dependency injection registration. This layer is not permitted to rely on a database to evaluate a response.

**`Gradivo.Data`** contains database-first EF Core generated entities and DbContext. Files under `src/Gradivo.Data/Generated` are **generated and must not be hand-edited**. Re-scaffolding is controlled by the user.

**`Gradivo.Infrastructure`** implements database-backed services and registers them with dependency injection. The existing curriculum query implementation lives here.

**`Gradivo.Web`** is the Blazor host and the future learner-facing presentation layer. It should call application/infrastructure services, not reproduce grammar-evaluation logic in UI components.

### 3.4 Database-first rules

- `database/schema/001_initial_schema.sql` is the structural source of truth. The initial schema comprises **15 PostgreSQL tables**.
- Do not introduce EF Core migrations as a substitute for modifying the authoritative SQL schema.
- Do not manually modify generated EF Core entity code.
- Regeneration uses `database/scaffold.sh` and existing custom T4 conventions, including base-entity and enum mapping.
- Educational reference data lives in versioned, reviewed SQL files under `database/content/`.
- Content insertion is **manual and explicitly approved**. Application startup must not silently seed or change these records.
- Scripts should use deterministic stable IDs, transactions, and conservative conflict handling. When existing records conflict with reviewed content, fail rather than quietly overwriting them.

### 3.5 Selected enums

```csharp
public enum QuestionType : short
{
    MultipleChoice = 1,
    FillBlank = 2,
    FreeText = 3,
    Translation = 4
}
```

`CefrLevel`: A1=1, A2=2, B1=3, B2=4, C1=5, C2=6.  
`LearningStatus`: Introduced=1, Developing=2, Expected=3.

`FreeText` and `Translation` are reserved enum values and not yet evaluable question formats.

---

## 4. Iteration history and confirmed status

| Iteration | Scope | Outcome |
|---|---|---|
| 00 | Solution foundation | Established project structure |
| 01 | Domain foundation | Base entities, enums, basic domain contracts |
| 02 | PostgreSQL schema | Database-first initial 15-table schema |
| 03 | EF Core scaffolding | Generated DbContext/models and custom scaffolding conventions |
| 04 | Persistence infrastructure | Database DI, connection handling, JSONB/enum mapping, opt-in connectivity checking |
| 05 | Curriculum read-only application layer | Query contract, DTOs, Infrastructure implementation, DI, optional read-path verification |
| 06 | First German A1.1 curriculum content | German language, A1.1 level, nine grammar concepts/assignments; manually inserted and verified |
| 07 | Question evaluation and first German exercises | Pure evaluator, xUnit tests, 12 reviewed question records; manually inserted and question-type counts verified |
| **08** | **First Blazor learner experience** | **Not started; frontend UX and UI design to be discussed first** |

### 4.1 Iteration 05: important testing-policy correction

An initial iteration produced undesirable database-dependent tests that created extra PostgreSQL databases (named `gradivo_curriculum_test` and `gradivo_curriculum_empty_test`). The user rejected this complexity. The implementation was subsequently corrected: those integration tests and fixtures were removed, and the project now has a **database-independent** `Gradivo.Application.UnitTests` xUnit project. At that point it was intentionally empty because actual EF queries are not usefully unit tested without a database.

Instead, the project offers explicitly enabled **read-only** startup verifications:

```bash
Database__VerifyConnectivityOnStartup=true \
Database__VerifyCurriculumReadPathOnStartup=true \
dotnet run --project src/Gradivo.Web
```

`Database__VerifyConnectivityOnStartup` enables a connection check (e.g. `SELECT 1`); `Database__VerifyCurriculumReadPathOnStartup` exercises the three curriculum reads. Both are optional, non-seeding checks, not integration-test infrastructure. The user previously ran them successfully (before content population). This mechanism verifies query execution but does not prove all returned data is correct.

A development log once showed an HTTPS redirect-port warning; it was considered a non-blocking local configuration warning, not a curriculum/database failure.

### 4.2 Iteration 06: actual database verification

The user connected manually to the existing `gradivo` database and confirmed the active user. Then they applied `database/content/001_german_a11_foundation.sql` and saw:

```text
BEGIN
INSERT 0 1
INSERT 0 1
INSERT 0 9
INSERT 0 9
DO
COMMIT
```

A subsequent read-only query returned exactly nine German A1.1 grammar topics. This confirms the first content script was applied and persisted.

### 4.3 Iteration 07: actual validation and database verification

Codex implemented the evaluator and test suite. The user initially could not see tests in Rider even though `Gradivo.Application.UnitTests` was present in the solution with build configurations. This was an **IDE test-discovery issue**; the user resolved it and then reported **all tests passed**.

The user also applied the revised question-content script to their database and reported this read-only verification result:

```text
 question_type | question_count
---------------+---------------
             1 |              6
             2 |              6
(2 rows)
```

This verifies the intended six/six distribution attached to German A1.1. It should not be overstated as an already-tested frontend workflow or runtime deserialization/evaluation integration.

---

## 5. Curriculum model and Iteration 06 content

### 5.1 Curriculum read service

`ICurriculumQueryService` is an application-layer interface with these methods:

```csharp
Task<IReadOnlyList<LanguageDto>> GetLanguagesAsync(
    CancellationToken ct = default);

Task<IReadOnlyList<LanguageLevelDto>> GetLanguageLevelsAsync(
    Guid languageId,
    CancellationToken ct = default);

Task<IReadOnlyList<GrammarTopicDto>> GetGrammarTopicsAsync(
    Guid languageId,
    Guid languageLevelId,
    CancellationToken ct = default);
```

`CurriculumQueryService` in Infrastructure uses EF Core `AsNoTracking`, projections to DTOs (not persistence entities), asynchronous queries, cancellation tokens, published/unarchived filtering, proper language/level relationships, and deterministic ordering. The application-facing contract does not leak EF entities.

### 5.2 First German records

- Language code: `de`.
- Language name: `German`.
- Language `sort_order`: `10`.
- Level code: `A1.1`.
- Level display name: `German A1.1`.
- CEFR A1 stored as `SMALLINT 1`.
- Level sequence: `10`.
- Both records published and not archived.

There is **no A1.2 or higher level content yet**.

### 5.3 Nine reusable grammar concepts

| Sort order | Topic code | Topic | Learning status | Priority | Target mastery |
|---:|---|---|---|---:|---:|
| 10 | `personal-pronouns` | Personal pronouns | Expected | 1 | 0.90 |
| 20 | `present-tense-regular-verbs` | Regular verbs in the present tense | Expected | 1 | 0.75 |
| 30 | `sein-present-tense` | *sein* in the present tense | Expected | 1 | 0.85 |
| 40 | `haben-present-tense` | *haben* in the present tense | Expected | 1 | 0.85 |
| 50 | `declarative-word-order` | Basic declarative word order | Developing | 1 | 0.70 |
| 60 | `basic-questions` | Basic questions | Developing | 2 | 0.65 |
| 70 | `noun-gender-and-articles` | Noun gender and articles | Introduced | 2 | 0.60 |
| 80 | `nominative-singular` | Basic nominative singular | Expected | 1 | 0.75 |
| 90 | `basic-negation` | Basic negation | Developing | 2 | 0.65 |

**Concept vs. level assignment:** `grammar_topic` identifies a **reusable language-level-independent grammar concept**; `grammar_topic_level` associates it with A1.1 and specifies learning status, priority, and target mastery. Future levels should reuse existing topic identities rather than duplicating topics with level-specific codes.

There are currently no parent-topic relationships, deliberately: the initial slice does not need a hierarchy.

**Interpretation of statuses:** Expected = reliable use in the narrow target context; Developing = guided practice required; Introduced = recognition and limited use enough for now. The mastery targets are initial configuration values, not proven empirical thresholds or an already-working mastery algorithm.

---

## 6. Question data model and application evaluation

### 6.1 Question persistence and relationships

Relevant tables include:

- `question`: language, prompt, explanation, question type, JSONB configuration, ordering, publication/archival state.
- `question_level`: many-to-many association of questions with curriculum levels.
- `question_grammar_topic`: association of questions with grammar concepts, including a weight.
- `question_attempt`: exists in the schema but **has not been wired into a learner flow**.

For the initial twelve exercises, each question has one `de` language reference, one A1.1 level association, and one **primary** grammar-topic association. The DB can support multiple grammar topics per question, but this first slice does not use them.

**Assessment-target rule:** Associate a question with the concept it **actually tests**, not every grammatical feature incidental to the example sentence. This will matter when designing future mastery algorithms.

### 6.2 Existing JSON configuration contract

The existing domain-side configuration shape is:

```csharp
public sealed class QuestionConfiguration
{
    public List<QuestionOption>? Options { get; set; }
    public Guid? CorrectOptionId { get; set; }
    public List<string>? AcceptedAnswers { get; set; }
    public bool CaseSensitive { get; set; }
}

public sealed class QuestionOption
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Text { get; set; } = string.Empty;
}
```

JSONB properties in the content SQL use these exact PascalCase names: `Options`, `CorrectOptionId`, `AcceptedAnswers`, `CaseSensitive`. Questions have a `GetQuestionConfiguration()` helper on the domain side, and the next iteration should verify that the real persistence-to-configuration conversion behaves correctly before serving questions.

### 6.3 Evaluator files and public contract

Created in `Gradivo.Application/Questions/`:

- `IQuestionEvaluator.cs`.
- `QuestionEvaluator.cs`.
- `QuestionResponse.cs`.
- `QuestionEvaluationResult.cs`.
- `QuestionEvaluationExceptions.cs`.

Added unit tests in `tests/Gradivo.Application.UnitTests/QuestionEvaluatorTests.cs`. Registered evaluator as a singleton via `Gradivo.Application/DependencyInjection.cs`:

```csharp
services.AddSingleton<IQuestionEvaluator, QuestionEvaluator>();
```

Principal interface:

```csharp
public interface IQuestionEvaluator
{
    QuestionEvaluationResult Evaluate(
        QuestionType questionType,
        QuestionConfiguration configuration,
        QuestionResponse response);
}
```

Learner response types:

```csharp
public abstract record QuestionResponse;

public sealed record MultipleChoiceResponse(Guid? SelectedOptionId)
    : QuestionResponse;

public sealed record FillBlankResponse(string? SubmittedText)
    : QuestionResponse;
```

Evaluation result:

```csharp
public sealed record QuestionEvaluationResult(
    QuestionType QuestionType,
    bool IsCorrect,
    decimal Score);
```

Distinct failure types:

- `InvalidQuestionConfigurationException`: structurally invalid trusted question definition.
- `InvalidQuestionResponseException`: structurally invalid/incompatible learner response.
- `UnsupportedQuestionTypeException`: attempted evaluation of unsupported types, including FreeText/Translation.

**Do not flatten all errors into an ordinary incorrect result.** A learner giving a valid but wrong answer should receive normal incorrect feedback; corrupt question data and incompatible input must be dealt with separately by the UI/service boundary.

### 6.4 Deterministic evaluation behavior

**MultipleChoice (`QuestionType=1`)**:

- Requires at least two options with unique identifiers and nonempty text.
- Requires a correct option ID present in the options.
- Requires a valid selected option ID from that same list.
- Returns correct only when selected ID matches the configured correct option ID.

**FillBlank (`QuestionType=2`)**:

- Requires at least one nonempty accepted string.
- Requires a textual learner response of the correct response type.
- Trims leading/trailing whitespace from both submitted and accepted answers.
- Preserves internal whitespace, punctuation, umlauts, and `ß`.
- Uses `StringComparison.Ordinal` if `CaseSensitive=true`, otherwise `StringComparison.OrdinalIgnoreCase`.
- No AI, fuzzy matching, automatic synonym recognition, spelling corrections, or `ß`/`ss` equivalence.

**Scoring:** correct is exactly `1m` and incorrect is exactly `0m`, with no partial credit. The score uses `decimal`, compatible with `question_attempt` scoring precision.

**Current blank-response nuance:** A null text field causes an invalid-response error; an empty or whitespace-only non-null text response is treated as a valid incorrect answer. This was considered defensible and should become an explicit UI validation decision if changing that behavior.

### 6.5 Capitalization policy confirmed by the user

**For Iteration 07 and early A1.1 content, ignore capitalization unless capitalization is the actual learning objective.** The initial six FillBlank records therefore all use `CaseSensitive=false`, including sentence-initial forms such as `Wie`, `Hast`, and `Das`.

Do **not** remove case sensitivity from the engine. It is a per-question capability for future orthographic exercises. The UI should not mark `wie` as wrong solely for lowercase when the learner is being assessed on choosing a W-word.

---

## 7. Final twelve German A1.1 questions

The following table reflects the **final approved content** following multiple educational reviews and prompt corrections. All are intended as beginner-level German exercises with deterministic, restricted responses.

| Order | Question ID suffix | Primary grammar topic | Type | Final prompt | Approved answer | Options/notes |
|---:|---|---|---|---|---|---|
| 10 | 101 | Personal pronouns | Multiple choice | `___ heiße Anna.` | `Ich` | `Ich`, `Du`, `Er` |
| 20 | 102 | Regular present tense | Multiple choice | `Wir ___ Deutsch.` | `lernen` | `lerne`, `lernst`, `lernen` |
| 30 | 103 | *sein* present tense | Multiple choice | `Ich ___ Maria.` | `bin` | `bin`, `bist`, `sind` |
| 40 | 104 | *haben* present tense | Multiple choice | `Er ___ ein Buch.` | `hat` | `habe`, `hast`, `hat` |
| 50 | 105 | Declarative word order | Multiple choice | `Choose the grammatically correct sentence.` | `Heute lerne ich Deutsch.` | `Heute ich lerne Deutsch.`; `Heute lerne ich Deutsch.`; `Heute Deutsch ich lerne.` |
| 60 | 106 | Noun gender and articles | Multiple choice | `___ Mann heißt Paul.` | `Der` | `Der`, `Die`, `Das` |
| 70 | 107 | Regular present tense | Fill blank | `Complete using the present-tense form of kommen: Ich ___ aus Zürich.` | `komme` | Case-insensitive |
| 80 | 108 | *sein* present tense | Fill blank | `Du ___ mein Freund.` | `bist` | Case-insensitive |
| 90 | 109 | *haben* present tense | Fill blank | `Complete using the present-tense form of haben: ___ du Geschwister?` | `Hast` | Case-insensitive |
| 100 | 110 | Basic questions | Fill blank | `___ heißt du?` | `Wie` | Case-insensitive |
| 110 | 111 | Nominative singular | Fill blank | `Complete using the definite article: ___ Kind spielt.` | `Das` | Case-insensitive; overlaps noun-gender knowledge |
| 120 | 112 | Basic negation | Fill blank | `Negate using kein: Ich habe ___ Zeit.` | `keine` | Case-insensitive |

The **word-order** question was changed from `Heute ___ ich Deutsch.` (which mostly tested conjugation) to three full-sentence alternatives genuinely assessing verb placement.

The **nominative** question was changed from `___ ist mein Vater.` to `___ Kind spielt.` with an instruction to supply the definite article. It intentionally overlaps article/gender recognition but is assigned primarily to `nominative-singular`.

Prompts 107, 109, 111 and 112 were later clarified to name the required verb/article/negation target and avoid unfair rejection of other grammatical completions.

**Pedagogical caveat for future UX:** Some prompts are English instructions with German exercise fragments. This is how the reviewed database records currently exist. A future frontend may present the instructions and exercise visually as separate text blocks, but it should **not silently rewrite the stored prompt or assume structured fields that do not exist yet**. If localization or structured prompt segments become desirable, decide that separately.

---

## 8. SQL content management and validation rules

### 8.1 Curriculum content script

`database/content/001_german_a11_foundation.sql` inserts:

- 1 language (`de`).
- 1 language level (`A1.1`).
- 9 grammar-topic records.
- 9 grammar-topic-level associations.

Uses fixed reviewed UUIDs, explicit UTC timestamps, a transaction, and conflict checking. It has already been applied.

### 8.2 Question content script

`database/content/002_german_a11_questions.sql` inserts:

- 12 `question` records.
- 12 `question_level` rows.
- 12 `question_grammar_topic` rows.

The script went through several iterations before user approval. Initially its post-insert checks counted records within an ID range; this was found inadequate because an existing record with the same ID could contain different prompt text or correct-answer JSON. Codex revised the script to compare the **actual expected records** against stored rows using PostgreSQL `EXCEPT` and JSONB equality, including IDs, language, prompts, explanations, types, configuration, sort order, publication/archival status, and expected relationships (including effective weight `1`). This rejects conflicts and rolls back the transaction instead of silently accepting stale content.

The final correction synchronized revised prompt text in **both** the INSERT values and the expected-record CTE, and updated `docs/05_German_A11_Questions.md`.

The latest revision was reviewed and approved, then the user applied it to their local database and verified the 6+6 distribution. The actual repository SQL file should still be treated as the authoritative definition, not a retyped version from this report.

### 8.3 Connection detail and manual execution lessons

The user runs PostgreSQL locally and successfully connected using explicit TCP parameters:

```bash
psql -h localhost -p 5432 -U vrm -d gradivo
```

Earlier documentation demonstrated commands relying on `$GRADIVO_DATABASE_URL`, but that variable was not configured in the user's terminal; `psql` consequently tried a Unix socket at `/tmp/.s.PGSQL.5432` and failed. For instructions intended for this particular development environment, explicit `-h localhost -p 5432 -U vrm -d gradivo` has proved reliable. Do not hardcode credentials or expose passwords; the password is entered interactively.

The user also once accidentally appended a backslash that caused shell line continuation. Prefer short, unambiguous command blocks with explicit explanation of which commands display files and which execute SQL.

**`sed -n ...` only displays a file; it does not execute its SQL.** `psql ... -f database/content/...sql` executes it.

---

## 9. Security and server-side evaluation requirements for Blazor

This is the most important architectural requirement for the frontend implementation:

**Correct-answer metadata must remain trusted server-side data.**

The database-backed `QuestionConfiguration` includes `CorrectOptionId` and `AcceptedAnswers`. A future learner-facing question DTO or Blazor presentation state should include only data that learners are authorized to see before responding, such as:

- Stable question ID/reference.
- Prompt/instruction text.
- Question type.
- Multiple-choice options (IDs and text) when relevant.
- Ordering/progress context and any permissible educational hints.

It **must not expose** `CorrectOptionId`, `AcceptedAnswers`, or equivalent correctness metadata before evaluation. After submission, the application may return correctness and a suitable explanation, with clear rules for when to reveal the correct answer.

Blazor Interactive Server can keep sensitive objects in server-side execution, but UI component state, render output, JavaScript interoperability, and any later API/client DTOs must still respect this boundary. Avoid treating a full persistence entity or full domain configuration as a harmless presentation DTO.

**Do not reimplement the evaluator in Blazor components or JavaScript.** Send typed responses to `IQuestionEvaluator` through the appropriate server-side application service. UI controls should render questions and represent learner input, not contain the canonical grading rules.

For invalid stored configurations, distinguish between an internal content problem and a student's wrong answer; do not display a false "Incorrect" when the exercise definition is corrupted.

---

## 10. Iteration 08: agreed direction, not-yet-approved details

### 10.1 What is already decided

- **Yes, Iteration 08 begins actual learner-visible Blazor application development.** The web project exists, but the learning interface is not yet implemented.
- It should use the existing PostgreSQL content and existing `IQuestionEvaluator` rather than creating duplicate hardcoded exercise fixtures in the UI.
- A **question retrieval service** is missing and needs to be designed. It should follow the existing `Application` contract + `Infrastructure` EF Core query separation and not leak EF-generated entities to the Blazor UI.
- The initial user flow should be small and functional, centered on the twelve German A1.1 exercises.
- The user explicitly wants to **design/discuss UX and frontend styling before Codex implements Iteration 08**.
- The user will conduct this design discussion in another conversation within the same Gradivo project and will provide references/ideas later.

### 10.2 UX questions still open

- Entry point/navigation: where does the learner land, and how do they enter German A1.1?
- Question selection: fixed sort order, by topic, shuffled, or a guided path?
- Session boundaries: a fixed 12-question session, per-topic practice, or a smaller batch?
- Multiple-choice controls, keyboard access, focus states, and submission behavior.
- FillBlank input design and how to clearly display instructions versus sentence fragments.
- Feedback timing and layout: immediate after submit, optional explanations, showing correct answer, retries, disabling/changing the answer after submission.
- Progress indicators, previous/next behavior, completion summary, and restart behavior.
- What happens after refresh/navigation: ephemeral state vs attempt persistence.
- Accessibility, responsive mobile/tablet/desktop layout, motion, touch targets, error states, and loading states.
- Content language/localization of user-facing chrome/instructions.
- How to clearly handle unavailable content and invalid backend configuration without blaming learners.

### 10.3 Visual identity questions still open

- Brand direction (tone, visual motifs, personality).
- Color palette and contrast targets.
- Typography and type scale.
- Spacing rhythm, width constraints, card and surface treatment.
- Button/input/radio component styles and states.
- Navigation structure and iconography.
- Progress indicators, feedback visuals, and microinteractions.
- Dark/light mode expectations.
- Responsive breakpoints and layout behavior.
- Whether to use a CSS framework or hand-maintained design tokens/components (not decided in this conversation).

No visual theme, logo, illustrations, color hex values, frontend CSS library, or concrete UI layout has been approved here. The examples rendered in earlier chat messages were **illustrations**, not approved requirements or source artifacts.

### 10.4 Implementation guidance for later Codex prompt

Once the UX/UI design is agreed:

1. Define the smallest end-to-end user journey and screen/component boundaries.
2. Define a minimal design-token/component strategy based on approved references.
3. Add an application-layer query contract for learner-facing question reads.
4. Implement EF Core read operations in Infrastructure, filtering to published/unarchived appropriate content and valid curriculum associations, using cancellation and deterministic ordering as appropriate.
5. Keep answer metadata on the trusted server side; define safe presentation DTOs explicitly.
6. Connect input components to the existing typed learner-response contracts and evaluator.
7. Present useful correctness and explanation feedback without exposing correctness before submission.
8. Test the business logic without creating Postgres test databases or runtime seed dependencies.
9. Add loading/empty/error handling; confirm responsive and accessible interaction.
10. Defer attempts/auth/adaptive logic unless the user explicitly approves scope expansion.

**These are planning recommendations, not implemented work.**

---

## 11. Development workflow and non-negotiable Codex restrictions

The user repeatedly emphasized an unusually strict execution boundary for Codex:

**Codex is authorized to read, inspect, create, and edit files, but must not execute any terminal or shell commands whatsoever.** This restriction includes commands that would ordinarily be considered harmless.

Codex must NOT run:

```text
dotnet restore
dotnet build
dotnet test
dotnet run
dotnet ef
database/scaffold.sh
psql or other database operations
git status / git diff / git add / git commit / git push
package installation commands
any application launch, shell helper, or validation script
```

Codex must not access ignored local credentials, create new databases, apply schema/content SQL, or automatically seed development data. It must not claim tests/builds succeeded unless the **user** has run them and confirmed results. The user owns all terminal, database, build, test, scaffolding, and Git operations.

Typical collaboration pattern:

1. Discuss and agree on a focused iteration scope with ChatGPT.
2. Produce a precise Codex prompt stating allowed edits, architecture constraints, and the no-command rule.
3. Codex prepares source changes and reports them, without executing anything.
4. User shares changes or files for review.
5. ChatGPT reviews the implementation and any educational content.
6. User manually runs build/tests/SQL commands and shares results.
7. Confirm actual observed outcomes before marking the iteration complete.

For Iteration 08, this sequence should be preceded by a **frontend design discussion**.

---

## 12. Validation and test conventions

- Unit tests must be **database independent**; they should not require a PostgreSQL server, separate testing schema/database, credentials, or network.
- The evaluator is the canonical place to test validity of configuration, response shape, matching, and 0/1 scores.
- Application and UI integration with persisted questions will need a separate, proportionate verification plan, but do not resurrect the rejected test-database setup without explicit user approval.
- The existing startup read checks are opt-in and read-only.
- A successful `dotnet build`, xUnit run, SQL `COMMIT`, and query count each establish different facts. Do not conflate them with a fully functioning learner experience.

Manual commands used previously (the user runs these):

```bash
dotnet build --disable-build-servers

dotnet test tests/Gradivo.Application.UnitTests/Gradivo.Application.UnitTests.csproj

Database__VerifyConnectivityOnStartup=true \
Database__VerifyCurriculumReadPathOnStartup=true \
dotnet run --project src/Gradivo.Web
```

Tests can be run in Rider; its discovery is now working in the user's setup.

---

## 13. Source of truth and recommended Sources uploads

For a separate frontend-focused project chat, upload or retain access to:

**Core implementation**

- Current solution file and all relevant `*.csproj` files.
- `src/Gradivo.Web` (all existing components, routes, CSS, Program/DI/bootstrap files).
- `src/Gradivo.Application` (especially `Questions`, curriculum contracts/DTOs, and DI).
- `src/Gradivo.Infrastructure` (curriculum query and DI; current database access patterns).
- `src/Gradivo.Domain` (enums, question configuration and helper, core models).
- Relevant EF generated types/context from `Gradivo.Data` as read-only architecture reference.

**SQL and educational content**

- `database/schema/001_initial_schema.sql`.
- `database/content/001_german_a11_foundation.sql`.
- `database/content/002_german_a11_questions.sql` (the final revised version).
- `docs/04_German_A11_CurriculumFoundation.md`.
- `docs/05_German_A11_Questions.md` (the final revised version).
- `database/README.md`.

**Quality and project context**

- `tests/Gradivo.Application.UnitTests/QuestionEvaluatorTests.cs` and test `.csproj`.
- This handoff document.
- Any new frontend references, sketches, screenshots, or inspiration supplied by the user.

Treat this report as project history and decisions. **The actual repository code and current SQL schema override any shorthand, illustrative signatures, or paths in this report** if they differ. Do not assume the separate chat has successfully accessed a file merely because it is named here; confirm which Sources are actually present.

---

## 14. Recommended opening context for the new frontend conversation

> We are designing the UX and visual identity for Gradivo's first learner-facing Blazor Interactive Server experience, planned for Iteration 08. Iterations 00–07 are complete: the database contains German A1.1 curriculum data and 12 questions (six multiple choice, six fill blank); a tested, deterministic server-side question evaluator exists in `Gradivo.Application`. We have not implemented the learner UI or question retrieval service yet. Please treat the attached handoff, SQL, and code as context. Before writing Codex prompts, help establish our design direction, exercise flow, design tokens, component conventions, and responsive behavior. Preserve the database-first architecture and the requirement that Codex may edit files but must never execute any commands.

---

## 15. Important distinctions at handoff

**Completed and verified:** existing database setup, German A1.1 curriculum records, twelve stored questions, pure application evaluator, user-reported passing evaluator tests.

**Available but not yet sufficient for playing exercises:** Blazor web host, EF mappings, generic curriculum read service, domain JSON helpers.

**Not yet implemented:** safe learner-facing question retrieval/query service, exercise rendering, answer-submission UI flow, feedback/navigation, session state, attempts/mastery, authentication, adaptive logic, and visual design system.

**Decision pending by user:** what Gradivo should look and feel like. The next conversation is deliberately reserved for that topic before any Iteration 08 Codex implementation request.
