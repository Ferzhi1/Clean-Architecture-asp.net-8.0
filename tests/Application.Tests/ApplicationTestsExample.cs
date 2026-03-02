using Xunit;

namespace Application.Tests;

public class ApplicationTestsExample
{
    [Fact]
    public void TestExample_ShouldPass()
    {
        // Arrange
        var expected = 42;

        // Act
        var result = 40 + 2;

        // Assert
        Assert.Equal(expected, result);
    }
}
