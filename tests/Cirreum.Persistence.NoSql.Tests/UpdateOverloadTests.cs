namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;
using System.Reflection;

// Each call is also a compile-time check: an ambiguous overload fails the build.
public sealed class UpdateOverloadTests {

	private readonly IRepository<FullTestEntity> _repository =
		DispatchProxy.Create<IRepository<FullTestEntity>, RepositoryCallRecorder>();

	private readonly FullTestEntity _entity = new();

	private string[] BoundParameters =>
		[.. ((RepositoryCallRecorder)(object)this._repository).LastCall!.GetParameters().Select(p => p.Name!)];

	[Fact]
	public async Task UpdateAsync_WithOnlyTheEntity_ChecksTheEtag() {
		await this._repository.UpdateAsync(this._entity);

		this.BoundParameters.Should().Equal("value", "cancellationToken");
	}

	[Fact]
	public async Task UpdateAsync_WithACancellationToken_ChecksTheEtag() {
		await this._repository.UpdateAsync(this._entity, cancellationToken: CancellationToken.None);

		this.BoundParameters.Should().Equal("value", "cancellationToken");
	}

	[Fact]
	public async Task UpdateAsync_WithIgnoreEtag_UsesTheIgnoreEtagOverload() {
		await this._repository.UpdateAsync(this._entity, ignoreEtag: true);

		this.BoundParameters.Should().Equal("value", "ignoreEtag", "cancellationToken");
	}

	[Fact]
	public async Task UpdateAsync_WithOnlyACollection_UsesTheCollectionOverload() {
		List<FullTestEntity> entities = [this._entity];

		await this._repository.UpdateAsync(entities);

		this.BoundParameters.Should().Equal("values", "ignoreEtag", "cancellationToken");
	}

}
