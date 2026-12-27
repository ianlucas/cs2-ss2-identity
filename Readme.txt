identity_url ""
    URL endpoint for fetching player identity data. Leave empty to ask the
    orchestrator that started the server, if any. The platform then has to
    answer the question "identity:user".

identity_strict true
    Kick players when their identity data cannot be retrieved.

identity_force_nickname true
    Override player nicknames with their identity nickname.

identity_force_rating true
    Override player ratings with their identity rating.

identity_fallback_avatar ""
    Avatar for players without one in their identity data. Can be a URL or a
    file relative to the csgo directory (e.g. "avatars/fallback.png"), and is
    loaded as soon as the value changes. Leave empty to use Steam avatars.
