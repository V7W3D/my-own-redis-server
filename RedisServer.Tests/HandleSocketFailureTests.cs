using RedisServer.App;
using System.Net.Sockets;


namespace RedisServer.Tests;

public class SocketFailureClassifierTests
{
    [Theory]
    [InlineData(SocketError.ConnectionReset)]
    [InlineData(SocketError.Shutdown)]
    public void Classify_PeerDisconnected(SocketError input)
    {
        Assert.Equal(SocketFailureKind.PeerDisconnected, SocketFailureClassifier.Classify(input));
    }

    [Theory]
    [InlineData(SocketError.NetworkReset)]
    [InlineData(SocketError.TimedOut)]
    [InlineData(SocketError.ConnectionAborted)]
    public void Classify_NetworkError(SocketError input)
    {
        Assert.Equal(SocketFailureKind.NetworkError, SocketFailureClassifier.Classify(input));
    }

    [Theory]
    [InlineData(SocketError.NotInitialized)]
    [InlineData(SocketError.ConnectionRefused)]
    [InlineData(SocketError.HostNotFound)]
    [InlineData((SocketError)12345)]
    public void Classify_Unknown(SocketError input)
    {
        Assert.Equal(SocketFailureKind.Unknown, SocketFailureClassifier.Classify(input));   
    }
}