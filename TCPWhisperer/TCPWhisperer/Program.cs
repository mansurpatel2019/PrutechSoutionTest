// See https://aka.ms/new-console-template for more information

using System.Net;
using System.Net.Sockets;
using System.Text;

//static void Main()
//{
    var listener = new TcpListener(IPAddress.Loopback, 9000);
    listener.Start();
    Console.WriteLine("TCP Dummy Server listening on 127.0.0.1:9000");
    while (true)
    {
        var client = listener.AcceptTcpClient();
        Console.WriteLine("Client connected");
        var t = new Thread(() => HandleClient(client));
        t.Start();
    }
//}

static void HandleClient(TcpClient client)
{
    using var stream = client.GetStream();
    int i = 0;
    try
    {
        while (client.Connected)
        {
            var msg = $"DUMMY_TCP_MESSAGE_{i++} | {DateTime.Now:HH:mm:ss}";
            var buf = Encoding.UTF8.GetBytes(msg);
            stream.Write(buf, 0, buf.Length);
            stream.Flush();
            Thread.Sleep(1000);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Client handler error: " + ex.Message);
    }
    finally
    {
        client.Close();
        Console.WriteLine("Client disconnected");
    }
}

