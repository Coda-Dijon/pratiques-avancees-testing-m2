CREATE TABLE IF NOT EXISTS parties
(
    id            uuid PRIMARY KEY,
    terrain       text    NOT NULL,
    nb_galinettes integer NOT NULL,
    status        text    NOT NULL
);

CREATE TABLE IF NOT EXISTS chasseurs
(
    partie_id        uuid    NOT NULL REFERENCES parties (id) ON DELETE CASCADE,
    ordre            integer NOT NULL,
    nom              text    NOT NULL,
    balles_restantes integer NOT NULL,
    nb_galinettes    integer NOT NULL,
    PRIMARY KEY (partie_id, ordre)
);

CREATE TABLE IF NOT EXISTS events
(
    partie_id uuid      NOT NULL REFERENCES parties (id) ON DELETE CASCADE,
    ordre     integer   NOT NULL,
    date      timestamp NOT NULL,
    message   text      NOT NULL,
    PRIMARY KEY (partie_id, ordre)
);
