# Cirreum.Persistence.NoSql 2.0.0-preview.1 — NoSQL persistence on .NET 11

The first preview of Cirreum.Persistence.NoSql 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** Applications on .NET 8, 9 and 10 stay on 1.x, which continues to be serviced.

**`Etag` can be set.** A provider can store the new etag on the entity it returns from a write, without
reading the document back.

**Query parameters can be any type.** They were strings, so a parameterized query could not compare a number
such as `ModifiedOnRaw`.

**On the `Cirreum.Result` 3.0.0 preview.** Everything in 1.1.1 is included.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). The compiler finds every change. This is a prerelease; the
2.0.0 surface may still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
