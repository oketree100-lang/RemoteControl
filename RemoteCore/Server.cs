using System.Net;
using System.Net.Sockets;

namespace RemoteCore;

public class Server
{
    private static readonly List<TcpClient> _clients = [];
    private static readonly List<TcpClient> _admins = [];
    private static readonly List<string> _adminConnections = [];
    private static readonly List<string> _usernames = [];

    private static TcpClient _admin = null!;

    static string AdminPassword = "";

    private static void HandleListCommand(Stream stream)
    {
        string usernamesString = string.Join(";", _usernames);

        StreamHelper.WriteString(stream, usernamesString);
    }

    private static void HandleConnectionCommand(Stream stream)
    {
        string username = StreamHelper.ReadString(stream);

        _admins.Add(_admin);
        _adminConnections.Add(username);
    }

    private static void HandleAdminCommand(Stream stream, int code)
    {
        Action<Stream> action = code switch
        {
            0 => HandleListCommand,
            1 => HandleConnectionCommand,
            _ => throw new ArgumentException("invalid code command")
        };

        action(stream);
    }

    private static bool HandleAdminVerification(Stream stream)
    {
        string password = StreamHelper.ReadString(stream);

        return password == AdminPassword;
    }

    private static void HandleNewClient(TcpClient client)
    {
        Stream stream = client.GetStream();
        stream.ReadTimeout = 5000;
        stream.WriteTimeout = 5000;

        string username = StreamHelper.ReadString(stream);

        Console.WriteLine($"Client sent username: {username}");

        if (username == "Admin")
        {
            bool validAdmin = HandleAdminVerification(stream);

            StreamHelper.WriteBool(stream, validAdmin);

            if (validAdmin)
            {
                int code = stream.ReadByte();

                _admin = client;
                HandleAdminCommand(stream, code);
            }
            client.Dispose();
        }
        else
        {
            _clients.Add(client);
            _usernames.Add(username);

            Console.WriteLine("Client connected.");
        }
    }

    public static byte[] RequestClientScreenCapture(TcpClient client)
    {
        Stream stream = client.GetStream();

        stream.WriteByte(1);

        byte[] buffer = StreamHelper.ReadBytes(stream);

        return buffer;
    }

    public static void HandleAdminHeartBeat(int adminIdx)
    {
        TcpClient admin = _admins[adminIdx];
        string username = _adminConnections[adminIdx];

        int clientIdx = _usernames.IndexOf(username);
        TcpClient client = _clients[clientIdx];

        Stream stream = admin.GetStream();

        byte[] buffer = RequestClientScreenCapture(client);

        stream.Write(buffer);
    }

    public static void HandleHeartBeat(TcpClient client)
    {
        Stream stream = client.GetStream();

        stream.WriteByte(0);

        bool disconnected;

        try
        {
            disconnected = stream.ReadByte() == -1;
        }
        catch (IOException)
        {
            disconnected = true;
        }

        if (disconnected)
        {
            client.Dispose();
        }
    }

    public static void Start(int port, string adminPassword)
    {
        AdminPassword = adminPassword;

        Console.WriteLine($"Listening for clients on port '{port}'");

        var listener = new TcpListener(IPAddress.Any, port);
        
        listener.Start();

        try
        {
            while (true) {
                if (listener.Pending())
                {
                    TcpClient client = listener.AcceptTcpClient();

                    Console.WriteLine("Handling new client.");

                    HandleNewClient(client);
                }

                for (int i = _clients.Count - 1; i >= 0; i--)
                {
                    HandleHeartBeat(_clients[i]);
                }

                for (int i = 0; i < _admins.Count; i++)
                {
                    HandleAdminHeartBeat(i);
                }

                Thread.Sleep(100);
            }
        }
        finally
        {
            listener.Dispose();

            foreach (TcpClient client in _clients)
            {
                client.Dispose();
            }
        }
    }
}
