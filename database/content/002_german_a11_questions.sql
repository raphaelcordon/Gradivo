-- Reviewed German A1.1 question content. This is content data, not a schema migration.
-- It relies on database/content/001_german_a11_foundation.sql having been applied unchanged.
-- Existing IDs are tolerated only when the post-insert checks confirm the reviewed identity.

BEGIN;

-- Questions use the existing QuestionConfiguration JSON contract. Property names follow the
-- application model: Options, CorrectOptionId, AcceptedAnswers, and CaseSensitive.
INSERT INTO question (
    id, language_id, prompt, explanation, question_type, configuration, sort_order,
    created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published
)
VALUES
    ('019a6c00-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000001', '___ heiße Anna.', 'Use ich with the first-person singular form heiße.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001001","Text":"Ich"},{"Id":"019a6c00-0003-7000-8000-000000001002","Text":"Du"},{"Id":"019a6c00-0003-7000-8000-000000001003","Text":"Er"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001001","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 10, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000001', 'Wir ___ Deutsch.', 'With wir, regular lernen takes the ending -en.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001004","Text":"lerne"},{"Id":"019a6c00-0003-7000-8000-000000001005","Text":"lernst"},{"Id":"019a6c00-0003-7000-8000-000000001006","Text":"lernen"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001006","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 20, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000001', 'Ich ___ Maria.', 'The first-person singular form of sein is bin.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001007","Text":"bin"},{"Id":"019a6c00-0003-7000-8000-000000001008","Text":"bist"},{"Id":"019a6c00-0003-7000-8000-000000001009","Text":"sind"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001007","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 30, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000001', 'Er ___ ein Buch.', 'The third-person singular form of haben is hat.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001010","Text":"habe"},{"Id":"019a6c00-0003-7000-8000-000000001011","Text":"hast"},{"Id":"019a6c00-0003-7000-8000-000000001012","Text":"hat"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001012","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 40, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000001', 'Choose the grammatically correct sentence.', 'In a German declarative main clause, the finite verb occupies the second position.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001013","Text":"Heute ich lerne Deutsch."},{"Id":"019a6c00-0003-7000-8000-000000001014","Text":"Heute lerne ich Deutsch."},{"Id":"019a6c00-0003-7000-8000-000000001015","Text":"Heute Deutsch ich lerne."}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001014","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 50, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000001', '___ Mann heißt Paul.', 'Mann is masculine; its nominative singular definite article is der.', 1, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001016","Text":"Der"},{"Id":"019a6c00-0003-7000-8000-000000001017","Text":"Die"},{"Id":"019a6c00-0003-7000-8000-000000001018","Text":"Das"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001016","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 60, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000001', 'Complete using the present-tense form of kommen: Ich ___ aus Zürich.', 'With ich, the regular verb kommen takes the ending -e.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["komme"],"CaseSensitive":false}'::jsonb, 70, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000001', 'Du ___ mein Freund.', 'With du, the present-tense form of sein is bist.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["bist"],"CaseSensitive":false}'::jsonb, 80, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000001', 'Complete using the present-tense form of haben: ___ du Geschwister?', 'A yes/no question with du and haben begins with Hast.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Hast"],"CaseSensitive":false}'::jsonb, 90, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000001', '___ heißt du?', 'Use Wie to ask for a person''s name.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wie"],"CaseSensitive":false}'::jsonb, 100, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000001', 'Complete using the definite article: ___ Kind spielt.', 'Kind is neuter. Its definite article in the nominative singular is das.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Das"],"CaseSensitive":false}'::jsonb, 110, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000001', 'Negate using kein: Ich habe ___ Zeit.', 'Use keine to negate the feminine noun Zeit with no article.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["keine"],"CaseSensitive":false}'::jsonb, 120, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE)
ON CONFLICT (id) DO NOTHING;

