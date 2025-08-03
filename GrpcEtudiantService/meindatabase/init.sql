CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- ============================
-- Table etudiants
-- ============================

CREATE TABLE IF NOT EXISTS etudiants (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nom VARCHAR(100) NOT NULL,
    prenom VARCHAR(100) NOT NULL,
    ville VARCHAR(100) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    deleted_at TIMESTAMPTZ
);
INSERT INTO etudiants (id, nom, prenom, ville, created_at)
VALUES 
  (gen_random_uuid(), 'Fall', 'Moussa', 'Dakar', NOW()),
  (gen_random_uuid(), 'Dirane', 'Serges', 'Hamm', NOW());
