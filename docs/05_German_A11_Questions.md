# German A1.1 question review

This proposal contains twelve server-evaluated exercises: six multiple-choice questions and six fill-in-the-blank questions. All questions belong to language `de`, level `A1.1`, and one primary existing German grammar topic. It does not create learner attempts or any learner-facing flow.

| Order | ID suffix | Topic | Type | Prompt | Options or accepted answer | Case-sensitive | Explanation |
| ---: | --- | --- | --- | --- | --- | --- | --- |
| 10 | `101` | Personal pronouns | Multiple choice | `___ heiße Anna.` | `Ich` ✓; `Du`; `Er` | N/A | First-person singular uses *ich*. |
| 20 | `102` | Present-tense regular verbs | Multiple choice | `Wir ___ Deutsch.` | `lerne`; `lernst`; `lernen` ✓ | N/A | *Wir* takes the regular `-en` ending. |
| 30 | `103` | *sein* | Multiple choice | `Ich ___ Maria.` | `bin` ✓; `bist`; `sind` | N/A | First-person singular of *sein*. |
| 40 | `104` | *haben* | Multiple choice | `Er ___ ein Buch.` | `habe`; `hast`; `hat` ✓ | N/A | Third-person singular of *haben*. |
| 50 | `105` | Declarative word order | Multiple choice | `Choose the grammatically correct sentence.` | `Heute ich lerne Deutsch.`; `Heute lerne ich Deutsch.` ✓; `Heute Deutsch ich lerne.` | N/A | The finite verb occupies the second position. |
| 60 | `106` | Noun gender and articles | Multiple choice | `___ Mann heißt Paul.` | `Der` ✓; `Die`; `Das` | N/A | *Mann* is masculine nominative singular. |
| 70 | `107` | Present-tense regular verbs | Fill blank | `Complete using the present-tense form of kommen: Ich ___ aus Zürich.` | `komme` | No | *Ich* takes the regular `-e` ending. |
| 80 | `108` | *sein* | Fill blank | `Du ___ mein Freund.` | `bist` | No | Second-person singular of *sein*. |
| 90 | `109` | *haben* | Fill blank | `Complete using the present-tense form of haben: ___ du Geschwister?` | `Hast` | No | A yes/no question begins with the finite verb. |
| 100 | `110` | Basic questions | Fill blank | `___ heißt du?` | `Wie` | No | *Wie* asks for a name. |
| 110 | `111` | Basic nominative singular | Fill blank | `Complete using the definite article: ___ Kind spielt.` | `Das` | No | *Kind* is neuter; its nominative singular definite article is *das*. |
| 120 | `112` | Basic negation | Fill blank | `Negate using kein: Ich habe ___ Zeit.` | `keine` | No | *Keine* negates the feminine noun *Zeit*. |

Multiple-choice options are listed in the content script and provide one unambiguous correct response in each prompt. Fill-in-the-blank questions intentionally have one accepted answer each and all use `CaseSensitive = false`. Capitalization is not an incidental learning objective in this first A1.1 set, including sentence-initial answers. The evaluator trims outer whitespace, preserves internal whitespace and punctuation, and uses ordinal comparisons. It does not accept spelling variants, `ß`/`ss` substitutions, translations, or synonyms unless they are explicitly listed.

Question `111` assesses the nominative singular form of the neuter definite article. Its overlap with the noun-gender-and-articles topic is intentional: gender supplies the form selection, while the question's primary curriculum association is the nominative singular use of that form.

The exercises focus on short, restricted sentences so deterministic automatic evaluation remains educationally fair. They intentionally defer free-text production, translation, multi-topic weighting, partial credit, adaptive sequencing, question attempts, answer-submission APIs, and presentation models. Future client-facing code must not expose `CorrectOptionId` or `AcceptedAnswers` before an answer has been evaluated; the complete configuration remains trusted server-side data.

## Manual review and application

Review the script and confirm the target before any write:

```bash
sed -n '1,360p' database/content/002_german_a11_questions.sql
psql "$GRADIVO_DATABASE_URL" -Atc 'SELECT current_database(), current_user;'
```

After educational and technical approval, apply the content script once:

```bash
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 \
  -f database/content/002_german_a11_questions.sql
```

Inspect the stored question records, type values, relationships, and JSONB configurations without modifying data:

```bash
psql "$GRADIVO_DATABASE_URL" -P pager=off -c "
SELECT q.sort_order, q.question_type, q.prompt, q.configuration,
       ll.code AS level_code, gt.code AS grammar_topic_code
FROM question q
JOIN question_level ql ON ql.question_id = q.id
JOIN language_level ll ON ll.id = ql.language_level_id
JOIN question_grammar_topic qgt ON qgt.question_id = q.id
JOIN grammar_topic gt ON gt.id = qgt.grammar_topic_id
JOIN language l ON l.id = q.language_id
WHERE l.code = 'de' AND ll.code = 'A1.1'
ORDER BY q.sort_order, gt.code;"
```

The expected result is twelve published questions: six `question_type = 1` and six `question_type = 2`, each with one A1.1-level and one grammar-topic relationship. Confirm the JSONB property names and option identifiers with the existing `Question.GetQuestionConfiguration()` helper before exposing any question configuration to future presentation code.

The evaluator and its tests are database-independent:

```bash
dotnet build
dotnet test tests/Gradivo.Application.UnitTests/Gradivo.Application.UnitTests.csproj --no-restore
```

No PostgreSQL test fixture or test database is required. The existing opt-in read-only curriculum check verifies the curriculum service, but it does not load or evaluate questions.
