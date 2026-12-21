using Xunit;

public class RuntimeTests
{
    [Fact]
    public void RunsOnDotnet8() => Assert.Equal(8, System.Environment.Version.Major);
}
