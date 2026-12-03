namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;
using System.Text.Json;
using System.Text.Json.Serialization;

public sealed class TimeToLiveSerializationTests {

	// The options the Cosmos provider builds its serializer from.
	private static readonly JsonSerializerOptions Options = new() {
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public static TheoryData<ITimeToLiveEntity> Entities => [
		new FullTestEntity(),
		new ExpiringTestEntity()
	];

	private static JsonElement Write(ITimeToLiveEntity entity) =>
		JsonSerializer.SerializeToElement(entity, entity.GetType(), Options);

	private static ITimeToLiveEntity Read(string json, Type type) =>
		(ITimeToLiveEntity)JsonSerializer.Deserialize(json, type, Options)!;

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenSet_IsWrittenAsTtlSeconds(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromMinutes(5);

		var json = Write(entity);

		json.GetProperty("ttl").GetInt32().Should().Be(300);
		json.TryGetProperty("timeToLive", out _).Should().BeFalse();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenNeverSet_OmitsTtl(ITimeToLiveEntity entity) {
		var json = Write(entity);

		json.TryGetProperty("ttl", out _).Should().BeFalse();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenCleared_OmitsTtl(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromMinutes(5);
		entity.TimeToLive = null;

		var json = Write(entity);

		entity.TimeToLive.Should().BeNull();
		json.TryGetProperty("ttl", out _).Should().BeFalse();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenNeverExpire_IsWrittenAsMinusOne(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromSeconds(-1);

		var json = Write(entity);

		json.GetProperty("ttl").GetInt32().Should().Be(-1);
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_RoundTrips(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromDays(730);

		var read = Read(Write(entity).GetRawText(), entity.GetType());

		read.TimeToLive.Should().Be(TimeSpan.FromDays(730));
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_IsReadFromStoredDocument(ITimeToLiveEntity entity) {
		var read = Read("""{"id":"a","ttl":90}""", entity.GetType());

		read.TimeToLive.Should().Be(TimeSpan.FromSeconds(90));
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_IsNullWhenStoredDocumentHasNoTtl(ITimeToLiveEntity entity) {
		var read = Read("""{"id":"a"}""", entity.GetType());

		read.TimeToLive.Should().BeNull();
	}

}
