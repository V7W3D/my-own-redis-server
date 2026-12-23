using System.Net;
using System.Net.Sockets;
using System.Text;
using RedisServer.App;
using RedisServer.Tests.TestDoubles;

namespace RedisServer.Tests;

public class ClientSessionTests
{
    // One read = one reply is a known limitation (parsing comes in Milestone 3); every scripted read holds one complete command.
    private static readonly IPEndPoint ClientEndPoint = new(IPAddress.Loopback, 50000);
    private static readonly byte[] PingCommand = Encoding.ASCII.GetBytes("*1\r\n$4\r\nPING\r\n");
    private static readonly byte[] PingReply = Encoding.ASCII.GetBytes("+PONG\r\n");

    private async Task<List<Log>> RunSessionAsync(ScriptedStream stream)
    {
        List<Log> logs = [];
        ClientSession session = new(stream, ClientEndPoint, logs.Add);
        await Task.Run(() => session.RunAsync()).WaitAsync(TimeSpan.FromSeconds(2));
        return logs;
    }

    [Fact]
    public async Task RunAsync_PingThenEndOfStream_WritesReplyAndLogsDisconnect()
    {
        // Arrange
        ScriptedStream stream = new([new Chunk(PingCommand)]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Assert.Equal(PingReply, stream.WrittenBytes);
        Log disconnect = Assert.Single(logs, log =>
            log.Level == LogLevel.Information &&
            log.Message.Contains("Client disconnected", StringComparison.Ordinal));
        Assert.Equal(ClientEndPoint, disconnect.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_ThreePings_WritesThreeReplies()
    {
        // Arrange
        ScriptedStream stream = new([
            new Chunk(PingCommand),
            new Chunk(PingCommand),
            new Chunk(PingCommand)
        ]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Assert.Equal(Encoding.ASCII.GetBytes("+PONG\r\n+PONG\r\n+PONG\r\n"), stream.WrittenBytes);
        Assert.All(logs, log => Assert.Equal(ClientEndPoint, log.EndPoint));
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_EndOfStreamBeforeData_WritesNothingAndLogsDisconnect()
    {
        // Arrange
        ScriptedStream stream = new([]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Assert.Empty(stream.WrittenBytes);
        Log disconnect = Assert.Single(logs, log =>
            log.Level == LogLevel.Information &&
            log.Message.Contains("Client disconnected", StringComparison.Ordinal));
        Assert.Equal(ClientEndPoint, disconnect.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_ResetDuringRead_LogsPeerDisconnect()
    {
        // Arrange
        IOException reset = new("reset", new SocketException((int)SocketError.ConnectionReset));
        ScriptedStream stream = new([new Fail(reset)]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Assert.Empty(stream.WrittenBytes);
        Log disconnect = Assert.Single(logs, log =>
            log.Level == LogLevel.Information &&
            log.Message.Contains("ConnectionReset", StringComparison.Ordinal));
        Assert.Equal(ClientEndPoint, disconnect.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_ResetDuringWrite_LogsPeerDisconnect()
    {
        // Arrange
        IOException reset = new("reset", new SocketException((int)SocketError.ConnectionReset));
        ScriptedStream stream = new([new Chunk(PingCommand)], reset);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Log disconnect = Assert.Single(logs, log =>
            log.Level == LogLevel.Information &&
            log.Message.Contains("ConnectionReset", StringComparison.Ordinal));
        Assert.Equal(ClientEndPoint, disconnect.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_ReadIOExceptionWithoutSocketInnerException_LogsError()
    {
        // Arrange
        ScriptedStream stream = new([new Fail(new IOException("read failed"))]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Log error = Assert.Single(logs, log => log.Level == LogLevel.Error);
        Assert.Equal(ClientEndPoint, error.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_NonIoExceptionDuringRead_LogsError()
    {
        // Arrange
        ScriptedStream stream = new([new Fail(new InvalidOperationException("read failed"))]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Log error = Assert.Single(logs, log => log.Level == LogLevel.Error);
        Assert.Equal(ClientEndPoint, error.EndPoint);
        Assert.True(stream.IsDisposed);
    }

    [Fact]
    public async Task RunAsync_TimedOutSocketError_LogsWarning()
    {
        // Arrange
        IOException timeout = new("timeout", new SocketException((int)SocketError.TimedOut));
        ScriptedStream stream = new([new Fail(timeout)]);

        // Act
        List<Log> logs = await RunSessionAsync(stream);

        // Assert
        Log warning = Assert.Single(logs, log => log.Level == LogLevel.Warning);
        Assert.Equal(ClientEndPoint, warning.EndPoint);
        Assert.True(stream.IsDisposed);
    }
}
