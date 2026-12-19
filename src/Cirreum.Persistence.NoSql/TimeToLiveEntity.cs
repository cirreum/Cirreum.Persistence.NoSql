namespace Cirreum.Persistence;

using System.Text.Json.Serialization;

/// <summary>
/// An Entity record, that can be persisted and de-persisted
/// from persistent storage. Extends <see cref="BaseEntity"/>
/// by implementing <see cref="ITimeToLiveEntity"/>.
/// </summary>
public abstract record TimeToLiveEntity : BaseEntity, ITimeToLiveEntity {

	/// <inheritdoc/>
	[JsonIgnore]
	public TimeSpan? TimeToLive {
		get => TimeToLiveSeconds.ToTimeSpan(this._timeToLive);
		set => this._timeToLive = TimeToLiveSeconds.From(value);
	}

	[JsonInclude]
	[JsonPropertyName("ttl")]
	private int? _timeToLive;

}