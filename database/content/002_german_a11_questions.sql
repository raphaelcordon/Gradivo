-- German A1.1 assessment bank.
-- This content script deliberately covers every A1.1 grammar topic four times:
-- two recognition questions and two guided-production questions. Each question
-- also points to the vocabulary item it practises, so assessment feedback can
-- later lead learners directly into relevant vocabulary practice.
--
-- Prerequisite: 001_german_a11_foundation.sql.
-- The question-to-vocabulary links are installed by 003_german_a11_vocabulary.sql,
-- after the referenced vocabulary items exist.
-- This is content only. It does not alter the schema or update existing records.

BEGIN;

CREATE TEMP TABLE reviewed_question_seed (
    id uuid PRIMARY KEY,
    prompt text NOT NULL,
    explanation text NOT NULL,
    question_type smallint NOT NULL,
    configuration jsonb NOT NULL,
    sort_order integer NOT NULL,
    grammar_topic_id uuid NOT NULL,
    vocabulary_item_id uuid NOT NULL,
    vocabulary_weight numeric(5,4) NOT NULL DEFAULT 1.0000
) ON COMMIT DROP;

INSERT INTO reviewed_question_seed (
    id, prompt, explanation, question_type, configuration, sort_order,
    grammar_topic_id, vocabulary_item_id, vocabulary_weight
)
VALUES
    -- Personal pronouns: identify the referent, then produce the pronoun in context.
    ('019a6c00-0003-7000-8000-000000000101', '___ heiße Anna.', 'Personal pronouns: use ich when you speak about yourself.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Ich"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Du"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Er"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 10, '019a6c00-0001-7000-8000-000000000101', '019a6d00-0001-7000-8000-000000000446', 1.0000),
    ('019a6c00-0003-7000-8000-000000000102', 'Jonas ist mein Bruder. ___ heißt Jonas.', 'Personal pronouns: er refers to one male person.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Er"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Sie"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Wir"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 20, '019a6c00-0001-7000-8000-000000000101', '019a6d00-0001-7000-8000-000000000448', 1.0000),
    ('019a6c00-0003-7000-8000-000000000103', 'Complete with the correct personal pronoun: Maria und Lea lernen Deutsch. ___ lernen Deutsch.', 'Personal pronouns: sie refers to more than one person here.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Sie","sie"],"CaseSensitive":false}', 30, '019a6c00-0001-7000-8000-000000000101', '019a6d00-0001-7000-8000-000000000449', 1.0000),
    ('019a6c00-0003-7000-8000-000000000104', 'Complete with the correct personal pronoun: Anna und ich wohnen in Bern. ___ wohnen in Bern.', 'Personal pronouns: wir includes yourself and another person.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wir","wir"],"CaseSensitive":false}', 40, '019a6c00-0001-7000-8000-000000000101', '019a6d00-0001-7000-8000-000000000451', 1.0000),

    -- Regular present-tense verbs: recognise endings before producing them.
    ('019a6c00-0003-7000-8000-000000000105', 'Du ___ in Zürich.', 'Regular present tense: with du, wohnen takes the ending -st.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"wohne"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"wohnst"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"wohnen"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 50, '019a6c00-0001-7000-8000-000000000102', '019a6d00-0001-7000-8000-000000000405', 1.0000),
    ('019a6c00-0003-7000-8000-000000000106', 'Wir ___ Deutsch.', 'Regular present tense: with wir, lernen ends in -en.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"lerne"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"lernst"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"lernen"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 60, '019a6c00-0001-7000-8000-000000000102', '019a6d00-0001-7000-8000-000000000406', 1.0000),
    ('019a6c00-0003-7000-8000-000000000107', 'Complete with the present-tense form of arbeiten: Ich ___ in einer Schule.', 'Regular present tense: with ich, arbeiten takes the ending -e.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["arbeite"],"CaseSensitive":false}', 70, '019a6c00-0001-7000-8000-000000000102', '019a6d00-0001-7000-8000-000000000407', 1.0000),
    ('019a6c00-0003-7000-8000-000000000108', 'Complete with the present-tense form of hören: Sie ___ gern Musik.', 'Regular present tense: with sie, hören ends in -en.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["hören"],"CaseSensitive":false}', 80, '019a6c00-0001-7000-8000-000000000102', '019a6d00-0001-7000-8000-000000000419', 1.0000),

    -- sein: identity and description in common personal contexts.
    ('019a6c00-0003-7000-8000-000000000109', 'Ich ___ Maria.', 'sein in the present tense: ich bin.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"bin"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"bist"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"sind"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 90, '019a6c00-0001-7000-8000-000000000103', '019a6d00-0001-7000-8000-000000000401', 1.0000),
    ('019a6c00-0003-7000-8000-000000000110', 'Wir ___ Freunde.', 'sein in the present tense: wir sind.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"bin"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"seid"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"sind"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 100, '019a6c00-0001-7000-8000-000000000103', '019a6d00-0001-7000-8000-000000000401', 1.0000),
    ('019a6c00-0003-7000-8000-000000000111', 'Complete with the present-tense form of sein: Du ___ sehr freundlich.', 'sein in the present tense: du bist.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["bist"],"CaseSensitive":false}', 110, '019a6c00-0001-7000-8000-000000000103', '019a6d00-0001-7000-8000-000000000401', 1.0000),
    ('019a6c00-0003-7000-8000-000000000112', 'Complete with the present-tense form of sein: Das Buch ___ neu.', 'sein in the present tense: das Buch ist neu.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["ist"],"CaseSensitive":false}', 120, '019a6c00-0001-7000-8000-000000000103', '019a6d00-0001-7000-8000-000000000443', 0.7500),

    -- haben: possession and availability in meaningful A1.1 situations.
    ('019b1200-0003-7000-8000-000000000101', 'Er ___ einen Bruder.', 'haben in the present tense: er hat.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"habe"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"hast"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"hat"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 130, '019a6c00-0001-7000-8000-000000000104', '019a6d00-0001-7000-8000-000000000402', 1.0000),
    ('019b1200-0003-7000-8000-000000000102', '___ du Geschwister?', 'haben in a yes/no question: Hast du ...?', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Habe"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Hast"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Hat"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 140, '019a6c00-0001-7000-8000-000000000104', '019a6d00-0001-7000-8000-000000000402', 1.0000),
    ('019b1200-0003-7000-8000-000000000103', 'Complete with the present-tense form of haben: Ich ___ ein Buch.', 'haben in the present tense: ich habe.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["habe"],"CaseSensitive":false}', 150, '019a6c00-0001-7000-8000-000000000104', '019a6d00-0001-7000-8000-000000000402', 1.0000),
    ('019b1200-0003-7000-8000-000000000104', 'Complete with the present-tense form of haben: Wir ___ heute Zeit.', 'haben in the present tense: wir haben.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["haben"],"CaseSensitive":false}', 160, '019a6c00-0001-7000-8000-000000000104', '019a6d00-0001-7000-8000-000000000402', 1.0000),

    -- Declarative word order: contrast subject-first and time-first clauses.
    ('019b1200-0003-7000-8000-000000000105', 'Choose the correct sentence.', 'Declarative word order: the finite verb is in second position.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Heute ich lerne Deutsch."},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Heute lerne ich Deutsch."},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Heute Deutsch ich lerne."}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 170, '019a6c00-0001-7000-8000-000000000105', '019a6d00-0001-7000-8000-000000000471', 1.0000),
    ('019b1200-0003-7000-8000-000000000106', 'Choose the correct sentence.', 'Declarative word order: after a time phrase, the verb still comes second.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Heute wir wohnen in Bern."},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Heute wohnen wir in Bern."},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Heute in Bern wir wohnen."}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 180, '019a6c00-0001-7000-8000-000000000105', '019a6d00-0001-7000-8000-000000000405', 1.0000),
    ('019b1200-0003-7000-8000-000000000107', 'Complete with the present-tense form of wohnen: Meine Schwester ___ in Basel.', 'Declarative word order: in a simple statement, the verb follows the subject.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["wohnt"],"CaseSensitive":false}', 190, '019a6c00-0001-7000-8000-000000000105', '019a6d00-0001-7000-8000-000000000429', 0.7500),
    ('019b1200-0003-7000-8000-000000000108', 'Complete with the present-tense form of spielen: Heute ___ wir im Park.', 'Declarative word order: Heute takes the first position, so the verb comes next.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["spielen"],"CaseSensitive":false}', 200, '019a6c00-0001-7000-8000-000000000105', '019a6d00-0001-7000-8000-000000000414', 1.0000),

    -- Basic questions: W-questions and verb-first yes/no questions.
    ('019b1200-0003-7000-8000-000000000109', '___ heißt du?', 'Basic questions: use Wie to ask for a name.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Wie"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Wo"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Wer"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 210, '019a6c00-0001-7000-8000-000000000106', '019a6d00-0001-7000-8000-000000000460', 1.0000),
    ('019b1200-0003-7000-8000-000000000110', '___ kommst du?', 'Basic questions: use Woher to ask about someone''s origin.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Wer"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Woher"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Was"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 220, '019a6c00-0001-7000-8000-000000000106', '019a6d00-0001-7000-8000-000000000462', 1.0000),
    ('019b1200-0003-7000-8000-000000000111', 'Complete with the question word for a location: ___ wohnst du?', 'Basic questions: use Wo to ask about a location.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wo"],"CaseSensitive":false}', 230, '019a6c00-0001-7000-8000-000000000106', '019a6d00-0001-7000-8000-000000000461', 1.0000),
    ('019b1200-0003-7000-8000-000000000112', 'Complete with the present-tense form of sprechen: ___ du Deutsch?', 'Basic questions: a yes/no question begins with the finite verb.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Sprichst"],"CaseSensitive":false}', 240, '019a6c00-0001-7000-8000-000000000106', '019a6d00-0001-7000-8000-000000000410', 1.0000),

    -- Noun gender and articles: use articles with vocabulary already introduced.
    ('019b1200-0003-7000-8000-000000000113', '___ Name ist Anna.', 'Noun gender and articles: Name is masculine, so use der.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Der"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Die"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Das"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 250, '019a6c00-0001-7000-8000-000000000107', '019a6d00-0001-7000-8000-000000000421', 1.0000),
    ('019b1200-0003-7000-8000-000000000114', 'Das ist ___ Wohnung.', 'Noun gender and articles: Wohnung is feminine, so use eine.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"ein"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"eine"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"einen"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 260, '019a6c00-0001-7000-8000-000000000107', '019a6d00-0001-7000-8000-000000000432', 1.0000),
    ('019b1200-0003-7000-8000-000000000115', 'Complete with the correct indefinite article: Das ist ___ Buch.', 'Noun gender and articles: Buch is neuter, so use ein.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["ein"],"CaseSensitive":false}', 270, '019a6c00-0001-7000-8000-000000000107', '019a6d00-0001-7000-8000-000000000443', 1.0000),
    ('019b1200-0003-7000-8000-000000000116', 'Complete with the correct definite article: ___ Schule ist groß.', 'Noun gender and articles: Schule is feminine, so use die.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Die","die"],"CaseSensitive":false}', 280, '019a6c00-0001-7000-8000-000000000107', '019a6d00-0001-7000-8000-000000000433', 1.0000),

    -- Nominative singular: choose subject forms in short, useful statements.
    ('019b1200-0003-7000-8000-000000000117', '___ Lehrer spricht Deutsch.', 'Nominative singular: Lehrer is the masculine subject, so use der.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Der"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Den"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Dem"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 290, '019a6c00-0001-7000-8000-000000000108', '019a6d00-0001-7000-8000-000000000437', 1.0000),
    ('019b1200-0003-7000-8000-000000000118', '___ Stadt ist klein.', 'Nominative singular: Stadt is the feminine subject, so use die.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Die"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Der"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Das"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 300, '019a6c00-0001-7000-8000-000000000108', '019a6d00-0001-7000-8000-000000000423', 1.0000),
    ('019b1200-0003-7000-8000-000000000119', 'Complete with the nominative singular article: ___ Haus ist groß.', 'Nominative singular: Haus is the neuter subject, so use das.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Das","das"],"CaseSensitive":false}', 310, '019a6c00-0001-7000-8000-000000000108', '019a6d00-0001-7000-8000-000000000431', 1.0000),
    ('019b1200-0003-7000-8000-000000000120', 'Complete with the nominative singular article: ___ Mutter arbeitet heute.', 'Nominative singular: Mutter is the feminine subject, so use die.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Die","die"],"CaseSensitive":false}', 320, '019a6c00-0001-7000-8000-000000000108', '019a6d00-0001-7000-8000-000000000426', 1.0000),

    -- Basic negation: distinguish nicht from kein in simple, familiar contexts.
    ('019b1200-0003-7000-8000-000000000121', 'Ich komme ___ aus Deutschland.', 'Basic negation: use nicht to negate the verb phrase.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"nicht"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"kein"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"keine"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 330, '019a6c00-0001-7000-8000-000000000109', '019a6d00-0001-7000-8000-000000000473', 1.0000),
    ('019b1200-0003-7000-8000-000000000122', 'Das ist ___ Bahnhof.', 'Basic negation: Bahnhof is masculine, so use kein.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"nicht"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"kein"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"keine"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 340, '019a6c00-0001-7000-8000-000000000109', '019a6d00-0001-7000-8000-000000000438', 1.0000),
    ('019b1200-0003-7000-8000-000000000123', 'Negate the noun phrase with kein: Wir haben ___ Kaffee.', 'Basic negation: Kaffee is masculine, so use keinen.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["keinen"],"CaseSensitive":false}', 350, '019a6c00-0001-7000-8000-000000000109', '019a6d00-0001-7000-8000-000000000441', 1.0000),
    ('019b1200-0003-7000-8000-000000000124', 'Negate the adjective with nicht: Die Musik ist ___ laut.', 'Basic negation: use nicht to negate an adjective.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["nicht"],"CaseSensitive":false}', 360, '019a6c00-0001-7000-8000-000000000109', '019a6d00-0001-7000-8000-000000000444', 1.0000);

INSERT INTO question (
    id, language_id, prompt, explanation, question_type, configuration, sort_order,
    created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published
)
SELECT
    id, '019a6c00-0001-7000-8000-000000000001', prompt, explanation, question_type, configuration, sort_order,
    TIMESTAMPTZ '2026-11-17 00:00:00+00', NULL, NULL, NULL, NULL, TRUE
FROM reviewed_question_seed
ORDER BY sort_order
ON CONFLICT (id) DO NOTHING;

INSERT INTO question_level (id, question_id, language_level_id, created_at_utc, updated_at_utc)
SELECT
    md5('german-a11-question-level-' || id)::uuid,
    id,
    '019a6c00-0001-7000-8000-000000000010',
    TIMESTAMPTZ '2026-11-17 00:00:00+00',
    NULL
FROM reviewed_question_seed
ON CONFLICT (question_id, language_level_id) DO NOTHING;

INSERT INTO question_grammar_topic (id, question_id, grammar_topic_id, weight, created_at_utc, updated_at_utc)
SELECT
    md5('german-a11-question-grammar-' || id)::uuid,
    id,
    grammar_topic_id,
    1.0000,
    TIMESTAMPTZ '2026-11-17 00:00:00+00',
    NULL
FROM reviewed_question_seed
ON CONFLICT (question_id, grammar_topic_id) DO NOTHING;

-- Validate the pedagogical shape as well as the database references.
DO $$
DECLARE
    a11_level_id constant uuid := '019a6c00-0001-7000-8000-000000000010';
BEGIN
    IF (SELECT COUNT(*) FROM question_level WHERE language_level_id = a11_level_id) <> 36 THEN
        RAISE EXCEPTION 'German A1.1 question bank must contain exactly 36 level assignments.';
    END IF;

    IF (SELECT COUNT(*) FROM question q
        JOIN question_level ql ON ql.question_id = q.id
        WHERE ql.language_level_id = a11_level_id AND q.question_type = 1) <> 18
       OR
       (SELECT COUNT(*) FROM question q
        JOIN question_level ql ON ql.question_id = q.id
        WHERE ql.language_level_id = a11_level_id AND q.question_type = 2) <> 18 THEN
        RAISE EXCEPTION 'German A1.1 question bank must contain 18 selection and 18 production questions.';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM question_grammar_topic qgt
        JOIN question_level ql ON ql.question_id = qgt.question_id
        WHERE ql.language_level_id = a11_level_id
        GROUP BY qgt.grammar_topic_id
        HAVING COUNT(*) <> 4
    ) OR (SELECT COUNT(DISTINCT grammar_topic_id) FROM question_grammar_topic qgt
          JOIN question_level ql ON ql.question_id = qgt.question_id
          WHERE ql.language_level_id = a11_level_id) <> 9 THEN
        RAISE EXCEPTION 'German A1.1 question bank must contain four questions for each of nine grammar topics.';
    END IF;

END $$;

COMMIT;

-- Evidence-foundation expansion. These additional records remain part of the
-- existing German A1.1 question bank; no separate content script is created.
BEGIN;

CREATE TEMP TABLE evidence_question_seed (
    id uuid PRIMARY KEY,
    prompt text NOT NULL,
    explanation text NOT NULL,
    question_type smallint NOT NULL,
    configuration jsonb NOT NULL,
    sort_order integer NOT NULL,
    grammar_topic_id uuid NOT NULL
) ON COMMIT DROP;

INSERT INTO evidence_question_seed
    (id, prompt, explanation, question_type, configuration, sort_order, grammar_topic_id)
VALUES
    ('019c6c00-0003-7000-8000-000000000101', '___ sind meine Eltern.', 'Personal pronouns: sie refers to more than one person.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Sie"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Er"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Ihr"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 370, '019a6c00-0001-7000-8000-000000000101'),
    ('019c6c00-0003-7000-8000-000000000102', 'Complete with the correct personal pronoun: Paul und du, ___ seid heute hier.', 'Personal pronouns: ihr addresses more than one person informally.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Ihr","ihr"],"CaseSensitive":false}', 380, '019a6c00-0001-7000-8000-000000000101'),
    ('019c6c00-0003-7000-8000-000000000103', 'Er ___ jeden Tag.', 'Regular present tense: with er, arbeiten takes the ending -et.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"arbeite"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"arbeitest"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"arbeitet"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 390, '019a6c00-0001-7000-8000-000000000102'),
    ('019c6c00-0003-7000-8000-000000000104', 'Complete with the present-tense form of hören: Du ___ gern Musik.', 'Regular present tense: with du, hören takes the ending -st.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["hörst"],"CaseSensitive":false}', 400, '019a6c00-0001-7000-8000-000000000102'),
    ('019c6c00-0003-7000-8000-000000000105', 'Ihr ___ heute zu Hause.', 'sein in the present tense: ihr seid.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"seid"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"sind"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"bist"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 410, '019a6c00-0001-7000-8000-000000000103'),
    ('019c6c00-0003-7000-8000-000000000106', 'Complete with the present-tense form of sein: Maria ___ Lehrerin.', 'sein in the present tense: Maria ist Lehrerin.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["ist"],"CaseSensitive":false}', 420, '019a6c00-0001-7000-8000-000000000103'),
    ('019c6c00-0003-7000-8000-000000000107', 'Wir ___ zwei Kinder.', 'haben in the present tense: wir haben.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"habe"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"habt"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"haben"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 430, '019a6c00-0001-7000-8000-000000000104'),
    ('019c6c00-0003-7000-8000-000000000108', 'Complete with the present-tense form of haben: Du ___ heute Zeit.', 'haben in the present tense: du hast.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["hast"],"CaseSensitive":false}', 440, '019a6c00-0001-7000-8000-000000000104'),
    ('019c6c00-0003-7000-8000-000000000109', 'Choose the correct sentence.', 'Declarative word order: the finite verb is in second position.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Am Abend Anna liest ein Buch."},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Am Abend liest Anna ein Buch."},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Am Abend ein Buch Anna liest."}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 450, '019a6c00-0001-7000-8000-000000000105'),
    ('019c6c00-0003-7000-8000-000000000110', 'Complete with the present-tense form of lernen: Heute ___ ich Deutsch.', 'Declarative word order: after Heute, the finite verb comes second; lernen becomes lerne with ich.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["lerne"],"CaseSensitive":false}', 460, '019a6c00-0001-7000-8000-000000000105'),
    ('019c6c00-0003-7000-8000-000000000111', '___ lernt Deutsch?', 'Basic questions: Wer asks about a person.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Wer"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Wann"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Warum"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 470, '019a6c00-0001-7000-8000-000000000106'),
    ('019c6c00-0003-7000-8000-000000000112', 'Complete with the question word for a person: ___ ist das?', 'Basic questions: Wer asks about a person.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wer","wer"],"CaseSensitive":false}', 480, '019a6c00-0001-7000-8000-000000000106'),
    ('019c6c00-0003-7000-8000-000000000113', '___ Auto ist neu.', 'Noun gender and articles: Auto is neuter, so use das.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Der"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Die"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Das"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000003","AcceptedAnswers":null,"CaseSensitive":false}', 490, '019a6c00-0001-7000-8000-000000000107'),
    ('019c6c00-0003-7000-8000-000000000114', 'Complete with the correct indefinite article: Das ist ___ Bahnhof.', 'Noun gender and articles: Bahnhof is masculine, so use ein.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["ein"],"CaseSensitive":false}', 500, '019a6c00-0001-7000-8000-000000000107'),
    ('019c6c00-0003-7000-8000-000000000115', '___ Kind spielt im Park.', 'Nominative singular: Kind is a neuter subject, so use das.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"Das"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"Den"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"Dem"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000001","AcceptedAnswers":null,"CaseSensitive":false}', 510, '019a6c00-0001-7000-8000-000000000108'),
    ('019c6c00-0003-7000-8000-000000000116', 'Complete with the nominative singular article: ___ Frau wohnt in Bern.', 'Nominative singular: Frau is a feminine subject, so use die.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Die","die"],"CaseSensitive":false}', 520, '019a6c00-0001-7000-8000-000000000108'),
    ('019c6c00-0003-7000-8000-000000000117', 'Wir haben ___ Auto.', 'Basic negation: Auto is neuter, so use kein.', 1, '{"Options":[{"Id":"00000000-0000-0000-0000-000000000001","Text":"nicht"},{"Id":"00000000-0000-0000-0000-000000000002","Text":"kein"},{"Id":"00000000-0000-0000-0000-000000000003","Text":"keine"}],"CorrectOptionId":"00000000-0000-0000-0000-000000000002","AcceptedAnswers":null,"CaseSensitive":false}', 530, '019a6c00-0001-7000-8000-000000000109'),
    ('019c6c00-0003-7000-8000-000000000118', 'Complete with the correct negation: Er spricht ___ Englisch.', 'Basic negation: use nicht to negate the verb phrase.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["nicht"],"CaseSensitive":false}', 540, '019a6c00-0001-7000-8000-000000000109');

INSERT INTO question (id, language_id, prompt, explanation, question_type, configuration, sort_order, created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published)
SELECT id, '019a6c00-0001-7000-8000-000000000001', prompt, explanation, question_type, configuration, sort_order, TIMESTAMPTZ '2026-11-19 00:00:00+00', NULL, NULL, NULL, NULL, TRUE FROM evidence_question_seed ORDER BY sort_order ON CONFLICT (id) DO NOTHING;

INSERT INTO question_level (id, question_id, language_level_id, created_at_utc, updated_at_utc)
SELECT md5('german-a11-evidence-question-level-' || id)::uuid, id, '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-19 00:00:00+00', NULL FROM evidence_question_seed ON CONFLICT (question_id, language_level_id) DO NOTHING;

INSERT INTO question_grammar_topic (id, question_id, grammar_topic_id, weight, created_at_utc, updated_at_utc)
SELECT md5('german-a11-evidence-question-grammar-' || id)::uuid, id, grammar_topic_id, 1.0000, TIMESTAMPTZ '2026-11-19 00:00:00+00', NULL FROM evidence_question_seed ON CONFLICT (question_id, grammar_topic_id) DO NOTHING;

COMMIT;