-- Place every question in the existing German A1.1 curriculum level.
INSERT INTO question_level (id, question_id, language_level_id, created_at_utc, updated_at_utc)
VALUES
    ('019a6c00-0003-7000-8000-000000000201', '019a6c00-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000202', '019a6c00-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000203', '019a6c00-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000204', '019a6c00-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000205', '019a6c00-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000206', '019a6c00-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000207', '019a6c00-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000208', '019a6c00-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000209', '019a6c00-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000210', '019a6c00-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000211', '019a6c00-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000212', '019a6c00-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL)
ON CONFLICT (question_id, language_level_id) DO NOTHING;

-- Associate each exercise with its primary reusable grammar topic.
INSERT INTO question_grammar_topic (id, question_id, grammar_topic_id, created_at_utc, updated_at_utc)
VALUES
    ('019a6c00-0003-7000-8000-000000000301', '019a6c00-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000101', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000302', '019a6c00-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000102', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000303', '019a6c00-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000103', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000304', '019a6c00-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000104', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000305', '019a6c00-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000105', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000306', '019a6c00-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000107', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000307', '019a6c00-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000102', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000308', '019a6c00-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000103', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000309', '019a6c00-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000104', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000310', '019a6c00-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000106', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000311', '019a6c00-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000108', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL),
    ('019a6c00-0003-7000-8000-000000000312', '019a6c00-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000109', TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL)
ON CONFLICT (question_id, grammar_topic_id) DO NOTHING;

DO $$
BEGIN
    IF EXISTS (
        WITH expected (id, language_id, prompt, explanation, question_type, configuration, sort_order, is_published, archived_at_utc) AS (
            VALUES
                ('019a6c00-0003-7000-8000-000000000101'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, '___ heiße Anna.', 'Use ich with the first-person singular form heiße.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001001","Text":"Ich"},{"Id":"019a6c00-0003-7000-8000-000000001002","Text":"Du"},{"Id":"019a6c00-0003-7000-8000-000000001003","Text":"Er"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001001","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 10, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000102'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Wir ___ Deutsch.', 'With wir, regular lernen takes the ending -en.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001004","Text":"lerne"},{"Id":"019a6c00-0003-7000-8000-000000001005","Text":"lernst"},{"Id":"019a6c00-0003-7000-8000-000000001006","Text":"lernen"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001006","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 20, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000103'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Ich ___ Maria.', 'The first-person singular form of sein is bin.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001007","Text":"bin"},{"Id":"019a6c00-0003-7000-8000-000000001008","Text":"bist"},{"Id":"019a6c00-0003-7000-8000-000000001009","Text":"sind"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001007","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 30, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000104'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Er ___ ein Buch.', 'The third-person singular form of haben is hat.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001010","Text":"habe"},{"Id":"019a6c00-0003-7000-8000-000000001011","Text":"hast"},{"Id":"019a6c00-0003-7000-8000-000000001012","Text":"hat"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001012","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 40, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000105'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Choose the grammatically correct sentence.', 'In a German declarative main clause, the finite verb occupies the second position.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001013","Text":"Heute ich lerne Deutsch."},{"Id":"019a6c00-0003-7000-8000-000000001014","Text":"Heute lerne ich Deutsch."},{"Id":"019a6c00-0003-7000-8000-000000001015","Text":"Heute Deutsch ich lerne."}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001014","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 50, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000106'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, '___ Mann heißt Paul.', 'Mann is masculine; its nominative singular definite article is der.', 1::smallint, '{"Options":[{"Id":"019a6c00-0003-7000-8000-000000001016","Text":"Der"},{"Id":"019a6c00-0003-7000-8000-000000001017","Text":"Die"},{"Id":"019a6c00-0003-7000-8000-000000001018","Text":"Das"}],"CorrectOptionId":"019a6c00-0003-7000-8000-000000001016","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 60, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000107'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Complete using the present-tense form of kommen: Ich ___ aus Zürich.', 'With ich, the regular verb kommen takes the ending -e.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["komme"],"CaseSensitive":false}'::jsonb, 70, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000108'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Du ___ mein Freund.', 'With du, the present-tense form of sein is bist.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["bist"],"CaseSensitive":false}'::jsonb, 80, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000109'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Complete using the present-tense form of haben: ___ du Geschwister?', 'A yes/no question with du and haben begins with Hast.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Hast"],"CaseSensitive":false}'::jsonb, 90, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000110'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, '___ heißt du?', 'Use Wie to ask for a person''s name.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wie"],"CaseSensitive":false}'::jsonb, 100, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000111'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Complete using the definite article: ___ Kind spielt.', 'Kind is neuter. Its definite article in the nominative singular is das.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Das"],"CaseSensitive":false}'::jsonb, 110, TRUE, NULL::timestamptz),
                ('019a6c00-0003-7000-8000-000000000112'::uuid, '019a6c00-0001-7000-8000-000000000001'::uuid, 'Negate using kein: Ich habe ___ Zeit.', 'Use keine to negate the feminine noun Zeit with no article.', 2::smallint, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["keine"],"CaseSensitive":false}'::jsonb, 120, TRUE, NULL::timestamptz)
        )
        SELECT * FROM expected
        EXCEPT
        SELECT id, language_id, prompt, explanation, question_type, configuration, sort_order, is_published, archived_at_utc
        FROM question
        WHERE id IN (SELECT id FROM expected)
    ) THEN
        RAISE EXCEPTION 'German A1.1 question content conflicts with reviewed records.';
    END IF;

    IF EXISTS (
        WITH expected (id, question_id, language_level_id) AS (
            VALUES
                ('019a6c00-0003-7000-8000-000000000201'::uuid, '019a6c00-0003-7000-8000-000000000101'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000202'::uuid, '019a6c00-0003-7000-8000-000000000102'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000203'::uuid, '019a6c00-0003-7000-8000-000000000103'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000204'::uuid, '019a6c00-0003-7000-8000-000000000104'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000205'::uuid, '019a6c00-0003-7000-8000-000000000105'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000206'::uuid, '019a6c00-0003-7000-8000-000000000106'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000207'::uuid, '019a6c00-0003-7000-8000-000000000107'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000208'::uuid, '019a6c00-0003-7000-8000-000000000108'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000209'::uuid, '019a6c00-0003-7000-8000-000000000109'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000210'::uuid, '019a6c00-0003-7000-8000-000000000110'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000211'::uuid, '019a6c00-0003-7000-8000-000000000111'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid), ('019a6c00-0003-7000-8000-000000000212'::uuid, '019a6c00-0003-7000-8000-000000000112'::uuid, '019a6c00-0001-7000-8000-000000000010'::uuid)
        )
        SELECT * FROM expected
        EXCEPT
        SELECT id, question_id, language_level_id FROM question_level WHERE id IN (SELECT id FROM expected)
    ) THEN
        RAISE EXCEPTION 'German A1.1 question-level assignments conflict with reviewed records.';
    END IF;

    IF EXISTS (
        WITH expected (id, question_id, grammar_topic_id, weight) AS (
            VALUES
                ('019a6c00-0003-7000-8000-000000000301'::uuid, '019a6c00-0003-7000-8000-000000000101'::uuid, '019a6c00-0001-7000-8000-000000000101'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000302'::uuid, '019a6c00-0003-7000-8000-000000000102'::uuid, '019a6c00-0001-7000-8000-000000000102'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000303'::uuid, '019a6c00-0003-7000-8000-000000000103'::uuid, '019a6c00-0001-7000-8000-000000000103'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000304'::uuid, '019a6c00-0003-7000-8000-000000000104'::uuid, '019a6c00-0001-7000-8000-000000000104'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000305'::uuid, '019a6c00-0003-7000-8000-000000000105'::uuid, '019a6c00-0001-7000-8000-000000000105'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000306'::uuid, '019a6c00-0003-7000-8000-000000000106'::uuid, '019a6c00-0001-7000-8000-000000000107'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000307'::uuid, '019a6c00-0003-7000-8000-000000000107'::uuid, '019a6c00-0001-7000-8000-000000000102'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000308'::uuid, '019a6c00-0003-7000-8000-000000000108'::uuid, '019a6c00-0001-7000-8000-000000000103'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000309'::uuid, '019a6c00-0003-7000-8000-000000000109'::uuid, '019a6c00-0001-7000-8000-000000000104'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000310'::uuid, '019a6c00-0003-7000-8000-000000000110'::uuid, '019a6c00-0001-7000-8000-000000000106'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000311'::uuid, '019a6c00-0003-7000-8000-000000000111'::uuid, '019a6c00-0001-7000-8000-000000000108'::uuid, 1::smallint), ('019a6c00-0003-7000-8000-000000000312'::uuid, '019a6c00-0003-7000-8000-000000000112'::uuid, '019a6c00-0001-7000-8000-000000000109'::uuid, 1::smallint)
        )
        SELECT * FROM expected
        EXCEPT
        SELECT id, question_id, grammar_topic_id, weight FROM question_grammar_topic WHERE id IN (SELECT id FROM expected)
    ) THEN
        RAISE EXCEPTION 'German A1.1 question-topic assignments conflict with reviewed records.';
    END IF;
