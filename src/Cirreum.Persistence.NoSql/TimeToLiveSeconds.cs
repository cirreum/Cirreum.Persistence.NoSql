namespace Cirreum.Persistence;

internal static class TimeToLiveSeconds {

	private const int NeverExpire = -1;

	public static int? From(TimeSpan? value) {

		if (value is not { } timeToLive) {
			return null;
		}

		if (timeToLive == Timeout.InfiniteTimeSpan || timeToLive == TimeSpan.FromSeconds(NeverExpire)) {
			return NeverExpire;
		}

		if (timeToLive < TimeSpan.FromSeconds(1) || timeToLive.TotalSeconds > int.MaxValue) {
			throw new ArgumentOutOfRangeException(
				nameof(value),
				timeToLive,
				$"The time-to-live must be between 1 and {int.MaxValue} seconds, or {nameof(Timeout)}.{nameof(Timeout.InfiniteTimeSpan)} to never expire.");
		}

		return (int)timeToLive.TotalSeconds;

	}

	public static TimeSpan? ToTimeSpan(int? seconds) =>
		seconds switch {
			null => null,
			NeverExpire => Timeout.InfiniteTimeSpan,
			_ => TimeSpan.FromSeconds(seconds.Value)
		};

}
