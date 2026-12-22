using System.Net;
using RedisServer.App;
using RedisServer.Tests.TestDoubles;

namespace RedisServer.Tests;

public class ClientSessionTests
{ 
    private async Task<List<Log>> RunSessionAsync(ScriptedStream stream)
    {
        List<Log> logs = new List<Log>();
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 50000);
        ClientSession session = new ClientSession(stream, endPoint, logs.Add);
        await Task.Run(() => session.RunAsync()).WaitAsync(TimeSpan.FromSeconds(2));
        return logs;
    }

    [Fact]
    public async Task RunAsync_EmpyStream()
    {
        ScriptedStream stream = new ScriptedStream();
        List<Log> logs = await RunSessionAsync(stream);
    }
}