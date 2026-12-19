namespace Cirreum.Persistence.NoSql.Tests;

using Cirreum.Persistence;
using System.Reflection;

public sealed class UniqueKeyAttributeTests {

	[Fact]
	public void PropertyPath_IsDeclaredNullable() {
		var context = new NullabilityInfoContext();
		var parameter = typeof(UniqueKeyAttribute).GetConstructors().Single().GetParameters()[1];
		var property = typeof(UniqueKeyAttribute).GetProperty(nameof(UniqueKeyAttribute.PropertyPath))!;

		context.Create(parameter).WriteState.Should().Be(NullabilityState.Nullable);
		context.Create(property).ReadState.Should().Be(NullabilityState.Nullable);
	}

	[Fact]
	public void PropertyPath_WhenNull_StaysNull() {
		new UniqueKeyAttribute("key", null).PropertyPath.Should().BeNull();
	}

}