END $$;

-- Reviewed German A1.1 assessment expansion for Iteration 12.
-- This additive content script increases the catalogue from 12 to 36 questions:
-- 18 MultipleChoice and 18 FillBlank questions, with four questions per topic.
-- It relies on the existing German A1.1 foundation and initial question content.

BEGIN;

INSERT INTO question (
    id, language_id, prompt, explanation, question_type, configuration, sort_order,
    created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published
)
VALUES
    ('019b1200-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000001', '___ bin aus Brasilien.', 'Use ich when speaking about yourself.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001001","Text":"Ich"},{"Id":"019b1200-0003-7000-8000-000000001002","Text":"Du"},{"Id":"019b1200-0003-7000-8000-000000001003","Text":"Wir"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001001","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 130, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000001', '___ heißt Jonas.', 'Use er for one male person.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Er"],"CaseSensitive":false}'::jsonb, 140, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000001', '___ wohnen in Bern.', 'Use wir for more than one person including yourself.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wir"],"CaseSensitive":false}'::jsonb, 150, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000001', 'Du ___ in Zürich.', 'With du, wohnen takes the ending -st.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001004","Text":"wohne"},{"Id":"019b1200-0003-7000-8000-000000001005","Text":"wohnst"},{"Id":"019b1200-0003-7000-8000-000000001006","Text":"wohnt"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001005","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 160, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000001', 'Sie ___ Deutsch.', 'With Sie, regular verbs use the ending -en.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["lernen"],"CaseSensitive":false}'::jsonb, 170, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000001', 'Wir ___ müde.', 'The present-tense form of sein with wir is sind.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001007","Text":"bin"},{"Id":"019b1200-0003-7000-8000-000000001008","Text":"seid"},{"Id":"019b1200-0003-7000-8000-000000001009","Text":"sind"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001009","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 180, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000001', 'Das ___ mein Buch.', 'The present-tense form of sein with das is ist.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["ist"],"CaseSensitive":false}'::jsonb, 190, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000001', 'Ich ___ einen Bruder.', 'The present-tense form of haben with ich is habe.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001010","Text":"habe"},{"Id":"019b1200-0003-7000-8000-000000001011","Text":"hast"},{"Id":"019b1200-0003-7000-8000-000000001012","Text":"hat"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001010","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 200, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000001', 'Wir ___ Zeit.', 'The present-tense form of haben with wir is haben.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["haben"],"CaseSensitive":false}'::jsonb, 210, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000001', 'Choose the correct sentence for: “In the evening, I learn German.”', 'After Am Abend, the finite verb remains in second position.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001013","Text":"Am Abend ich lerne Deutsch."},{"Id":"019b1200-0003-7000-8000-000000001014","Text":"Am Abend lerne ich Deutsch."},{"Id":"019b1200-0003-7000-8000-000000001015","Text":"Am Abend Deutsch ich lerne."}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001014","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 220, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000001', 'Meine Schwester ___ in Basel.', 'In a simple statement, the finite verb follows the subject.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001016","Text":"wohnt"},{"Id":"019b1200-0003-7000-8000-000000001017","Text":"in Basel wohnt"},{"Id":"019b1200-0003-7000-8000-000000001018","Text":"Basel wohnt in"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001016","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 230, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000001', 'Heute ___ wir im Park.', 'After Heute, the finite verb is in second position.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["spielen"],"CaseSensitive":false}'::jsonb, 240, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000113', '019a6c00-0001-7000-8000-000000000001', '___ du aus Italien?', 'A yes/no question can begin with the finite verb.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001019","Text":"Kommst"},{"Id":"019b1200-0003-7000-8000-000000001020","Text":"Kommen"},{"Id":"019b1200-0003-7000-8000-000000001021","Text":"Kommt"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001019","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 250, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000114', '019a6c00-0001-7000-8000-000000000001', '___ wohnst du?', 'Use Wo to ask about a location.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wo"],"CaseSensitive":false}'::jsonb, 260, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000115', '019a6c00-0001-7000-8000-000000000001', '___ ist dein Name?', 'Use Wie to ask for a name.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Wie"],"CaseSensitive":false}'::jsonb, 270, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000116', '019a6c00-0001-7000-8000-000000000001', '___ Frau kommt aus Wien.', 'Frau is feminine; its definite article is die.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001022","Text":"Der"},{"Id":"019b1200-0003-7000-8000-000000001023","Text":"Die"},{"Id":"019b1200-0003-7000-8000-000000001024","Text":"Das"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001023","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 280, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000117', '019a6c00-0001-7000-8000-000000000001', 'Ich habe ___ Bruder.', 'Bruder is masculine; use einen as its indefinite article here.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["einen"],"CaseSensitive":false}'::jsonb, 290, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000118', '019a6c00-0001-7000-8000-000000000001', 'Das ist ___ Tasche.', 'Tasche is feminine; its definite article is die.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["die"],"CaseSensitive":false}'::jsonb, 300, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000119', '019a6c00-0001-7000-8000-000000000001', '___ Hund ist klein.', 'Hund is a masculine singular subject; use der.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001025","Text":"Der"},{"Id":"019b1200-0003-7000-8000-000000001026","Text":"Den"},{"Id":"019b1200-0003-7000-8000-000000001027","Text":"Dem"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001025","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 310, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000120', '019a6c00-0001-7000-8000-000000000001', '___ Kind spielt.', 'Kind is a neuter singular subject; use das.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001028","Text":"Der"},{"Id":"019b1200-0003-7000-8000-000000001029","Text":"Die"},{"Id":"019b1200-0003-7000-8000-000000001030","Text":"Das"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001030","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 320, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000121', '019a6c00-0001-7000-8000-000000000001', '___ Lehrer heißt Herr Koch.', 'Lehrer is a masculine singular subject; use der.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["Der"],"CaseSensitive":false}'::jsonb, 330, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000122', '019a6c00-0001-7000-8000-000000000001', 'Ich ___ aus Deutschland.', 'Use nicht to negate the verb phrase.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001031","Text":"nicht komme"},{"Id":"019b1200-0003-7000-8000-000000001032","Text":"komme nicht"},{"Id":"019b1200-0003-7000-8000-000000001033","Text":"kein komme"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001032","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 340, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000123', '019a6c00-0001-7000-8000-000000000001', 'Das ist ___ Auto.', 'Auto is a neuter noun; use kein to negate an indefinite noun.', 1, '{"Options":[{"Id":"019b1200-0003-7000-8000-000000001034","Text":"nicht"},{"Id":"019b1200-0003-7000-8000-000000001035","Text":"kein"},{"Id":"019b1200-0003-7000-8000-000000001036","Text":"keine"}],"CorrectOptionId":"019b1200-0003-7000-8000-000000001035","AcceptedAnswers":null,"CaseSensitive":false}'::jsonb, 350, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019b1200-0003-7000-8000-000000000124', '019a6c00-0001-7000-8000-000000000001', 'Wir haben ___ Kaffee.', 'Kaffee is masculine; use keinen to negate an indefinite noun in this sentence.', 2, '{"Options":null,"CorrectOptionId":null,"AcceptedAnswers":["keinen"],"CaseSensitive":false}'::jsonb, 360, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE)
    ON CONFLICT (id) DO NOTHING;

