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
        Console.Error.WriteLine($"{DateTime.UtcNow:O} [ERROR] Unobserved task exception{Environment.NewLine}{e.Exception}");
    };

    while (true)
    {
        Socket client = await server.AcceptAsync();
        Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {client.RemoteEndPoint} connected");

        NetworkStream stream = new NetworkStream(client, ownsSocket: true);
        ClientSession session = new ClientSession(stream, client.RemoteEndPoint);
        _ = session.RunAsync();
    }
}
catch (SocketException e)
{
    Console.Error.WriteLine("SocketException: {0}", e);
    return 1;
}
