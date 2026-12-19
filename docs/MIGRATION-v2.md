# Cirreum.Persistence.NoSql v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also lets a persistence provider store a new etag on the entity
it returns, and lets a parameterized query use values that are not strings.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net8.0`, `net9.0`, `net10.0` | `net11.0`. Older applications stay on 1.x. |
| `IEtagEntity.Etag { get; }` | `Etag { get; set; }`. Affects a type that implements `IEtagEntity` itself. |
| `IEnumerable<KeyValuePair<string, string>>` in `QueryAsync` | `IEnumerable<KeyValuePair<string, object?>>` |

## New Capabilities

- **Query parameters of any type.** A query can compare numbers, booleans and dates:

  ```csharp
  var recent = await repository.QueryAsync(
      "SELECT * FROM c WHERE c._ts > @since",
      new Dictionary<string, object?> { ["@since"] = since.ToUnixTimeSeconds() },
      cancellationToken);
  ```

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Build.** The compiler finds both contract changes.
3. **Change the parameters of `QueryAsync`** from `Dictionary<string, string>` or
   `KeyValuePair<string, string>` to the same type with `object?` as the value.
4. **Add a setter to `Etag`** on any type that implements `IEtagEntity` without deriving from `Entity` or
   `EtagEntity`.

## What Didn't Change

- The stored document. Every property has the same name and format.
- Creating an entity with `Etag` in an object initializer or a `with` expression.
- The etag check on update, and `ignoreEtag`.
- The string values of existing parameters. Only the declared type changes.

## Downstream Package Impact

`Cirreum.Persistence.Azure` moves to `net11.0` with its own major. It implements the changed `QueryAsync`.
