# Gradivo — Iteration 12A.1 Assessment Content

**Status:** Prepared for owner review and validation  
**Date:** 2026-11-16

## Purpose

Expand the reviewed German A1.1 diagnostic catalogue from 12 to 36 questions
to reduce avoidable repetition between assessment sessions. This is curriculum
content, not a claim of CEFR certification or a change to the assessment
engine.

## Catalogue shape

| Question type | Existing | Added | Total |
| --- | ---: | ---: | ---: |
| Multiple choice | 6 | 12 | 18 |
| Fill in the blank | 6 | 12 | 18 |
| **Total** | **12** | **24** | **36** |

Every existing German A1.1 grammar topic has four associated questions after
the addition:

- Personal pronouns
- Regular verbs in the present tense
- `sein` in the present tense
- `haben` in the present tense
- Basic declarative word order
- Basic questions
- Noun gender and articles
- Basic nominative singular
- Basic negation

## Implementation boundary

`database/content/004_german_a11_additional_questions.sql` is additive. It
uses stable identifiers, maps each question to the existing A1.1 level and one
existing grammar topic, and checks that all 24 new questions and their mappings
exist before committing.

`database/apply.sh` applies the script after the established content scripts
for a clean install, and recognizes the first new question when upgrading an
existing known Gradivo database.

No schema, question type, grader, learner-facing score, CEFR certification
claim or historical assessment snapshot is changed by this slice.

## Owner validation

Before accepting 12A.1, the project owner should:

1. Review the German prompts, distractors, accepted answers and explanations.
2. Apply the content using the established local installer to the intended
   development database.
3. Confirm the database reports 18 questions of each supported type.
4. Build the application and run the applicable test suite.
5. Run representative authenticated and guest assessments to confirm the
   catalogue is reachable while existing saved sessions retain their snapshots.
