namespace Cirreum.Persistence.NoSql.Tests;

using System.Reflection;

/// <summary>
/// Records the repository method a call binds to and returns the default value.
/// </summary>
public class RepositoryCallRecorder : DispatchProxy {

	public MethodInfo? LastCall { get; private set; }

	protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) {
		this.LastCall = targetMethod;
		return targetMethod is { ReturnType.IsValueType: true } && targetMethod.ReturnType != typeof(void)
			? Activator.CreateInstance(targetMethod.ReturnType)
			: null;
	}

}
