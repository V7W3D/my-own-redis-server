using System.Net.Sockets;

namespace RedisServer.App;

public enum SocketFailureKind {PeerDisconnected, NetworkError, Unknown};

public static class SocketFailureClassifier
{
    public static SocketFailureKind Classify(SocketError code) => code switch
    {
        SocketError.ConnectionReset or SocketError.Shutdown => SocketFailureKind.PeerDisconnected,
        SocketError.NetworkReset or SocketError.TimedOut or SocketError.ConnectionAborted => SocketFailureKind.NetworkError,
        _ => SocketFailureKind.Unknown,
    };
}
