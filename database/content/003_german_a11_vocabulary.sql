-- Reviewed German A1.1 vocabulary foundation.
-- This is an additive content script. It does not alter existing curriculum records.

BEGIN;

INSERT INTO vocabulary_topic (
    id, language_id, code, name, description, sort_order, created_at_utc,
    updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published
)
VALUES
    ('019a6d00-0001-7000-8000-000000000301', '019a6c00-0001-7000-8000-000000000001', 'personal-information', 'Personal information', 'Names, origins, languages and basic introductions.', 10, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000302', '019a6c00-0001-7000-8000-000000000001', 'family-and-people', 'Family and people', 'Frequent people and family vocabulary for simple descriptions.', 20, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000303', '019a6c00-0001-7000-8000-000000000001', 'daily-life-and-places', 'Daily life and places', 'Common places, objects and actions in an early A1.1 routine.', 30, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000304', '019a6c00-0001-7000-8000-000000000001', 'learning-and-classroom', 'Learning and classroom', 'Words needed to participate in an introductory language-learning setting.', 40, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000305', '019a6c00-0001-7000-8000-000000000001', 'basic-communication', 'Basic communication', 'Question words, function words and common communicative building blocks.', 50, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE)
ON CONFLICT (language_id, code) DO NOTHING;

INSERT INTO vocabulary_item (
    id, language_id, lemma, part_of_speech, translation, notes, lexical_data, sort_order,
    created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id, is_published
)
VALUES
    ('019a6d00-0001-7000-8000-000000000401', '019a6c00-0001-7000-8000-000000000001', 'sein', 2, 'to be', NULL, '{"kind":"verb","infinitive":"sein","verbType":"irregular","auxiliary":"sein","pastParticiple":"gewesen"}'::jsonb, 10, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000402', '019a6c00-0001-7000-8000-000000000001', 'haben', 2, 'to have', NULL, '{"kind":"verb","infinitive":"haben","verbType":"irregular","auxiliary":"haben","pastParticiple":"gehabt"}'::jsonb, 20, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000403', '019a6c00-0001-7000-8000-000000000001', 'heißen', 2, 'to be called', NULL, '{"kind":"verb","infinitive":"heißen","verbType":"regular","auxiliary":"haben","pastParticiple":"geheißen"}'::jsonb, 30, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000404', '019a6c00-0001-7000-8000-000000000001', 'kommen', 2, 'to come', NULL, '{"kind":"verb","infinitive":"kommen","verbType":"regular","auxiliary":"sein","pastParticiple":"gekommen"}'::jsonb, 40, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000405', '019a6c00-0001-7000-8000-000000000001', 'wohnen', 2, 'to live', NULL, '{"kind":"verb","infinitive":"wohnen","verbType":"regular","auxiliary":"haben","pastParticiple":"gewohnt"}'::jsonb, 50, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000406', '019a6c00-0001-7000-8000-000000000001', 'lernen', 2, 'to learn', NULL, '{"kind":"verb","infinitive":"lernen","verbType":"regular","auxiliary":"haben","pastParticiple":"gelernt"}'::jsonb, 60, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000407', '019a6c00-0001-7000-8000-000000000001', 'arbeiten', 2, 'to work', NULL, '{"kind":"verb","infinitive":"arbeiten","verbType":"regular","auxiliary":"haben","pastParticiple":"gearbeitet"}'::jsonb, 70, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000408', '019a6c00-0001-7000-8000-000000000001', 'machen', 2, 'to make; to do', NULL, '{"kind":"verb","infinitive":"machen","verbType":"regular","auxiliary":"haben","pastParticiple":"gemacht"}'::jsonb, 80, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000409', '019a6c00-0001-7000-8000-000000000001', 'gehen', 2, 'to go', NULL, '{"kind":"verb","infinitive":"gehen","verbType":"regular","auxiliary":"sein","pastParticiple":"gegangen"}'::jsonb, 90, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000410', '019a6c00-0001-7000-8000-000000000001', 'sprechen', 2, 'to speak', NULL, '{"kind":"verb","infinitive":"sprechen","verbType":"irregular","auxiliary":"haben","pastParticiple":"gesprochen"}'::jsonb, 100, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000411', '019a6c00-0001-7000-8000-000000000001', 'verstehen', 2, 'to understand', NULL, '{"kind":"verb","infinitive":"verstehen","verbType":"irregular","auxiliary":"haben","pastParticiple":"verstanden"}'::jsonb, 110, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000412', '019a6c00-0001-7000-8000-000000000001', 'brauchen', 2, 'to need', NULL, '{"kind":"verb","infinitive":"brauchen","verbType":"regular","auxiliary":"haben","pastParticiple":"gebraucht"}'::jsonb, 120, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000413', '019a6c00-0001-7000-8000-000000000001', 'leben', 2, 'to live', NULL, '{"kind":"verb","infinitive":"leben","verbType":"regular","auxiliary":"haben","pastParticiple":"gelebt"}'::jsonb, 130, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000414', '019a6c00-0001-7000-8000-000000000001', 'spielen', 2, 'to play', NULL, '{"kind":"verb","infinitive":"spielen","verbType":"regular","auxiliary":"haben","pastParticiple":"gespielt"}'::jsonb, 140, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000415', '019a6c00-0001-7000-8000-000000000001', 'kaufen', 2, 'to buy', NULL, '{"kind":"verb","infinitive":"kaufen","verbType":"regular","auxiliary":"haben","pastParticiple":"gekauft"}'::jsonb, 150, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000416', '019a6c00-0001-7000-8000-000000000001', 'finden', 2, 'to find', NULL, '{"kind":"verb","infinitive":"finden","verbType":"irregular","auxiliary":"haben","pastParticiple":"gefunden"}'::jsonb, 160, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000417', '019a6c00-0001-7000-8000-000000000001', 'fragen', 2, 'to ask', NULL, '{"kind":"verb","infinitive":"fragen","verbType":"regular","auxiliary":"haben","pastParticiple":"gefragt"}'::jsonb, 170, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000418', '019a6c00-0001-7000-8000-000000000001', 'antworten', 2, 'to answer', NULL, '{"kind":"verb","infinitive":"antworten","verbType":"regular","auxiliary":"haben","pastParticiple":"geantwortet"}'::jsonb, 180, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000419', '019a6c00-0001-7000-8000-000000000001', 'hören', 2, 'to hear; to listen', NULL, '{"kind":"verb","infinitive":"hören","verbType":"regular","auxiliary":"haben","pastParticiple":"gehört"}'::jsonb, 190, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000420', '019a6c00-0001-7000-8000-000000000001', 'lesen', 2, 'to read', NULL, '{"kind":"verb","infinitive":"lesen","verbType":"irregular","auxiliary":"haben","pastParticiple":"gelesen"}'::jsonb, 200, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000421', '019a6c00-0001-7000-8000-000000000001', 'der Name', 1, 'name', NULL, '{"article":"der","plural":"die Namen"}'::jsonb, 210, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000422', '019a6c00-0001-7000-8000-000000000001', 'das Land', 1, 'country', NULL, '{"article":"das","plural":"die Länder"}'::jsonb, 220, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000423', '019a6c00-0001-7000-8000-000000000001', 'die Stadt', 1, 'city', NULL, '{"article":"die","plural":"die Städte"}'::jsonb, 230, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000424', '019a6c00-0001-7000-8000-000000000001', 'die Sprache', 1, 'language', NULL, '{"article":"die","plural":"die Sprachen"}'::jsonb, 240, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000425', '019a6c00-0001-7000-8000-000000000001', 'die Familie', 1, 'family', NULL, '{"article":"die","plural":"die Familien"}'::jsonb, 250, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000426', '019a6c00-0001-7000-8000-000000000001', 'die Mutter', 1, 'mother', NULL, '{"article":"die","plural":"die Mütter"}'::jsonb, 260, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000427', '019a6c00-0001-7000-8000-000000000001', 'der Vater', 1, 'father', NULL, '{"article":"der","plural":"die Väter"}'::jsonb, 270, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000428', '019a6c00-0001-7000-8000-000000000001', 'der Bruder', 1, 'brother', NULL, '{"article":"der","plural":"die Brüder"}'::jsonb, 280, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000429', '019a6c00-0001-7000-8000-000000000001', 'die Schwester', 1, 'sister', NULL, '{"article":"die","plural":"die Schwestern"}'::jsonb, 290, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000430', '019a6c00-0001-7000-8000-000000000001', 'der Freund', 1, 'friend', NULL, '{"article":"der","plural":"die Freunde"}'::jsonb, 300, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000431', '019a6c00-0001-7000-8000-000000000001', 'das Haus', 1, 'house', NULL, '{"article":"das","plural":"die Häuser"}'::jsonb, 310, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000432', '019a6c00-0001-7000-8000-000000000001', 'die Wohnung', 1, 'apartment', NULL, '{"article":"die","plural":"die Wohnungen"}'::jsonb, 320, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000433', '019a6c00-0001-7000-8000-000000000001', 'die Schule', 1, 'school', NULL, '{"article":"die","plural":"die Schulen"}'::jsonb, 330, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000434', '019a6c00-0001-7000-8000-000000000001', 'die Arbeit', 1, 'work', NULL, '{"article":"die","plural":null}'::jsonb, 340, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000435', '019a6c00-0001-7000-8000-000000000001', 'der Kurs', 1, 'course', NULL, '{"article":"der","plural":"die Kurse"}'::jsonb, 350, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000436', '019a6c00-0001-7000-8000-000000000001', 'die Lehrerin', 1, 'female teacher', NULL, '{"article":"die","plural":"die Lehrerinnen"}'::jsonb, 360, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000437', '019a6c00-0001-7000-8000-000000000001', 'der Lehrer', 1, 'male teacher', NULL, '{"article":"der","plural":"die Lehrer"}'::jsonb, 370, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000438', '019a6c00-0001-7000-8000-000000000001', 'der Bahnhof', 1, 'train station', NULL, '{"article":"der","plural":"die Bahnhöfe"}'::jsonb, 380, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000439', '019a6c00-0001-7000-8000-000000000001', 'die Straße', 1, 'street', NULL, '{"article":"die","plural":"die Straßen"}'::jsonb, 390, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000440', '019a6c00-0001-7000-8000-000000000001', 'das Geschäft', 1, 'shop', NULL, '{"article":"das","plural":"die Geschäfte"}'::jsonb, 400, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000441', '019a6c00-0001-7000-8000-000000000001', 'der Kaffee', 1, 'coffee', NULL, '{"article":"der","plural":null}'::jsonb, 410, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000442', '019a6c00-0001-7000-8000-000000000001', 'das Wasser', 1, 'water', NULL, '{"article":"das","plural":null}'::jsonb, 420, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000443', '019a6c00-0001-7000-8000-000000000001', 'das Buch', 1, 'book', NULL, '{"article":"das","plural":"die Bücher"}'::jsonb, 430, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000444', '019a6c00-0001-7000-8000-000000000001', 'die Musik', 1, 'music', NULL, '{"article":"die","plural":null}'::jsonb, 440, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000445', '019a6c00-0001-7000-8000-000000000001', 'die Frage', 1, 'question', NULL, '{"article":"die","plural":"die Fragen"}'::jsonb, 450, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000446', '019a6c00-0001-7000-8000-000000000001', 'ich', 5, 'I', NULL, '{}'::jsonb, 460, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000447', '019a6c00-0001-7000-8000-000000000001', 'du', 5, 'you (informal singular)', NULL, '{}'::jsonb, 470, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000448', '019a6c00-0001-7000-8000-000000000001', 'er', 5, 'he', NULL, '{}'::jsonb, 480, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000449', '019a6c00-0001-7000-8000-000000000001', 'sie', 5, 'she; they; you (formal)', 'Personal-pronoun meanings are introduced separately in context.', '{}'::jsonb, 490, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000450', '019a6c00-0001-7000-8000-000000000001', 'es', 5, 'it', NULL, '{}'::jsonb, 500, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000451', '019a6c00-0001-7000-8000-000000000001', 'wir', 5, 'we', NULL, '{}'::jsonb, 510, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000452', '019a6c00-0001-7000-8000-000000000001', 'ihr', 5, 'you (informal plural)', NULL, '{}'::jsonb, 520, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000453', '019a6c00-0001-7000-8000-000000000001', 'Sie', 5, 'you (formal)', NULL, '{}'::jsonb, 530, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000454', '019a6c00-0001-7000-8000-000000000001', 'der', 8, 'the (masculine)', NULL, '{}'::jsonb, 540, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000455', '019a6c00-0001-7000-8000-000000000001', 'die', 8, 'the (feminine; plural)', NULL, '{}'::jsonb, 550, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000456', '019a6c00-0001-7000-8000-000000000001', 'das', 8, 'the (neuter)', NULL, '{}'::jsonb, 560, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000457', '019a6c00-0001-7000-8000-000000000001', 'ein', 8, 'a; an (masculine; neuter)', NULL, '{}'::jsonb, 570, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000458', '019a6c00-0001-7000-8000-000000000001', 'eine', 8, 'a; an (feminine)', NULL, '{}'::jsonb, 580, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000459', '019a6c00-0001-7000-8000-000000000001', 'wer', 5, 'who', NULL, '{}'::jsonb, 590, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000460', '019a6c00-0001-7000-8000-000000000001', 'wie', 4, 'how', NULL, '{}'::jsonb, 600, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000461', '019a6c00-0001-7000-8000-000000000001', 'wo', 4, 'where', NULL, '{}'::jsonb, 610, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000462', '019a6c00-0001-7000-8000-000000000001', 'woher', 4, 'where from', NULL, '{}'::jsonb, 620, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000463', '019a6c00-0001-7000-8000-000000000001', 'was', 5, 'what', NULL, '{}'::jsonb, 630, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000464', '019a6c00-0001-7000-8000-000000000001', 'gut', 3, 'good', NULL, '{}'::jsonb, 640, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000465', '019a6c00-0001-7000-8000-000000000001', 'klein', 3, 'small', NULL, '{}'::jsonb, 650, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000466', '019a6c00-0001-7000-8000-000000000001', 'groß', 3, 'big; tall', NULL, '{}'::jsonb, 660, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000467', '019a6c00-0001-7000-8000-000000000001', 'neu', 3, 'new', NULL, '{}'::jsonb, 670, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000468', '019a6c00-0001-7000-8000-000000000001', 'alt', 3, 'old', NULL, '{}'::jsonb, 680, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000469', '019a6c00-0001-7000-8000-000000000001', 'deutsch', 3, 'German', NULL, '{}'::jsonb, 690, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000470', '019a6c00-0001-7000-8000-000000000001', 'freundlich', 3, 'friendly', NULL, '{}'::jsonb, 700, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000471', '019a6c00-0001-7000-8000-000000000001', 'heute', 4, 'today', NULL, '{}'::jsonb, 710, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000472', '019a6c00-0001-7000-8000-000000000001', 'gern', 4, 'gladly', NULL, '{}'::jsonb, 720, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000473', '019a6c00-0001-7000-8000-000000000001', 'nicht', 4, 'not', NULL, '{}'::jsonb, 730, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000474', '019a6c00-0001-7000-8000-000000000001', 'auch', 4, 'also; too', NULL, '{}'::jsonb, 740, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000475', '019a6c00-0001-7000-8000-000000000001', 'sehr', 4, 'very', NULL, '{}'::jsonb, 750, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000476', '019a6c00-0001-7000-8000-000000000001', 'hier', 4, 'here', NULL, '{}'::jsonb, 760, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000477', '019a6c00-0001-7000-8000-000000000001', 'aus', 6, 'from; out of', NULL, '{}'::jsonb, 770, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000478', '019a6c00-0001-7000-8000-000000000001', 'in', 6, 'in; into', NULL, '{}'::jsonb, 780, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000479', '019a6c00-0001-7000-8000-000000000001', 'mit', 6, 'with', NULL, '{}'::jsonb, 790, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000480', '019a6c00-0001-7000-8000-000000000001', 'nach', 6, 'to; after', NULL, '{}'::jsonb, 800, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000481', '019a6c00-0001-7000-8000-000000000001', 'zu', 6, 'to; at', NULL, '{}'::jsonb, 810, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000482', '019a6c00-0001-7000-8000-000000000001', 'und', 7, 'and', NULL, '{}'::jsonb, 820, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000483', '019a6c00-0001-7000-8000-000000000001', 'aber', 7, 'but', NULL, '{}'::jsonb, 830, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000484', '019a6c00-0001-7000-8000-000000000001', 'eins', 8, 'one', NULL, '{}'::jsonb, 840, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000485', '019a6c00-0001-7000-8000-000000000001', 'zwei', 8, 'two', NULL, '{}'::jsonb, 850, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000486', '019a6c00-0001-7000-8000-000000000001', 'drei', 8, 'three', NULL, '{}'::jsonb, 860, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000487', '019a6c00-0001-7000-8000-000000000001', 'vier', 8, 'four', NULL, '{}'::jsonb, 870, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000488', '019a6c00-0001-7000-8000-000000000001', 'fünf', 8, 'five', NULL, '{}'::jsonb, 880, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000489', '019a6c00-0001-7000-8000-000000000001', 'sechs', 8, 'six', NULL, '{}'::jsonb, 890, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE),
    ('019a6d00-0001-7000-8000-000000000490', '019a6c00-0001-7000-8000-000000000001', 'sieben', 8, 'seven', NULL, '{}'::jsonb, 900, TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL, TRUE)
