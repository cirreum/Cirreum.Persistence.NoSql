# Cirreum.Persistence.NoSql 1.1.0 — Time-to-live is persisted

Time-to-live on an entity was never written to storage. This release fixes that, lets a
time-to-live be cleared, validates the value, and adds an attribute for the default
time-to-live of a container.

Additive, with one behavior change: `TimeToLive` now throws on values that cannot be stored.

---

## Why this release exists

`Entity` and `TimeToLiveEntity` keep the time-to-live in a private field named `ttl` in the
stored document. The field carried `[JsonPropertyName]` only, and System.Text.Json does not
serialize a non-public member unless it is also marked `[JsonInclude]`. The value was
therefore dropped on every write and never read back. Any entity that set `TimeToLive` was
stored without it and did not expire.

---

## What's fixed

### `TimeToLive` is written and read

```csharp
var message = new SmsMessage { TimeToLive = TimeSpan.FromDays(30) };
// stored document now contains "ttl": 2592000
```

Documents written by earlier versions have no `ttl`. They are unchanged until they are next
saved with a value, or until their container has a default time-to-live.

### `TimeToLive` can be cleared

```csharp
entity.TimeToLive = null;   // "ttl" is omitted; the container default applies
```

A `null` assignment was previously ignored.

---

## What's new

### `DefaultTimeToLiveAttribute`

```csharp
[Container("messages")]
[DefaultTimeToLive(days: 730)]
public sealed record SmsMessage : Entity { }
```

Declares the default time-to-live of the entity's container. The parts (`days`, `hours`,
`minutes`, `seconds`) are added together and must total at least one second. The attribute
can be placed on any entity, with or without `ITimeToLiveEntity`.

A persistence provider applies the value when it creates the container. An existing
container is not modified; changing or removing the attribute does not change it either.

---

## What changed

### `TimeToLive` validates its value

| Value | Before | Now |
|---|---|---|
| `null` | ignored | clears the value |
| One second or more | stored as whole seconds | unchanged |
| `Timeout.InfiniteTimeSpan` | stored as `0` | stored as `-1` (never expire) |
| `TimeSpan.Zero`, under one second, other negatives | stored as `0` or a negative number | `ArgumentOutOfRangeException` |

None of the previous values reached storage, so no stored data is affected.

---

## Upgrading

No code changes are required. After upgrading, entities that set `TimeToLive` begin to
expire, provided time-to-live is enabled on their container.
