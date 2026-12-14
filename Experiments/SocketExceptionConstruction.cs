using System.Net.Sockets;
using System.Diagnostics;
using System;

internal static class SocketExceptionConstruction
{
    private static void Main()
    {
        SocketException se = new SocketException((int)SocketError.ConnectionReset);
        Console.WriteLine($"Native error code: {se.NativeErrorCode}");
        Debug.Assert(se.SocketErrorCode == SocketError.ConnectionReset);
    }
}