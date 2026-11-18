BEGIN;

CREATE TABLE learner_vocabulary_item (
    id UUID NOT NULL,
    learner_id UUID NOT NULL,
    vocabulary_item_id UUID NOT NULL,
    self_assessment_status SMALLINT NOT NULL,
    is_practice_priority BOOLEAN NOT NULL DEFAULT FALSE,
    self_assessed_at_utc TIMESTAMPTZ NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL,
    updated_at_utc TIMESTAMPTZ NULL,
    CONSTRAINT pk_learner_vocabulary_item PRIMARY KEY (id),
    CONSTRAINT fk_learner_vocabulary_item_learner
        FOREIGN KEY (learner_id) REFERENCES learner(id) ON DELETE RESTRICT,
    CONSTRAINT fk_learner_vocabulary_item_vocabulary_item
        FOREIGN KEY (vocabulary_item_id) REFERENCES vocabulary_item(id) ON DELETE RESTRICT,
    CONSTRAINT uq_learner_vocabulary_item UNIQUE (learner_id, vocabulary_item_id),
    CONSTRAINT chk_learner_vocabulary_item_self_assessment_status
        CHECK (self_assessment_status IN (1, 2, 3))
);

CREATE INDEX idx_learner_vocabulary_item_learner_status
    ON learner_vocabulary_item(learner_id, self_assessment_status);

CREATE INDEX idx_learner_vocabulary_item_learner_practice_priority
    ON learner_vocabulary_item(learner_id, is_practice_priority);

CREATE INDEX idx_learner_vocabulary_item_vocabulary_item
    ON learner_vocabulary_item(vocabulary_item_id);

COMMIT;