ON CONFLICT (id) DO NOTHING;

-- Every item belongs to German A1.1. Verbs are Developing core material;
-- the remaining words are introduced supporting material.

INSERT INTO vocabulary_item_level (
    id, vocabulary_item_id, language_level_id, learning_status, priority,
    created_at_utc, updated_at_utc, archived_at_utc, created_by_user_id, updated_by_user_id
)
SELECT
    md5('german-a11-vocabulary-level-' || item.id)::uuid,
    item.id,
    '019a6c00-0001-7000-8000-000000000010',
    CASE WHEN item.part_of_speech = 2 THEN 2 ELSE 1 END,
    CASE WHEN item.part_of_speech = 2 THEN 1 ELSE 2 END,
    TIMESTAMPTZ '2026-11-16 00:00:00+00', NULL, NULL, NULL, NULL
FROM vocabulary_item item
WHERE item.id BETWEEN '019a6d00-0001-7000-8000-000000000401'::uuid
    AND '019a6d00-0001-7000-8000-000000000490'::uuid
ON CONFLICT (vocabulary_item_id, language_level_id) DO NOTHING;

INSERT INTO vocabulary_item_topic (
    id, vocabulary_item_id, vocabulary_topic_id, created_at_utc, updated_at_utc
)
SELECT
    md5('german-a11-vocabulary-topic-' || item.id)::uuid,
    item.id,
    CASE
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000401'::uuid
            AND '019a6d00-0001-7000-8000-000000000404'::uuid
            THEN '019a6d00-0001-7000-8000-000000000301'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000421'::uuid
            AND '019a6d00-0001-7000-8000-000000000424'::uuid
            THEN '019a6d00-0001-7000-8000-000000000301'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000425'::uuid
            AND '019a6d00-0001-7000-8000-000000000430'::uuid
            THEN '019a6d00-0001-7000-8000-000000000302'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000406'::uuid
            AND '019a6d00-0001-7000-8000-000000000420'::uuid
            THEN '019a6d00-0001-7000-8000-000000000303'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000431'::uuid
            AND '019a6d00-0001-7000-8000-000000000432'::uuid
            THEN '019a6d00-0001-7000-8000-000000000303'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000438'::uuid
            AND '019a6d00-0001-7000-8000-000000000445'::uuid
            THEN '019a6d00-0001-7000-8000-000000000303'::uuid
        WHEN item.id BETWEEN '019a6d00-0001-7000-8000-000000000433'::uuid
            AND '019a6d00-0001-7000-8000-000000000437'::uuid
            THEN '019a6d00-0001-7000-8000-000000000304'::uuid
        ELSE '019a6d00-0001-7000-8000-000000000305'::uuid
    END,
    TIMESTAMPTZ '2026-11-16 00:00:00+00',
    NULL
