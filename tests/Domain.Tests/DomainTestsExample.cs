using Xunit;

namespace Domain.Tests;

public class DomainTestsExample
{
    [Fact]
    public void TestExample_ShouldPass()
    {
        // Arrange
        var expected = 10;

        // Act
        var result = 5 + 5;

        // Assert
        Assert.Equal(expected, result);
    }
}