INSERT INTO question_level (id, question_id, language_level_id, created_at_utc, updated_at_utc)
VALUES
    ('019b1200-0003-7000-8000-000000000201', '019b1200-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000202', '019b1200-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000203', '019b1200-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000204', '019b1200-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000205', '019b1200-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000206', '019b1200-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000207', '019b1200-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000208', '019b1200-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000209', '019b1200-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000210', '019b1200-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000211', '019b1200-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000212', '019b1200-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000213', '019b1200-0003-7000-8000-000000000113', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000214', '019b1200-0003-7000-8000-000000000114', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000215', '019b1200-0003-7000-8000-000000000115', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000216', '019b1200-0003-7000-8000-000000000116', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000217', '019b1200-0003-7000-8000-000000000117', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000218', '019b1200-0003-7000-8000-000000000118', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000219', '019b1200-0003-7000-8000-000000000119', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000220', '019b1200-0003-7000-8000-000000000120', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000221', '019b1200-0003-7000-8000-000000000121', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000222', '019b1200-0003-7000-8000-000000000122', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000223', '019b1200-0003-7000-8000-000000000123', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000224', '019b1200-0003-7000-8000-000000000124', '019a6c00-0001-7000-8000-000000000010', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL)
    ON CONFLICT (question_id, language_level_id) DO NOTHING;

INSERT INTO question_grammar_topic (id, question_id, grammar_topic_id, created_at_utc, updated_at_utc)
VALUES
    ('019b1200-0003-7000-8000-000000000301', '019b1200-0003-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000101', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000302', '019b1200-0003-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000101', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000303', '019b1200-0003-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000101', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000304', '019b1200-0003-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000102', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000305', '019b1200-0003-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000102', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000306', '019b1200-0003-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000103', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000307', '019b1200-0003-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000103', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000308', '019b1200-0003-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000104', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000309', '019b1200-0003-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000104', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000310', '019b1200-0003-7000-8000-000000000110', '019a6c00-0001-7000-8000-000000000105', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000311', '019b1200-0003-7000-8000-000000000111', '019a6c00-0001-7000-8000-000000000105', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000312', '019b1200-0003-7000-8000-000000000112', '019a6c00-0001-7000-8000-000000000105', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000313', '019b1200-0003-7000-8000-000000000113', '019a6c00-0001-7000-8000-000000000106', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000314', '019b1200-0003-7000-8000-000000000114', '019a6c00-0001-7000-8000-000000000106', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000315', '019b1200-0003-7000-8000-000000000115', '019a6c00-0001-7000-8000-000000000106', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000316', '019b1200-0003-7000-8000-000000000116', '019a6c00-0001-7000-8000-000000000107', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000317', '019b1200-0003-7000-8000-000000000117', '019a6c00-0001-7000-8000-000000000107', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000318', '019b1200-0003-7000-8000-000000000118', '019a6c00-0001-7000-8000-000000000107', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000319', '019b1200-0003-7000-8000-000000000119', '019a6c00-0001-7000-8000-000000000108', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000320', '019b1200-0003-7000-8000-000000000120', '019a6c00-0001-7000-8000-000000000108', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000321', '019b1200-0003-7000-8000-000000000121', '019a6c00-0001-7000-8000-000000000108', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000322', '019b1200-0003-7000-8000-000000000122', '019a6c00-0001-7000-8000-000000000109', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000323', '019b1200-0003-7000-8000-000000000123', '019a6c00-0001-7000-8000-000000000109', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL),
    ('019b1200-0003-7000-8000-000000000324', '019b1200-0003-7000-8000-000000000124', '019a6c00-0001-7000-8000-000000000109', TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL)
    ON CONFLICT (question_id, grammar_topic_id) DO NOTHING;

DO $$
BEGIN
    IF (SELECT COUNT(*) FROM question WHERE id BETWEEN '019b1200-0003-7000-8000-000000000101'::uuid AND '019b1200-0003-7000-8000-000000000124'::uuid) <> 24 THEN
        RAISE EXCEPTION 'German A1.1 additional question content is incomplete.';
END IF;

    IF (SELECT COUNT(*) FROM question_level WHERE question_id BETWEEN '019b1200-0003-7000-8000-000000000101'::uuid AND '019b1200-0003-7000-8000-000000000124'::uuid) <> 24 THEN
        RAISE EXCEPTION 'German A1.1 additional question-level assignments are incomplete.';
END IF;

    IF (SELECT COUNT(*) FROM question_grammar_topic WHERE question_id BETWEEN '019b1200-0003-7000-8000-000000000101'::uuid AND '019b1200-0003-7000-8000-000000000124'::uuid) <> 24 THEN
        RAISE EXCEPTION 'German A1.1 additional question-topic assignments are incomplete.';
END IF;
END $$;

COMMIT;
COMMIT;
