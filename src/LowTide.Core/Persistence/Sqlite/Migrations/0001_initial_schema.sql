PRAGMA foreign_keys = ON;

CREATE TABLE save_meta (
    id INTEGER PRIMARY KEY CHECK (id = 1),
    slot_key TEXT NOT NULL UNIQUE,
    game_version TEXT NOT NULL,
    schema_version INTEGER NOT NULL DEFAULT 1 CHECK (schema_version >= 1),
    world_seed INTEGER NOT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL,
    mod_manifest_json TEXT NOT NULL DEFAULT '{}',
    player_display_name TEXT NOT NULL DEFAULT '',
    pronoun_tokens_json TEXT NOT NULL DEFAULT '{}'
);

CREATE TABLE world_state (
    id INTEGER PRIMARY KEY CHECK (id = 1),
    season_day INTEGER NOT NULL DEFAULT 1 CHECK (season_day >= 1),
    season_length_days INTEGER NOT NULL DEFAULT 90 CHECK (season_length_days >= 1),
    current_slot TEXT NOT NULL DEFAULT 'morning'
        CHECK (current_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    player_money INTEGER NOT NULL DEFAULT 0,
    player_energy INTEGER NOT NULL DEFAULT 100 CHECK (player_energy BETWEEN 0 AND 100),
    relationship_mode TEXT NOT NULL DEFAULT 'undecided'
        CHECK (relationship_mode IN ('undecided', 'exclusive', 'secret_harem', 'open_harem'))
);

CREATE TABLE character_state (
    character_id TEXT PRIMARY KEY NOT NULL,
    display_name TEXT NOT NULL,
    age INTEGER NOT NULL CHECK (age >= 18),
    in_active_roster INTEGER NOT NULL DEFAULT 0 CHECK (in_active_roster IN (0, 1)),
    state_json TEXT NOT NULL DEFAULT '{}',
    last_seen_day INTEGER CHECK (last_seen_day IS NULL OR last_seen_day >= 1)
);

CREATE INDEX ix_character_state_active
    ON character_state (in_active_roster, character_id);

CREATE TABLE npc_bonds (
    character_id TEXT PRIMARY KEY NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    affection INTEGER NOT NULL DEFAULT 0 CHECK (affection BETWEEN 0 AND 100),
    trust INTEGER NOT NULL DEFAULT 0 CHECK (trust BETWEEN 0 AND 100),
    attraction INTEGER NOT NULL DEFAULT 0 CHECK (attraction BETWEEN 0 AND 100),
    jealousy INTEGER NOT NULL DEFAULT 0 CHECK (jealousy BETWEEN 0 AND 100),
    suspicion INTEGER NOT NULL DEFAULT 0 CHECK (suspicion BETWEEN 0 AND 100)
);

CREATE TABLE npc_social_bonds (
    source_character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    target_character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    friendship INTEGER NOT NULL DEFAULT 0 CHECK (friendship BETWEEN 0 AND 100),
    gossip_trust INTEGER NOT NULL DEFAULT 0 CHECK (gossip_trust BETWEEN 0 AND 100),
    PRIMARY KEY (source_character_id, target_character_id),
    CHECK (source_character_id <> target_character_id)
);

CREATE TABLE known_facts (
    fact_id TEXT PRIMARY KEY NOT NULL,
    character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    fact_key TEXT NOT NULL,
    value_json TEXT NOT NULL,
    learned_day INTEGER NOT NULL CHECK (learned_day >= 1),
    learned_slot TEXT NOT NULL
        CHECK (learned_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    source_type TEXT NOT NULL
        CHECK (source_type IN ('direct', 'phone', 'gossip', 'system')),
    source_character_id TEXT
        REFERENCES character_state (character_id) ON DELETE SET NULL,
    shareability TEXT NOT NULL DEFAULT 'mundane'
        CHECK (shareability IN ('mundane', 'romantic', 'alibi')),
    UNIQUE (character_id, fact_key)
);

CREATE INDEX ix_known_facts_character
    ON known_facts (character_id, learned_day, learned_slot);

CREATE TABLE chat_channels (
    channel_id TEXT PRIMARY KEY NOT NULL,
    channel_type TEXT NOT NULL CHECK (channel_type IN ('dm', 'house_group_chat')),
    title TEXT NOT NULL DEFAULT '',
    owner_character_id TEXT
        REFERENCES character_state (character_id) ON DELETE SET NULL
);

CREATE TABLE chat_channel_participants (
    channel_id TEXT NOT NULL
        REFERENCES chat_channels (channel_id) ON DELETE CASCADE,
    character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    PRIMARY KEY (channel_id, character_id)
);

CREATE TABLE chat_messages (
    message_id TEXT PRIMARY KEY NOT NULL,
    channel_id TEXT NOT NULL
        REFERENCES chat_channels (channel_id) ON DELETE CASCADE,
    sender_kind TEXT NOT NULL CHECK (sender_kind IN ('player', 'npc', 'system')),
    sender_character_id TEXT
        REFERENCES character_state (character_id) ON DELETE SET NULL,
    body TEXT NOT NULL,
    sent_day INTEGER NOT NULL CHECK (sent_day >= 1),
    sent_slot TEXT NOT NULL
        CHECK (sent_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    created_at_utc TEXT NOT NULL,
    read_by_player INTEGER NOT NULL DEFAULT 0 CHECK (read_by_player IN (0, 1)),
    CHECK (
        (sender_kind = 'npc' AND sender_character_id IS NOT NULL) OR
        (sender_kind IN ('player', 'system') AND sender_character_id IS NULL)
    )
);

CREATE INDEX ix_chat_messages_channel
    ON chat_messages (channel_id, sent_day, sent_slot, created_at_utc);

CREATE TABLE story_posts (
    post_id TEXT PRIMARY KEY NOT NULL,
    author_character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    caption TEXT NOT NULL DEFAULT '',
    asset_path TEXT NOT NULL,
    created_day INTEGER NOT NULL CHECK (created_day >= 1),
    created_slot TEXT NOT NULL
        CHECK (created_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    known_facts_json TEXT NOT NULL DEFAULT '[]'
);

CREATE TABLE story_views (
    post_id TEXT NOT NULL
        REFERENCES story_posts (post_id) ON DELETE CASCADE,
    viewer_character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    viewed_at_utc TEXT NOT NULL,
    PRIMARY KEY (post_id, viewer_character_id)
);

CREATE TABLE pending_message_events (
    event_id TEXT PRIMARY KEY NOT NULL,
    character_id TEXT NOT NULL
        REFERENCES character_state (character_id) ON DELETE CASCADE,
    event_key TEXT NOT NULL UNIQUE,
    due_day INTEGER NOT NULL CHECK (due_day >= 1),
    due_slot TEXT NOT NULL
        CHECK (due_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    remaining_slots INTEGER NOT NULL CHECK (remaining_slots >= 0),
    payload_json TEXT NOT NULL DEFAULT '{}'
);

CREATE TABLE completed_events (
    event_id TEXT PRIMARY KEY NOT NULL,
    event_type TEXT NOT NULL,
    character_id TEXT
        REFERENCES character_state (character_id) ON DELETE SET NULL,
    completed_day INTEGER NOT NULL CHECK (completed_day >= 1),
    completed_slot TEXT NOT NULL
        CHECK (completed_slot IN ('morning', 'afternoon', 'evening', 'late_night')),
    completed_at_utc TEXT NOT NULL,
    result_json TEXT NOT NULL DEFAULT '{}'
);

CREATE TABLE ink_snapshots (
    snapshot_id TEXT PRIMARY KEY NOT NULL,
    story_id TEXT NOT NULL,
    knot_name TEXT NOT NULL,
    state_json TEXT NOT NULL,
    captured_at_utc TEXT NOT NULL
);

CREATE TRIGGER npc_bonds_active_insert
BEFORE INSERT ON npc_bonds
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'npc_bonds requires an active-roster character');
END;

CREATE TRIGGER npc_bonds_active_update
BEFORE UPDATE OF character_id ON npc_bonds
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'npc_bonds requires an active-roster character');
END;

CREATE TRIGGER npc_social_bonds_active_insert
BEFORE INSERT ON npc_social_bonds
WHEN
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.source_character_id), 0) <> 1
    OR
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.target_character_id), 0) <> 1
BEGIN
    SELECT RAISE(ABORT, 'npc_social_bonds require active-roster characters');
