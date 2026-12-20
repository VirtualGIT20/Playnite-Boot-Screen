# Playnite Boot Screen 0.9.0

Version 0.9.0 adds a configurable video selection mode so the boot video can be chosen at random from the managed media library while keeping the existing single-video behavior as the default.

## Highlights

- **Random video selection** — choose **Single video** (default) or **Random from video library** in settings. In random mode PBS picks one video from the managed `Runtime\media` folder on every launch and logs the selected file.
- **Safe fallback** — if the configured library is empty or some files are missing at launch, PBS skips unavailable entries; when no library video is available, it falls back to the configured `videoPath` with a warning instead of failing.
- **WebM compatibility preserved** — in random mode the `.mkv` compatibility aliases are generated and retained for every WebM in the pool; single-video mode cache cleanup remains unchanged.
- **Streaming consistency** — with streaming preload enabled, the Preload host picks one library video for the whole Preload/Continue session so the intro does not change between prep and continue.

## Compatibility

Existing 0.8.x settings migrate in place and keep selecting the configured single video. `config.json` moves to version 4 and adds `videoSelectionMode` and `videoLibraryPaths` while still writing `videoPath`. The runtime is updated to 1.0.14; the extension keeps .NET Framework 4.6.2 and Playnite SDK 6.16.0.
