using Soenneker.Tests.Unit;

namespace Soenneker.Dtos.Results.Api.Tests;

public sealed class ApiResultTests : UnitTest
{
    [Test]
    public void FailureRequiresAProblem()
    {
        Assert.Throws<System.ArgumentNullException>(() => ApiResult<string>.Failure(null!));
    }
}
