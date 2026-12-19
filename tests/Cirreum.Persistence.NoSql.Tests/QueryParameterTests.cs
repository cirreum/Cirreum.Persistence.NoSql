namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;
using System.Reflection;

public sealed class QueryParameterTests {

	private readonly IRepository<FullTestEntity> _repository =
		DispatchProxy.Create<IRepository<FullTestEntity>, RepositoryCallRecorder>();

	[Fact]
	public async Task QueryAsync_AcceptsParametersOfAnyType() {
		var parameters = new Dictionary<string, object?> {
			["@since"] = 1_766_000_000L,
			["@active"] = true,
			["@name"] = "a",
			["@none"] = null
		};

		await this._repository.QueryAsync("SELECT * FROM c WHERE c._ts > @since", parameters);

		((RepositoryCallRecorder)(object)this._repository).LastArguments![1].Should().BeSameAs(parameters);
	}

}
