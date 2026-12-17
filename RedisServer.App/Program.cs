using System.Net.Sockets;
using System.Net;

using RedisServer.App;

const int port = 6380;
try
{
    Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    server.Bind(new IPEndPoint(IPAddress.Loopback, port));
    server.Listen();

    TaskScheduler.UnobservedTaskException += (sender, e) =>
    {
        Console.Error.WriteLine(new Log(LogLevel.Error, $"Unobserved task exception{Environment.NewLine}{e.Exception}").Format());
    };

    while (true)
    {
        Socket client = await server.AcceptAsync();
        NetworkStream stream = new NetworkStream(client, ownsSocket: true);
        ClientSession session = new ClientSession(stream, client.RemoteEndPoint, log =>
            (log.Level >= LogLevel.Warning ? Console.Error : Console.Out).WriteLine(log.Format()));
        _ = session.RunAsync();
    }
}
catch (SocketException e)
{
    Console.Error.WriteLine("SocketException: {0}", e);
    return 1;
}
