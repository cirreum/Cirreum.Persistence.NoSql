namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;

public sealed class DefaultTimeToLiveAttributeTests {

	[Fact]
	public void Value_SumsTheParts() {
		var attribute = new DefaultTimeToLiveAttribute(days: 1, hours: 2, minutes: 3, seconds: 4);

		attribute.Value.Should().Be(new TimeSpan(1, 2, 3, 4));
	}

	[Fact]
	public void Value_AcceptsASinglePart() {
		new DefaultTimeToLiveAttribute(days: 730).Value.Should().Be(TimeSpan.FromDays(730));
	}

	[Fact]
	public void Constructor_WhenTotalIsZero_Throws() {
		var act = () => new DefaultTimeToLiveAttribute();

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Theory]
	[InlineData(-1, 0, 0, 0)]
	[InlineData(0, -1, 0, 0)]
	[InlineData(0, 0, -1, 0)]
	[InlineData(1, 0, 0, -1)]
	public void Constructor_WhenAPartIsNegative_Throws(int days, int hours, int minutes, int seconds) {
		var act = () => new DefaultTimeToLiveAttribute(days, hours, minutes, seconds);

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void Constructor_WhenTotalExceedsInt32Seconds_Throws() {
		var act = () => new DefaultTimeToLiveAttribute(days: 24856);

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void Attribute_IsReadFromTheEntityType() {
		var attribute = (DefaultTimeToLiveAttribute?)Attribute.GetCustomAttribute(
			typeof(RetainedTestEntity),
			typeof(DefaultTimeToLiveAttribute));

		attribute!.Value.Should().Be(TimeSpan.FromDays(30));
	}

}
