identity_url ""
    URL endpoint for fetching player identity data.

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

Avatars

    The identity data may include an optional "avatar" field with the URL of
    the player's avatar.

    Avatars must be PNG images of up to 16 KB, 64x64 is the size the game
    expects. The plugin turns on sv_reliableavatardata when there's an avatar
    to show. Use identity_fallback_avatar instead of the game's own
    avatars/default.png.
