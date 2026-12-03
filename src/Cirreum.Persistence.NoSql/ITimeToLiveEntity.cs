namespace Cirreum.Persistence;

/// <summary>
/// The base interface that defines an entity with a TTL.
/// </summary>
public interface ITimeToLiveEntity : IEntity {

	/// <summary>
	/// Gets or sets the amount of time the entity lives in persisted storage, measured from
	/// its last write.
	/// </summary>
	/// <value>
	/// A duration of at least one second; <see cref="Timeout.InfiniteTimeSpan"/> to never
	/// expire; or <see langword="null"/> to use the default of the container.
	/// </value>
	/// <exception cref="ArgumentOutOfRangeException">
	/// The value is less than one second and is not <see cref="Timeout.InfiniteTimeSpan"/>,
	/// or is greater than <see cref="int.MaxValue"/> seconds.
	/// </exception>
	public TimeSpan? TimeToLive { get; set; }

}
