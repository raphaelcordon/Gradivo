BEGIN;

ALTER TABLE public.learner
    ADD CONSTRAINT fk_learner_identity_user
    FOREIGN KEY (identity_user_id)
    REFERENCES identity."AspNetUsers"("Id")
    ON DELETE RESTRICT;

COMMIT;
