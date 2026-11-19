# Gradivo — Iteration 12 Completion

**Completed:** 2026-11-18  
**Status:** Accepted by the project owner  
**Milestone:** Integrated Learner Progress and Diagnostic Diversity

## Product boundary

Gradivo continues to use CEFR only as a curriculum reference. The assessment,
progress and vocabulary experiences help learners identify what to study next;
they do not certify proficiency, award a level, issue a certificate or produce
a combined mastery score.

## Delivered scope

### Assessment content and diagnostic variety

- The reviewed German A1.1 question bank now contains 36 questions: 18
  multiple-choice and 18 fill-in questions.
- The nine existing grammar topics each have four mapped questions.
- Question content is maintained in
  `database/content/002_german_a11_questions.sql`; the former separate
  additional-question script is not part of the current installer.
- Questions link to the A1.1 vocabulary catalogue through
  `database/content/003_german_a11_vocabulary.sql`.
- Guest and authenticated assessments select up to 20 questions randomly while
  first preserving topic coverage. Authenticated sessions snapshot their
  selected content, so later source edits do not change in-progress or
  historical assessments.
- Fill-in prompts state what is expected, and their underscores no longer imply
  the length of an answer.
- Feedback supplies the question explanation for both guest and authenticated
  journeys.

### Integrated learner progress and assessment review

- Authenticated learners have an integrated Progress view with assessment and
  vocabulary activity kept distinct.
- Navigation exposes Progress, vocabulary and saved assessment results.
- Assessment progress measures completed answers rather than the question being
  displayed: question 1 of 20 begins at 0%, and 5% is shown after one answer.
- Saved-result cards identify correct and incorrect answers with text, icon and
  green/red presentation. They also show the correct answer from the immutable
  question snapshot.
- Account settings use the existing Identity capabilities for profile, email
  and password changes, including real-time password requirement feedback.

### Vocabulary continuity and focused practice

- Vocabulary search filters as the learner types, and topic/familiarity filters
  operate on the catalogue.
- Assessment feedback identifies the associated vocabulary without taking the
  learner away from the assessment.
- The learner vocabulary record now keeps an independent
  `is_practice_priority` flag alongside familiarity. A word can therefore be
  marked for practice without changing its self-assessed familiarity.
- Authenticated learners can add or remove a word from practice on the
  Vocabulary page and immediately after an assessment response.
- Vocabulary practice selects priority words first, then words still being
  learned, with random ordering inside those groups to avoid unnecessary
  repetition in a session.
- Visitors can see assessment vocabulary feedback and are told that an account
  is required to keep personal records.

## Data and compatibility decisions

- `database/schema/004_learner_vocabulary_inventory.sql` remains the
  authoritative local schema script for learner vocabulary records. It now
  creates the `is_practice_priority` column and its supporting index; no
  additional migration script was introduced.
- Assessment snapshot vocabulary data is optional. Existing saved sessions
  remain readable; they simply have no stored vocabulary recommendation.
- Correct-answer review is derived from the question configuration already held
  in each saved snapshot, so it also works for historical sessions.

## Owner validation and acceptance

The project owner manually verified the assessment, guest feedback, progress,
vocabulary filtering, priority practice, authenticated results and result
review journeys. The owner confirmed the outcomes and committed the completed
changes.

## Deferred refinement

Cross-session question-repeat avoidance is deliberately deferred. Selection
currently prevents unnecessary repeats within one assessment and provides
topic coverage, but does not yet use a learner's previous assessment history
to deprioritize recently seen questions. This is a candidate for Iteration 13,
not a blocker for Iteration 12 acceptance.
