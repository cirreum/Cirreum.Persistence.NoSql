# Changelog

All notable changes to **Cirreum.Persistence.NoSql** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

For detailed migration steps on major version bumps, see the per-version migration
guides linked at the bottom of each entry.

---

## [Unreleased]

### Breaking

- Targets `net11.0` only. Applications on .NET 8, 9 and 10 stay on 1.x. See
  [MIGRATION-v2.md](MIGRATION-v2.md).
- `IEtagEntity.Etag` has a setter, and `Entity.Etag` and `EtagEntity.Etag` are `get; set;` instead
  of `get; init;`. A provider can store the new etag on the entity it returns from a write.
- `QueryAsync(parameterizedQuery, parameters)` takes `object?` values instead of strings, so a
  query can compare numbers, booleans and dates.

### Changed

- `Cirreum.Result` is on 3.0.0.

## [1.1.1] - 2026-12-19

### Fixed

- `UpdateAsync(entity)` compiles. Without a second argument the call matched two overloads
  equally well (CS0121), so a cancellation token or an `ignoreEtag` value was needed to choose
  one. `ignoreEtag` is now required on the overload that has it, and `UpdateAsync(entity)`
  verifies the etag. Every call that compiled before still does.
- `TimeToLive` returns `Timeout.InfiniteTimeSpan` for an entity that never expires. It returned
  minus one second, so a value that was set did not compare equal when read back. The stored
  value is still `-1`, and minus one second is still accepted when setting.
- `UniqueKeyAttribute` declares `propertyPath` and `PropertyPath` as nullable. `null` was
  documented to derive the path from the property, but passing it gave a compiler warning.
- Documentation:
  - `ModifiedOn` and `TimeToLive` are not stored and cannot be used in a query. Use
    `ModifiedOnRaw` to query by modification time.
  - `DeleteAsync` and `DeleteAsBatchAsync` state that a soft delete throws
    `InvalidOperationException` when the entity does not implement `IDeletableEntity`.
  - `CreateAsync` states that a provider can change the entity's id to include the partition key.
  - `IPatchOperationBuilder<TEntity>` states the limit of ten operations, eight for an
    `IAuditableEntity`.
  - References to `IItemWithEtag`, which does not exist, now name `IEtagEntity`.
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
