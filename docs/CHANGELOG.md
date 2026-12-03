# Changelog

All notable changes to **Cirreum.Persistence.NoSql** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

For detailed migration steps on major version bumps, see the per-version migration
guides linked at the bottom of each entry.

---

## [Unreleased]

## [1.1.0] - 2026-12-03

### Added

- `DefaultTimeToLiveAttribute` declares the default time-to-live of an entity's container,
  as named parts that are added together: `[DefaultTimeToLive(days: 730)]`. The total must
  be at least one second. The attribute can be placed on any entity; it does not require
  `ITimeToLiveEntity`. A persistence provider applies it when it creates the container and
  does not modify an existing container.

### Changed

- `TimeToLive` now rejects values that cannot be stored. A value under one second (including
  `TimeSpan.Zero` and negative durations) or over `int.MaxValue` seconds throws
  `ArgumentOutOfRangeException`. `Timeout.InfiniteTimeSpan` means "never expire" and is
  stored as `-1`. Previously these values were truncated to whole seconds and assigned.

### Fixed

- `Entity.TimeToLive` and `TimeToLiveEntity.TimeToLive` were never persisted. The backing
  `ttl` field is private and carried only `[JsonPropertyName]`, which System.Text.Json
  ignores on non-public members, so `ttl` was neither written to nor read from the stored
  document. The field is now marked `[JsonInclude]`. Documents written by earlier versions
  have no `ttl` and are unaffected until they are next saved with a value.
- Setting `TimeToLive` to `null` now clears the value. Previously a `null` assignment was
  ignored and a time-to-live, once set, could not be removed from the entity.

## [1.0.12] and earlier

Releases up to 1.0.12 predate this file. See the
[GitHub releases](https://github.com/cirreum/Cirreum.Persistence.NoSql/releases) for their notes.
