using RedisServer.App;
using System.Net.Sockets;


namespace RedisServer.Tests;

public class HandleSocketFailureTests
{
    [Theory]
    [InlineData(SocketError.ConnectionReset)]
    [InlineData(SocketError.Shutdown)]
    public void Classify_ClientError(SocketError input)
    {
        Assert.Equal(SocketErrorFailureKind.ClientError, HandleSocketFailure.Classify(input));
    }

    [Theory]
    [InlineData(SocketError.NetworkReset)]
    [InlineData(SocketError.TimedOut)]
    [InlineData(SocketError.ConnectionAborted)]
    public void Classify_NetworkError(SocketError input)
    {
        Assert.Equal(SocketErrorFailureKind.NetworkError, HandleSocketFailure.Classify(input));   
    }

    [Theory]
    [InlineData(SocketError.NotInitialized)]
    [InlineData(SocketError.ConnectionRefused)]
    [InlineData(SocketError.HostNotFound)]
    [InlineData((SocketError)12345)]
    public void Classify_Unknown(SocketError input)
    {
        Assert.Equal(SocketErrorFailureKind.Unknown, HandleSocketFailure.Classify(input));   
    }
}