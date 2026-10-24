-- Reviewed reference content for the first German A1.1 curriculum slice.
-- This script adds content only; database/schema remains the structural source of truth.
-- Fixed UUIDs make the reviewed records stable across environments. The script never updates
-- existing records and raises an error when a record with the expected natural key differs.

BEGIN;

-- Language catalogue
INSERT INTO language (
    id,
    code,
    name,
    sort_order,
    created_at_utc,
    updated_at_utc,
    archived_at_utc,
    created_by_user_id,
    updated_by_user_id,
    is_published
)
VALUES (
    '019a6c00-0001-7000-8000-000000000001',
    'de',
    'German',
    10,
    TIMESTAMPTZ '2026-10-24 00:00:00+00',
    NULL,
    NULL,
    NULL,
    NULL,
    TRUE
)
ON CONFLICT (code) DO NOTHING;

-- German A1.1 is a curriculum subdivision. CEFR level 1 is A1.
INSERT INTO language_level (
    id,
    language_id,
    code,
    cefr_level,
    sequence,
    display_name,
    created_at_utc,
    updated_at_utc,
    archived_at_utc,
    created_by_user_id,
    updated_by_user_id,
    is_published
)
VALUES (
    '019a6c00-0001-7000-8000-000000000010',
    '019a6c00-0001-7000-8000-000000000001',
    'A1.1',
    1,
    10,
    'German A1.1',
    TIMESTAMPTZ '2026-10-24 00:00:00+00',
    NULL,
    NULL,
    NULL,
    NULL,
    TRUE
)
ON CONFLICT (language_id, code) DO NOTHING;

-- Initial German grammar concepts. Parent_topic_id is intentionally null: this small first
-- slice has no parent concept that is useful independently of its children.
INSERT INTO grammar_topic (
    id,
    language_id,
    parent_topic_id,
    code,
    name,
    description,
    sort_order,
    created_at_utc,
    updated_at_utc,
    archived_at_utc,
    created_by_user_id,
    updated_by_user_id,
    is_published
)
VALUES
    ('019a6c00-0001-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000001', NULL, 'personal-pronouns', 'Personal pronouns', 'Use nominative personal pronouns in simple self-introductions and statements.', 10, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000001', NULL, 'present-tense-regular-verbs', 'Regular verbs in the present tense', 'Conjugate frequent regular verbs in the present tense with personal pronouns.', 20, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000001', NULL, 'sein-present-tense', 'sein in the present tense', 'Use the present-tense forms of sein in simple identity and description statements.', 30, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000001', NULL, 'haben-present-tense', 'haben in the present tense', 'Use the present-tense forms of haben in simple possession statements.', 40, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000001', NULL, 'declarative-word-order', 'Basic declarative word order', 'Form simple main clauses with the finite verb in second position.', 50, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000001', NULL, 'basic-questions', 'Basic questions', 'Form yes/no questions and elementary W-questions for common personal information.', 60, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000001', NULL, 'noun-gender-and-articles', 'Noun gender and articles', 'Recognize noun gender and use frequent definite and indefinite articles in familiar nouns.', 70, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000001', NULL, 'nominative-singular', 'Basic nominative singular', 'Use nominative singular noun phrases as subjects in simple sentences.', 80, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6c00-0001-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000001', NULL, 'basic-negation', 'Basic negation', 'Use nicht and kein in common simple statements.', 90, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL, TRUE)
ON CONFLICT (language_id, code) DO NOTHING;

