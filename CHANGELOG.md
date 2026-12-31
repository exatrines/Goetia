# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.2.0] - 2026-12-31

### Added

- DMAD module: Kefka Says (Grand Cross spread Support → Bind, spread DPS → Attack).

### Fixed

- Skip actors with no cast info when detecting mechanic start casts, so DMAD P3 no longer logs a NullReferenceException.

## [1.1.2] - 2026-10-19

### Added

- Settings Debug page: Copy JSON for HUD Action Bar visibility and coordinates, plugin settings, and module options.

### Fixed

- Hotbar frames also follow the on-screen bar that is currently showing the chosen hotbar set, and still draw when the addon root is not flagged visible.

## [1.1.1] - 2026-10-18

### Fixed

- Hotbar highlights now draw on the HUD Action Bar chosen in Settings (1–10), not on whichever bar currently shows that hotbar set. Frames still draw when the slot frame node is hidden.

## [1.1.0] - 2026-09-26

### Added

- DSR modules: Wrath of the Heavens (Thunderstruck → Stop) and Wroth Flames (Spreading → Attack, Entangled → Bind, remaining → Stop).
- Plugin page from the title-bar heart and the sidebar icon, with GitHub, Discord, and Support links.

### Changed

- Replace the plugin icon with the Goetia G mark on the kit frame.
- TOP Sigma / Omega wait until Near/Far World appears before assigning Remaining.
- Preview outline colors: Attack yellow, Bind purple, Stop red.
- Update MirageUI.

## [1.0.2] - 2026-08-14

### Added

- Plugin icon for Dalamud installer and in-game plugin list.

### Changed

- Point installer screenshot (`ImageUrls`) at the `main` branch.
- Clarify README setup, modules, and party-list wording.

## [1.0.1] - 2026-08-14

### Added

- README hero and plugin installer screenshot (party list Attack / Bind / Stop highlights).

## [1.0.0] - 2026-08-14

### Added

- Manual mark assist: highlight Attack / Bind / Stop hotbar slots by party HUD order (`<1>`–`<8>`). Never issues `/mk`.
- TOP modules: Run Dynamis Delta, Sigma, and Omega (C#).
- Main window: module list with enable toggles, per-module Rules and Options, and an eye icon for the Preview overlay.
- Settings: Hotbars (role mapping, assignment table, preview checkboxes) and Style (outline thickness).
- Preview overlay: party seats × hotbars and which source is driving highlights (close with ×).
- Per-rule outline colors (Near/Far World red, Dynamis stacks purple, Remaining yellow; reload resets to defaults).

[Unreleased]: https://github.com/exatrines/Goetia/compare/v1.2.0...HEAD
[1.2.0]: https://github.com/exatrines/Goetia/releases/tag/v1.2.0
[1.1.2]: https://github.com/exatrines/Goetia/releases/tag/v1.1.2
[1.1.1]: https://github.com/exatrines/Goetia/releases/tag/v1.1.1
[1.1.0]: https://github.com/exatrines/Goetia/releases/tag/v1.1.0
[1.0.2]: https://github.com/exatrines/Goetia/releases/tag/v1.0.2
[1.0.1]: https://github.com/exatrines/Goetia/releases/tag/v1.0.1
[1.0.0]: https://github.com/exatrines/Goetia/releases/tag/v1.0.0