END;

CREATE TRIGGER npc_social_bonds_active_update
BEFORE UPDATE OF source_character_id, target_character_id ON npc_social_bonds
WHEN
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.source_character_id), 0) <> 1
    OR
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.target_character_id), 0) <> 1
BEGIN
    SELECT RAISE(ABORT, 'npc_social_bonds require active-roster characters');
END;

CREATE TRIGGER known_facts_active_insert
BEFORE INSERT ON known_facts
WHEN
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id), 0) <> 1
    OR
    (
        NEW.source_character_id IS NOT NULL
        AND COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.source_character_id), 0) <> 1
    )
BEGIN
    SELECT RAISE(ABORT, 'known_facts require active-roster characters');
END;

CREATE TRIGGER known_facts_active_update
BEFORE UPDATE OF character_id, source_character_id ON known_facts
WHEN
    COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id), 0) <> 1
    OR
    (
        NEW.source_character_id IS NOT NULL
        AND COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.source_character_id), 0) <> 1
    )
BEGIN
    SELECT RAISE(ABORT, 'known_facts require active-roster characters');
END;

CREATE TRIGGER chat_participants_active_insert
BEFORE INSERT ON chat_channel_participants
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'chat participants must be active-roster characters');
END;

CREATE TRIGGER chat_messages_active_sender_insert
BEFORE INSERT ON chat_messages
WHEN
    NEW.sender_kind = 'npc'
    AND COALESCE((SELECT in_active_roster FROM character_state WHERE character_id = NEW.sender_character_id), 0) <> 1
BEGIN
    SELECT RAISE(ABORT, 'NPC message senders must be active-roster characters');
END;

CREATE TRIGGER story_posts_active_author_insert
BEFORE INSERT ON story_posts
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.author_character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'story authors must be active-roster characters');
END;

CREATE TRIGGER story_views_active_viewer_insert
BEFORE INSERT ON story_views
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.viewer_character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'story viewers must be active-roster characters');
END;

CREATE TRIGGER pending_events_active_character_insert
BEFORE INSERT ON pending_message_events
WHEN COALESCE(
    (SELECT in_active_roster FROM character_state WHERE character_id = NEW.character_id),
    0
) <> 1
BEGIN
    SELECT RAISE(ABORT, 'pending message events require an active-roster character');
END;

PRAGMA user_version = 1;
