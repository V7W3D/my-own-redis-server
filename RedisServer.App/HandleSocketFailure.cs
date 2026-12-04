using System.Net.Sockets;

namespace RedisServer.App;

public enum SocketErrorFailureKind {ClientError, NetworkError, Unknown};

public static class HandleSocketFailure
{
    public static SocketErrorFailureKind Classify(SocketError code) => code switch
    {
        SocketError.ConnectionReset or SocketError.Shutdown            => SocketErrorFailureKind.ClientError,
        SocketError.NetworkReset or SocketError.NetworkReset or SocketError.ConnectionAborted => SocketErrorFailureKind.NetworkError,
        _ => SocketErrorFailureKind.Unknown,
    };
}
