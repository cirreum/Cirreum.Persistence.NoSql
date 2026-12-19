namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;
using System.Text.Json;

public sealed class EtagTests {

	public static TheoryData<IEtagEntity> Entities => [
		new FullTestEntity(),
		new EtagOnlyTestEntity()
	];

	[Theory]
	[MemberData(nameof(Entities))]
	public void Etag_CanBeSetThroughTheInterface(IEtagEntity entity) {
		entity.Etag = "\"new\"";

		entity.Etag.Should().Be("\"new\"");
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void Etag_WhenSet_IsWrittenAsEtag(IEtagEntity entity) {
		entity.Etag = "\"new\"";

		var json = JsonSerializer.SerializeToElement(entity, entity.GetType(), JsonSerializerOptions.Web);

		json.GetProperty("_etag").GetString().Should().Be("\"new\"");
	}

	[Fact]
	public void Etag_IsReadFromStoredDocument() {
		var entity = JsonSerializer.Deserialize<FullTestEntity>("""{"id":"1","_etag":"stored"}""", JsonSerializerOptions.Web)!;

		entity.Etag.Should().Be("stored");
	}

}
