namespace Cirreum.Persistence;

using System;

/// <summary>
/// Specifies the default time-to-live for the container of an entity.
/// </summary>
/// <remarks>
/// <para>
/// The default applies to every entity in the container that has no time-to-live of its own.
/// An entity that implements <see cref="ITimeToLiveEntity"/> overrides the default by setting
/// <see cref="ITimeToLiveEntity.TimeToLive"/>.
/// </para>
/// <para>
/// The value is applied when the container is created. An existing container is not modified.
/// </para>
/// </remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class DefaultTimeToLiveAttribute : Attribute {

	/// <summary>
	/// Initializes a new instance of the <see cref="DefaultTimeToLiveAttribute"/> class.
	/// The parts are added together.
	/// </summary>
	/// <param name="days">The number of days.</param>
	/// <param name="hours">The number of hours.</param>
	/// <param name="minutes">The number of minutes.</param>
	/// <param name="seconds">The number of seconds.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// A part is negative, or the total is less than one second or greater than
	/// <see cref="int.MaxValue"/> seconds.
	/// </exception>
	public DefaultTimeToLiveAttribute(int days = 0, int hours = 0, int minutes = 0, int seconds = 0) {

		ArgumentOutOfRangeException.ThrowIfNegative(days);
		ArgumentOutOfRangeException.ThrowIfNegative(hours);
		ArgumentOutOfRangeException.ThrowIfNegative(minutes);
		ArgumentOutOfRangeException.ThrowIfNegative(seconds);

		var total = (days * 86400L) + (hours * 3600L) + (minutes * 60L) + seconds;
		if (total is < 1 or > int.MaxValue) {
			throw new ArgumentOutOfRangeException(
				nameof(days),
				total,
				$"The default time-to-live must total between 1 and {int.MaxValue} seconds.");
		}

		this.Value = TimeSpan.FromSeconds(total);

	}

	/// <summary>
	/// Gets the default time-to-live.
	/// </summary>
	public TimeSpan Value { get; }

}