FROM vocabulary_item item
WHERE item.id BETWEEN '019a6d00-0001-7000-8000-000000000401'::uuid
    AND '019a6d00-0001-7000-8000-000000000490'::uuid
ON CONFLICT (vocabulary_item_id, vocabulary_topic_id) DO NOTHING;

-- Assessment links are installed here, rather than in 002, because this script
-- creates the vocabulary items they reference. Every A1.1 question has one
-- primary vocabulary focus; grammar remains linked separately in 002.
INSERT INTO question_vocabulary_item (
    id, question_id, vocabulary_item_id, weight, created_at_utc, updated_at_utc
)
SELECT
    md5('german-a11-question-vocabulary-' || link.question_id)::uuid,
    link.question_id,
    link.vocabulary_item_id,
    link.weight,
    TIMESTAMPTZ '2026-11-17 00:00:00+00',
    NULL
FROM (
    VALUES
        ('019a6c00-0003-7000-8000-000000000101'::uuid, '019a6d00-0001-7000-8000-000000000446'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000102'::uuid, '019a6d00-0001-7000-8000-000000000448'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000103'::uuid, '019a6d00-0001-7000-8000-000000000449'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000104'::uuid, '019a6d00-0001-7000-8000-000000000451'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000105'::uuid, '019a6d00-0001-7000-8000-000000000405'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000106'::uuid, '019a6d00-0001-7000-8000-000000000406'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000107'::uuid, '019a6d00-0001-7000-8000-000000000407'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000108'::uuid, '019a6d00-0001-7000-8000-000000000419'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000109'::uuid, '019a6d00-0001-7000-8000-000000000401'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000110'::uuid, '019a6d00-0001-7000-8000-000000000401'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000111'::uuid, '019a6d00-0001-7000-8000-000000000401'::uuid, 1.0000::numeric),
        ('019a6c00-0003-7000-8000-000000000112'::uuid, '019a6d00-0001-7000-8000-000000000443'::uuid, 0.7500::numeric),
        ('019b1200-0003-7000-8000-000000000101'::uuid, '019a6d00-0001-7000-8000-000000000402'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000102'::uuid, '019a6d00-0001-7000-8000-000000000402'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000103'::uuid, '019a6d00-0001-7000-8000-000000000402'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000104'::uuid, '019a6d00-0001-7000-8000-000000000402'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000105'::uuid, '019a6d00-0001-7000-8000-000000000471'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000106'::uuid, '019a6d00-0001-7000-8000-000000000405'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000107'::uuid, '019a6d00-0001-7000-8000-000000000429'::uuid, 0.7500::numeric),
        ('019b1200-0003-7000-8000-000000000108'::uuid, '019a6d00-0001-7000-8000-000000000414'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000109'::uuid, '019a6d00-0001-7000-8000-000000000460'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000110'::uuid, '019a6d00-0001-7000-8000-000000000462'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000111'::uuid, '019a6d00-0001-7000-8000-000000000461'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000112'::uuid, '019a6d00-0001-7000-8000-000000000410'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000113'::uuid, '019a6d00-0001-7000-8000-000000000421'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000114'::uuid, '019a6d00-0001-7000-8000-000000000432'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000115'::uuid, '019a6d00-0001-7000-8000-000000000443'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000116'::uuid, '019a6d00-0001-7000-8000-000000000433'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000117'::uuid, '019a6d00-0001-7000-8000-000000000437'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000118'::uuid, '019a6d00-0001-7000-8000-000000000423'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000119'::uuid, '019a6d00-0001-7000-8000-000000000431'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000120'::uuid, '019a6d00-0001-7000-8000-000000000426'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000121'::uuid, '019a6d00-0001-7000-8000-000000000473'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000122'::uuid, '019a6d00-0001-7000-8000-000000000438'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000123'::uuid, '019a6d00-0001-7000-8000-000000000441'::uuid, 1.0000::numeric),
        ('019b1200-0003-7000-8000-000000000124'::uuid, '019a6d00-0001-7000-8000-000000000444'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000101'::uuid, '019a6d00-0001-7000-8000-000000000451'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000102'::uuid, '019a6d00-0001-7000-8000-000000000452'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000103'::uuid, '019a6d00-0001-7000-8000-000000000407'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000104'::uuid, '019a6d00-0001-7000-8000-000000000419'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000105'::uuid, '019a6d00-0001-7000-8000-000000000476'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000106'::uuid, '019a6d00-0001-7000-8000-000000000401'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000107'::uuid, '019a6d00-0001-7000-8000-000000000402'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000108'::uuid, '019a6d00-0001-7000-8000-000000000471'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000109'::uuid, '019a6d00-0001-7000-8000-000000000443'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000110'::uuid, '019a6d00-0001-7000-8000-000000000406'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000111'::uuid, '019a6d00-0001-7000-8000-000000000459'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000112'::uuid, '019a6d00-0001-7000-8000-000000000459'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000113'::uuid, '019a6d00-0001-7000-8000-000000000431'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000114'::uuid, '019a6d00-0001-7000-8000-000000000438'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000115'::uuid, '019a6d00-0001-7000-8000-000000000431'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000116'::uuid, '019a6d00-0001-7000-8000-000000000426'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000117'::uuid, '019a6d00-0001-7000-8000-000000000431'::uuid, 1.0000::numeric),
        ('019c6c00-0003-7000-8000-000000000118'::uuid, '019a6d00-0001-7000-8000-000000000473'::uuid, 1.0000::numeric)
) AS link(question_id, vocabulary_item_id, weight)
ON CONFLICT (question_id, vocabulary_item_id) DO NOTHING;

DO $$
BEGIN
    IF (SELECT COUNT(*) FROM vocabulary_item
        WHERE id BETWEEN '019a6d00-0001-7000-8000-000000000401'::uuid
            AND '019a6d00-0001-7000-8000-000000000490'::uuid) <> 90 THEN
        RAISE EXCEPTION 'German A1.1 vocabulary content conflicts with reviewed records.';
    END IF;

    IF (SELECT COUNT(*) FROM question_vocabulary_item qvi
        JOIN question_level ql ON ql.question_id = qvi.question_id
        WHERE ql.language_level_id = '019a6c00-0001-7000-8000-000000000010') <> 54 THEN
        RAISE EXCEPTION 'Every German A1.1 question must link to one primary vocabulary item.';
    END IF;
END $$;

COMMIT;