-- A topic remains a reusable grammar concept. These rows place the concepts in German A1.1.
-- LearningStatus values are the approved SMALLINT values: Introduced=1, Developing=2, Expected=3.
INSERT INTO grammar_topic_level (
    id,
    grammar_topic_id,
    language_level_id,
    learning_status,
    target_mastery,
    priority,
    created_at_utc,
    updated_at_utc,
    archived_at_utc,
    created_by_user_id,
    updated_by_user_id
)
VALUES
    ('019a6c00-0001-7000-8000-000000000201', '019a6c00-0001-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000010', 3, 0.9000, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000202', '019a6c00-0001-7000-8000-000000000102', '019a6c00-0001-7000-8000-000000000010', 3, 0.7500, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000203', '019a6c00-0001-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000010', 3, 0.8500, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000204', '019a6c00-0001-7000-8000-000000000104', '019a6c00-0001-7000-8000-000000000010', 3, 0.8500, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000205', '019a6c00-0001-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000010', 2, 0.7000, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000206', '019a6c00-0001-7000-8000-000000000106', '019a6c00-0001-7000-8000-000000000010', 2, 0.6500, 2, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000207', '019a6c00-0001-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000010', 1, 0.6000, 2, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000208', '019a6c00-0001-7000-8000-000000000108', '019a6c00-0001-7000-8000-000000000010', 3, 0.7500, 1, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL),
    ('019a6c00-0001-7000-8000-000000000209', '019a6c00-0001-7000-8000-000000000109', '019a6c00-0001-7000-8000-000000000010', 2, 0.6500, 2, TIMESTAMPTZ '2026-10-24 00:00:00+00', NULL, NULL, NULL, NULL)
ON CONFLICT (grammar_topic_id, language_level_id) DO NOTHING;

-- Verify that every natural key now resolves to the exact approved reference record.
-- Any conflicting pre-existing record aborts the transaction; nothing is overwritten.
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM language
        WHERE id = '019a6c00-0001-7000-8000-000000000001'
          AND code = 'de' AND name = 'German' AND sort_order = 10
          AND is_published = TRUE AND archived_at_utc IS NULL
    ) THEN
        RAISE EXCEPTION 'German language content conflicts with reviewed record.';
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM language_level
        WHERE id = '019a6c00-0001-7000-8000-000000000010'
          AND language_id = '019a6c00-0001-7000-8000-000000000001'
          AND code = 'A1.1' AND cefr_level = 1 AND sequence = 10
          AND display_name = 'German A1.1' AND is_published = TRUE
          AND archived_at_utc IS NULL
    ) THEN
        RAISE EXCEPTION 'German A1.1 level content conflicts with reviewed record.';
    END IF;

    IF EXISTS (
        WITH expected (id, code, name, description, sort_order, is_published) AS (
            VALUES
                ('019a6c00-0001-7000-8000-000000000101'::uuid, 'personal-pronouns', 'Personal pronouns', 'Use nominative personal pronouns in simple self-introductions and statements.', 10, TRUE),
                ('019a6c00-0001-7000-8000-000000000102'::uuid, 'present-tense-regular-verbs', 'Regular verbs in the present tense', 'Conjugate frequent regular verbs in the present tense with personal pronouns.', 20, TRUE),
                ('019a6c00-0001-7000-8000-000000000103'::uuid, 'sein-present-tense', 'sein in the present tense', 'Use the present-tense forms of sein in simple identity and description statements.', 30, TRUE),
                ('019a6c00-0001-7000-8000-000000000104'::uuid, 'haben-present-tense', 'haben in the present tense', 'Use the present-tense forms of haben in simple possession statements.', 40, TRUE),
                ('019a6c00-0001-7000-8000-000000000105'::uuid, 'declarative-word-order', 'Basic declarative word order', 'Form simple main clauses with the finite verb in second position.', 50, TRUE),
                ('019a6c00-0001-7000-8000-000000000106'::uuid, 'basic-questions', 'Basic questions', 'Form yes/no questions and elementary W-questions for common personal information.', 60, TRUE),
                ('019a6c00-0001-7000-8000-000000000107'::uuid, 'noun-gender-and-articles', 'Noun gender and articles', 'Recognize noun gender and use frequent definite and indefinite articles in familiar nouns.', 70, TRUE),
                ('019a6c00-0001-7000-8000-000000000108'::uuid, 'nominative-singular', 'Basic nominative singular', 'Use nominative singular noun phrases as subjects in simple sentences.', 80, TRUE),
                ('019a6c00-0001-7000-8000-000000000109'::uuid, 'basic-negation', 'Basic negation', 'Use nicht and kein in common simple statements.', 90, TRUE)
        )
        SELECT id, code, name, description, sort_order, is_published
        FROM expected
        EXCEPT
        SELECT id, code, name, description, sort_order, is_published
        FROM grammar_topic
        WHERE language_id = '019a6c00-0001-7000-8000-000000000001'
          AND code IN (
              'personal-pronouns', 'present-tense-regular-verbs', 'sein-present-tense',
              'haben-present-tense', 'declarative-word-order', 'basic-questions',
              'noun-gender-and-articles', 'nominative-singular', 'basic-negation'
          )
          AND parent_topic_id IS NULL AND archived_at_utc IS NULL
    ) THEN
        RAISE EXCEPTION 'German A1.1 grammar-topic content conflicts with reviewed records.';
    END IF;

    IF EXISTS (
        WITH expected (id, grammar_topic_id, learning_status, target_mastery, priority) AS (
            VALUES
                ('019a6c00-0001-7000-8000-000000000201'::uuid, '019a6c00-0001-7000-8000-000000000101'::uuid, 3::smallint, 0.9000::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000202'::uuid, '019a6c00-0001-7000-8000-000000000102'::uuid, 3::smallint, 0.7500::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000203'::uuid, '019a6c00-0001-7000-8000-000000000103'::uuid, 3::smallint, 0.8500::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000204'::uuid, '019a6c00-0001-7000-8000-000000000104'::uuid, 3::smallint, 0.8500::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000205'::uuid, '019a6c00-0001-7000-8000-000000000105'::uuid, 2::smallint, 0.7000::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000206'::uuid, '019a6c00-0001-7000-8000-000000000106'::uuid, 2::smallint, 0.6500::numeric, 2::smallint),
                ('019a6c00-0001-7000-8000-000000000207'::uuid, '019a6c00-0001-7000-8000-000000000107'::uuid, 1::smallint, 0.6000::numeric, 2::smallint),
                ('019a6c00-0001-7000-8000-000000000208'::uuid, '019a6c00-0001-7000-8000-000000000108'::uuid, 3::smallint, 0.7500::numeric, 1::smallint),
                ('019a6c00-0001-7000-8000-000000000209'::uuid, '019a6c00-0001-7000-8000-000000000109'::uuid, 2::smallint, 0.6500::numeric, 2::smallint)
        )
        SELECT id, grammar_topic_id, learning_status, target_mastery, priority
        FROM expected
        EXCEPT
        SELECT id, grammar_topic_id, learning_status, target_mastery, priority
        FROM grammar_topic_level
        WHERE language_level_id = '019a6c00-0001-7000-8000-000000000010'
          AND grammar_topic_id IN (
              '019a6c00-0001-7000-8000-000000000101', '019a6c00-0001-7000-8000-000000000102',
              '019a6c00-0001-7000-8000-000000000103', '019a6c00-0001-7000-8000-000000000104',
              '019a6c00-0001-7000-8000-000000000105', '019a6c00-0001-7000-8000-000000000106',
              '019a6c00-0001-7000-8000-000000000107', '019a6c00-0001-7000-8000-000000000108',
              '019a6c00-0001-7000-8000-000000000109'
          )
          AND archived_at_utc IS NULL
    ) THEN
        RAISE EXCEPTION 'German A1.1 grammar-topic assignments conflict with reviewed records.';
    END IF;
END $$;

COMMIT;
