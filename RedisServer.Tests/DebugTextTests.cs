using RedisServer.App;

namespace RedisServer.Tests;

public class DebugTextTests
{
    [Fact]
    public void EscapeCrLf_Null_ReturnsNull()
    {
        Assert.Null(DebugText.EscapeCrLf(null));
    }

    [Fact]
    public void EscapeCrLf_EmptyString_ReturnsEmptyString()
    {
        Assert.Equal("", DebugText.EscapeCrLf(""));
    }

    [Theory]
    [InlineData("PING")]
    [InlineData("hello world")]
    [InlineData("*1$4")]
    [InlineData("\\n")]
    [InlineData("\t")]
    [InlineData("\0")]
    public void EscapeCrLf_NoCrLf_ReturnsInputUnchanged(string input)
    {
        Assert.Equal(input, DebugText.EscapeCrLf(input));
    }

    [Theory]
    [InlineData("\n", "\\n")]
    [InlineData("\r", "\\r")]
    [InlineData("\r\n", "\\r\\n")]
    [InlineData("\n\n", "\\n\\n")]
    public void EscapeCrLf_OnlyCrLf_EscapesEach(string input, string expected)
    {
        Assert.Equal(expected, DebugText.EscapeCrLf(input));
    }

    [Fact]
    public void EscapeCrLf_RespCommand_EscapesCrlfSeparators()
    {
        string input = "*1\r\n$4\r\nPING\r\n";

        string result = DebugText.EscapeCrLf(input);

        Assert.Equal("*1\\r\\n$4\\r\\nPING\\r\\n", result);
    }
}
