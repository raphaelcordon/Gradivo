BEGIN;

CREATE TABLE language (
    id UUID NOT NULL,
    code VARCHAR(10) NOT NULL,
    name VARCHAR(100) NOT NULL,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_language PRIMARY KEY (id),
    CONSTRAINT uq_language_code UNIQUE (code)
);

CREATE TABLE language_level (
    id UUID NOT NULL,
    language_id UUID NOT NULL,
    code VARCHAR(20) NOT NULL,
    cefr_level SMALLINT NOT NULL,
    sequence INTEGER NOT NULL,
    display_name VARCHAR(100) NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_language_level PRIMARY KEY (id),
    CONSTRAINT fk_language_level_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT uq_language_level_code UNIQUE (language_id, code),
    CONSTRAINT uq_language_level_sequence UNIQUE (language_id, sequence),
    CONSTRAINT chk_language_level_cefr CHECK (cefr_level IN (1, 2, 3, 4, 5, 6))
);

CREATE TABLE learner (
    id UUID NOT NULL,
    display_name VARCHAR(150) NOT NULL,
    identity_user_id UUID NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_learner PRIMARY KEY (id),
    CONSTRAINT uq_learner_identity_user UNIQUE (identity_user_id)
);

CREATE TABLE learner_language (
    id UUID NOT NULL,
    learner_id UUID NOT NULL,
    language_id UUID NOT NULL,
    target_level_id UUID NULL,
    is_primary BOOLEAN NOT NULL DEFAULT FALSE,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_learner_language PRIMARY KEY (id),
    CONSTRAINT fk_learner_language_learner FOREIGN KEY (learner_id) REFERENCES learner(id),
    CONSTRAINT fk_learner_language_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT fk_learner_language_target_level FOREIGN KEY (target_level_id) REFERENCES language_level(id),
    CONSTRAINT uq_learner_language UNIQUE (learner_id, language_id)
);

CREATE TABLE grammar_topic (
    id UUID NOT NULL,
    language_id UUID NOT NULL,
    parent_topic_id UUID NULL,
    code VARCHAR(100) NOT NULL,
    name VARCHAR(200) NOT NULL,
    description TEXT NULL,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_grammar_topic PRIMARY KEY (id),
    CONSTRAINT fk_grammar_topic_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT fk_grammar_topic_parent FOREIGN KEY (parent_topic_id) REFERENCES grammar_topic(id),
    CONSTRAINT uq_grammar_topic_code UNIQUE (language_id, code)
);

CREATE TABLE grammar_topic_level (
    id UUID NOT NULL,
    grammar_topic_id UUID NOT NULL,
    language_level_id UUID NOT NULL,
    learning_status SMALLINT NOT NULL,
    target_mastery NUMERIC(5,4) NULL,
    priority SMALLINT NOT NULL DEFAULT 1,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    CONSTRAINT pk_grammar_topic_level PRIMARY KEY (id),
    CONSTRAINT fk_grammar_topic_level_topic FOREIGN KEY (grammar_topic_id) REFERENCES grammar_topic(id),
    CONSTRAINT fk_grammar_topic_level_level FOREIGN KEY (language_level_id) REFERENCES language_level(id),
    CONSTRAINT uq_grammar_topic_level UNIQUE (grammar_topic_id, language_level_id),
    CONSTRAINT chk_grammar_topic_level_status CHECK (learning_status IN (1, 2, 3)),
    CONSTRAINT chk_grammar_topic_level_mastery CHECK (target_mastery IS NULL OR target_mastery BETWEEN 0 AND 1),
    CONSTRAINT chk_grammar_topic_level_priority CHECK (priority BETWEEN 1 AND 5)
);

CREATE TABLE vocabulary_item (
    id UUID NOT NULL,
    language_id UUID NOT NULL,
    lemma VARCHAR(250) NOT NULL,
    part_of_speech SMALLINT NOT NULL,
    translation VARCHAR(500) NULL,
    notes TEXT NULL,
    lexical_data JSONB NOT NULL DEFAULT '{}'::jsonb,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_vocabulary_item PRIMARY KEY (id),
    CONSTRAINT fk_vocabulary_item_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT chk_vocabulary_item_part_of_speech CHECK (part_of_speech IN (1, 2, 3, 4, 5, 6, 7, 8))
);

CREATE TABLE vocabulary_topic (
    id UUID NOT NULL,
    language_id UUID NOT NULL,
    code VARCHAR(100) NOT NULL,
    name VARCHAR(200) NOT NULL,
    description TEXT NULL,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_vocabulary_topic PRIMARY KEY (id),
    CONSTRAINT fk_vocabulary_topic_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT uq_vocabulary_topic_code UNIQUE (language_id, code)
);

CREATE TABLE vocabulary_item_topic (
    id UUID NOT NULL,
    vocabulary_item_id UUID NOT NULL,
    vocabulary_topic_id UUID NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_vocabulary_item_topic PRIMARY KEY (id),
    CONSTRAINT fk_vocabulary_item_topic_item FOREIGN KEY (vocabulary_item_id) REFERENCES vocabulary_item(id),
    CONSTRAINT fk_vocabulary_item_topic_topic FOREIGN KEY (vocabulary_topic_id) REFERENCES vocabulary_topic(id),
    CONSTRAINT uq_vocabulary_item_topic UNIQUE (vocabulary_item_id, vocabulary_topic_id)
);

