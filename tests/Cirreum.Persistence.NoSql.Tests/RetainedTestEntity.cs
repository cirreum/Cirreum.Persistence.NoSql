namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;

[DefaultTimeToLive(days: 30)]
public sealed record RetainedTestEntity : BaseEntity {
}
