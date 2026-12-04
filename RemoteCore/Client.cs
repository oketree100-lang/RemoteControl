using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;

namespace RemoteCore;

public class Client
{
    private static TcpClient _client = null!;
    private static string _username = null!;

    public static void HandleCommunicationLoop()
    {
        Stream stream = _client.GetStream();

        while (true)
        {
            bool disconnected;

            int command = -1;

            try
            {
                command = stream.ReadByte();
                disconnected = command == -1;
            }
            catch (IOException)
            {
                disconnected = true;
            }

            if (disconnected)
            {
                break;
            }

            switch (command)
            {
                case 0:
                    stream.WriteByte(0);
                    break;
                default:
                    throw new InvalidDataException("Invalid server command.");
            }
        }
    }

    public static void HandleConnection()
    {
        Console.WriteLine("Connecting to server.");

        Stream stream = _client.GetStream();
        stream.ReadTimeout = 5000;
        stream.WriteTimeout = 5000;

        byte[] usernameBytes = Encoding.UTF8.GetBytes(_username);

        int usernameBytesLength = usernameBytes.Length;

        byte[] usernameLengthBytes = BitConverter.GetBytes(usernameBytesLength);

        Console.WriteLine($"Sending username: {_username}");

        stream.Write(usernameLengthBytes);
        stream.Write(usernameBytes);

        HandleCommunicationLoop();
    }

    public static void Start(string address, int port, string username)
    {
        _username = username;
        _client = new TcpClient();

        while (true)
        {
            Console.WriteLine("Searching for server.");

            Task? task = _client.ConnectAsync(address, port);

            Console.WriteLine($"Status:{task.Status}");

            while (true)
            {
                if (task == null || task.Status == TaskStatus.Faulted)
                {
                    _client.Dispose();
                    _client = new TcpClient();
                    break;
                }
                else if (task.Status == TaskStatus.RanToCompletion)
                {
                    Console.WriteLine("Found server.");

                    HandleConnection();

                    _client.Dispose();
                    _client = new TcpClient();
                    break;
                }

                Thread.Sleep(100);
            }
        }
    }
}