CREATE TABLE vocabulary_item_level (
    id UUID NOT NULL,
    vocabulary_item_id UUID NOT NULL,
    language_level_id UUID NOT NULL,
    learning_status SMALLINT NOT NULL,
    priority SMALLINT NOT NULL DEFAULT 1,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    CONSTRAINT pk_vocabulary_item_level PRIMARY KEY (id),
    CONSTRAINT fk_vocabulary_item_level_item FOREIGN KEY (vocabulary_item_id) REFERENCES vocabulary_item(id),
    CONSTRAINT fk_vocabulary_item_level_level FOREIGN KEY (language_level_id) REFERENCES language_level(id),
    CONSTRAINT uq_vocabulary_item_level UNIQUE (vocabulary_item_id, language_level_id),
    CONSTRAINT chk_vocabulary_item_level_status CHECK (learning_status IN (1, 2, 3)),
    CONSTRAINT chk_vocabulary_item_level_priority CHECK (priority BETWEEN 1 AND 5)
);

CREATE TABLE question (
    id UUID NOT NULL,
    language_id UUID NOT NULL,
    question_type SMALLINT NOT NULL,
    prompt TEXT NOT NULL,
    configuration JSONB NOT NULL,
    difficulty SMALLINT NULL,
    explanation TEXT NULL,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    archived_at_utc TIMESTAMPTZ NULL,
    created_by_user_id UUID NULL,
    updated_by_user_id UUID NULL,
    is_published BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_question PRIMARY KEY (id),
    CONSTRAINT fk_question_language FOREIGN KEY (language_id) REFERENCES language(id),
    CONSTRAINT chk_question_type CHECK (question_type IN (1, 2, 3, 4)),
    CONSTRAINT chk_question_difficulty CHECK (difficulty IS NULL OR difficulty BETWEEN 1 AND 5)
);

CREATE TABLE question_level (
    id UUID NOT NULL,
    question_id UUID NOT NULL,
    language_level_id UUID NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_question_level PRIMARY KEY (id),
    CONSTRAINT fk_question_level_question FOREIGN KEY (question_id) REFERENCES question(id),
    CONSTRAINT fk_question_level_level FOREIGN KEY (language_level_id) REFERENCES language_level(id),
    CONSTRAINT uq_question_level UNIQUE (question_id, language_level_id)
);

CREATE TABLE question_grammar_topic (
    id UUID NOT NULL,
    question_id UUID NOT NULL,
    grammar_topic_id UUID NOT NULL,
    weight NUMERIC(5,4) NOT NULL DEFAULT 1,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_question_grammar_topic PRIMARY KEY (id),
    CONSTRAINT fk_question_grammar_topic_question FOREIGN KEY (question_id) REFERENCES question(id),
    CONSTRAINT fk_question_grammar_topic_topic FOREIGN KEY (grammar_topic_id) REFERENCES grammar_topic(id),
    CONSTRAINT uq_question_grammar_topic UNIQUE (question_id, grammar_topic_id),
    CONSTRAINT chk_question_grammar_topic_weight CHECK (weight > 0 AND weight <= 1)
);

CREATE TABLE question_vocabulary_item (
    id UUID NOT NULL,
    question_id UUID NOT NULL,
    vocabulary_item_id UUID NOT NULL,
    weight NUMERIC(5,4) NOT NULL DEFAULT 1,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_question_vocabulary_item PRIMARY KEY (id),
    CONSTRAINT fk_question_vocabulary_item_question FOREIGN KEY (question_id) REFERENCES question(id),
    CONSTRAINT fk_question_vocabulary_item_item FOREIGN KEY (vocabulary_item_id) REFERENCES vocabulary_item(id),
    CONSTRAINT uq_question_vocabulary_item UNIQUE (question_id, vocabulary_item_id),
    CONSTRAINT chk_question_vocabulary_item_weight CHECK (weight > 0 AND weight <= 1)
);

CREATE TABLE question_attempt (
    id UUID NOT NULL,
    learner_id UUID NOT NULL,
    question_id UUID NOT NULL,
    response JSONB NOT NULL,
    is_correct BOOLEAN NOT NULL,
    score NUMERIC(5,4) NOT NULL,
    answered_at_utc TIMESTAMPTZ NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_question_attempt PRIMARY KEY (id),
    CONSTRAINT fk_question_attempt_learner FOREIGN KEY (learner_id) REFERENCES learner(id),
    CONSTRAINT fk_question_attempt_question FOREIGN KEY (question_id) REFERENCES question(id),
    CONSTRAINT chk_question_attempt_score CHECK (score BETWEEN 0 AND 1)
);

CREATE INDEX idx_language_level_language ON language_level(language_id);
CREATE INDEX idx_grammar_topic_language ON grammar_topic(language_id);
CREATE INDEX idx_grammar_topic_parent ON grammar_topic(parent_topic_id);
CREATE INDEX idx_grammar_topic_level_level ON grammar_topic_level(language_level_id);
CREATE INDEX idx_vocabulary_item_language ON vocabulary_item(language_id);
CREATE INDEX idx_vocabulary_topic_language ON vocabulary_topic(language_id);
CREATE INDEX idx_vocabulary_item_level_level ON vocabulary_item_level(language_level_id);
CREATE INDEX idx_question_language ON question(language_id);
CREATE INDEX idx_question_level_level ON question_level(language_level_id);
CREATE INDEX idx_question_attempt_learner ON question_attempt(learner_id);
CREATE INDEX idx_question_attempt_question ON question_attempt(question_id);
CREATE INDEX idx_question_attempt_learner_answered ON question_attempt(learner_id, answered_at_utc DESC);

COMMIT;
