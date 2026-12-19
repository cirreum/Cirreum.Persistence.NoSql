namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;

public sealed class TimeToLiveValidationTests {

	public static TheoryData<ITimeToLiveEntity> Entities => [
		new FullTestEntity(),
		new ExpiringTestEntity()
	];

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenInfinite_NeverExpires(ITimeToLiveEntity entity) {
		entity.TimeToLive = Timeout.InfiniteTimeSpan;

		entity.TimeToLive.Should().Be(Timeout.InfiniteTimeSpan);
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_AcceptsItsOwnNeverExpireValue(ITimeToLiveEntity entity) {
		entity.TimeToLive = Timeout.InfiniteTimeSpan;

		entity.TimeToLive = entity.TimeToLive;

		entity.TimeToLive.Should().Be(Timeout.InfiniteTimeSpan);
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenZero_Throws(ITimeToLiveEntity entity) {
		var act = () => entity.TimeToLive = TimeSpan.Zero;

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenLessThanOneSecond_Throws(ITimeToLiveEntity entity) {
		var act = () => entity.TimeToLive = TimeSpan.FromMilliseconds(999);

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenNegative_Throws(ITimeToLiveEntity entity) {
		var act = () => entity.TimeToLive = TimeSpan.FromMinutes(-5);

		act.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenRejected_KeepsThePreviousValue(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromMinutes(5);

		var act = () => entity.TimeToLive = TimeSpan.Zero;

		act.Should().Throw<ArgumentOutOfRangeException>();
		entity.TimeToLive.Should().Be(TimeSpan.FromMinutes(5));
	}

	[Theory]
	[MemberData(nameof(Entities))]
	public void TimeToLive_WhenMinusOneSecond_ReadsAsInfinite(ITimeToLiveEntity entity) {
		entity.TimeToLive = TimeSpan.FromSeconds(-1);

		entity.TimeToLive.Should().Be(Timeout.InfiniteTimeSpan);
	}

}
