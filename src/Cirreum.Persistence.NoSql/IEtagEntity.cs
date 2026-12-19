namespace Cirreum.Persistence;

/// <summary>
/// The base interface that defines an entity with an eTag.
/// </summary>
public interface IEtagEntity : IEntity {

	/// <summary>
	/// Gets or sets the etag of the entity. The persistence provider sets it when the entity is
	/// read, created or modified.
	/// </summary>
	string Etag { get; set; }

}