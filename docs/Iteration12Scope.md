# Gradivo — Iteration 12 Scope

**Status:** Approved planning scope  
**Date:** 2026-11-16

## Objective

Make learner progress easier to understand across the existing assessment and
vocabulary experiences, while improving the variety of the German A1.1
diagnostic assessment.

## Product position

Gradivo is a language-competency assessment and diagnostic support product. It
uses CEFR as a curriculum reference only. It does not certify proficiency,
award a CEFR level, issue certificates or make official-language-level claims.

Assessment evidence and vocabulary familiarity have different meanings:

| Signal | Meaning | Must not be represented as |
| --- | --- | --- |
| Assessment result | Responses to a saved diagnostic session | Certification or proof of a CEFR level |
| Vocabulary state | Learner-recorded familiarity with a catalogue item | Independently verified knowledge or mastery |
| Integrated progress view | A navigational view of the learner's activity and next actions | A combined score or proficiency calculation |

## Included outcomes

### Assessment variety

- Add reviewed German A1.1 questions using only MultipleChoice and FillBlank.
- Retain curriculum-topic mapping and existing question-configuration rules.
- Improve assignment selection so it preserves coverage and reduces unnecessary
  learner-specific recent repetition when the approved question bank permits.
- Preserve snapshot-based evaluation and the guest/persistent-flow separation.

### Integrated progress

- Give authenticated learners a single, understandable entry point for
  assessment history/activity and vocabulary inventory/practice activity.
- Present the two data sources side by side without conflating their meaning.
- Offer safe next actions rather than a mastery judgment.
- Keep the interface mobile-first and accessible.

### Vocabulary-practice continuity

- Prioritize words with no personal state or a Learning state.
- Avoid needless repeats during one practice flow.
- Keep inventory filtering and an explicitly chosen personal state visible and
  understandable after an update.

## Explicitly excluded

- CEFR certification, CEFR-level award, certificates, badges or official
  proficiency claims.
- A composite learner score, mastery percentage, ranking or dashboard-based
  level calculation.
- New language levels, languages, question types, adaptive assessment or AI
  grading.
- Verb-conjugation engine or unreviewed curriculum expansion.
- Changes to the guest assessment journey unless a later assignment explicitly
  requires them.

## Delivery slices

1. **12A.1 — Reviewed content:** agree and add the expanded A1.1 question bank.
2. **12A.2 — Selection:** implement diversified selection and focused coverage
   for historical repetition and snapshot preservation.
3. **12B — Progress view:** implement the learner-safe integrated read model
   and UI.
4. **12C — Practice continuity:** refine vocabulary practice and state-update
   feedback.
5. **12D — Acceptance:** review copy, documentation, accessibility and manual
   verification outcomes.

## Acceptance principles

- No learner-facing copy may imply certification or a formally attained CEFR
  level.
- Historical assessment outcomes remain tied to immutable saved snapshots.
- The dashboard keeps assessment evidence separate from learner-recorded
  vocabulary familiarity.
- Changes retain learner ownership boundaries and do not expose answer keys or
  raw snapshots.
- All implementation slices include focused tests where code behaviour changes;
  the project owner runs builds, tests and database operations.
