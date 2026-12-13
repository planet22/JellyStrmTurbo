# StrmTurbo for Jellyfin

Jellyfin plugin that makes remote `.strm` URLs play directly on the client instead of being proxied or transcoded through the Jellyfin server.

## How it works

An MVC result filter intercepts `POST /Items/{id}/PlaybackInfo` responses. For every media source that is remote HTTP(S) (`IsRemote`, `Protocol = Http`), it sets:

- `SupportsDirectPlay = true`, so the client opens `MediaSourceInfo.Path` (the URL in the `.strm`) itself
- `SupportsDirectStream = false` (optional, configurable)
- `SupportsTranscoding = false` and clears the transcoding URL (optional, configurable), so the server never proxies the video bytes

Built against Jellyfin 12.0.0 (.NET 10).

## Caveats

- The client makes the final decision. Native players (ExoPlayer, mpv, AVPlayer) generally open the URL directly. Browsers may fail if the remote host lacks CORS headers or uses an unsupported container.
- The client device must be able to reach the remote host, and no custom HTTP headers can be injected, so tokens must be in the URL.
- Direct Play only works if the client accepts the source's codec and container. Pair this with a plugin that probes strm media info (such as [JellyStrmToolTurbo](https://github.com/planet22/JellyStrmToolTurbo)) so streams are not reported as "unknown".

## Settings

- **Force Direct Play for remote strm sources** (default on)
- **Disable transcoding for those sources** (default on)
- **Also allow Direct Stream** (default off)

## Build

```
dotnet build -c Release
```

Copy `bin/Release/net10.0/Jellyfin.Plugin.StrmTurbo.dll` into a `StrmTurbo` folder under Jellyfin's `plugins` directory and restart.

## Status

Initial scaffold, not yet tested against a running Jellyfin server.
