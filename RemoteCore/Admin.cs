using System.Net.Sockets;

namespace RemoteCore;

public class Admin
{
    private static Stream _stream = null!;
    private static string[] _args = null!;

    public static void HandleListCommand()
    {
        string usernamesString = StreamHelper.ReadString(_stream);

        string[] usernames = usernamesString.Split(';');

        foreach (string username in usernames)
        {
            Console.WriteLine(username);
        }
    }

    public static void HandleConnectionCommand()
    {
        if (_args.Length < 1)
        {
            throw new ArgumentException("Invalid arguments were given.");
        }

        StreamHelper.WriteString(_stream, _args[0]);

        while (true)
        {
            int length = StreamHelper.ReadInt(_stream);

            byte[] buffer = new byte[length];

            _stream.ReadExactly(buffer);
        }
    }

    public static void HandleCommand(byte code)
    {
        _stream.WriteByte(code);

        Action action = code switch
        {
            0 => HandleListCommand,
            1 => HandleConnectionCommand,
            _ => throw new InvalidDataException("Invalid command.")
        };

        action();
    }

    public static void SendCommand(string address, int port, string adminPassword, string command, string[] args)
    {
        _args = args;

        var client = new TcpClient();

        Task task = client.ConnectAsync(address, port);

        task.Wait(1000);

        if (task.Status == TaskStatus.RanToCompletion)
        {
            byte? nullableCode = command switch
            {
                "list" or "ls" => 0,
                "connect" or "cn" => 1,
                _ => null
            };

            if (nullableCode == null) { return; }

            byte code = (byte)nullableCode;

            _stream = client.GetStream();
            _stream.ReadTimeout = 5000;
            _stream.WriteTimeout = 5000;

            StreamHelper.WriteString(_stream, "Admin");

            StreamHelper.WriteString(_stream, adminPassword);

            bool disconnected;
            int response = -1;

            try
            {
                response = _stream.ReadByte();
                disconnected = response == -1;
            }
            catch (IOException)
            {
                disconnected = true;
            }

            if (disconnected)
            {
                Console.WriteLine("Server disconnected.");
                return;
            }
            else if (response == 0)
            {
                Console.WriteLine("Server rejected access.");
            }
            else if (response == 1)
            {
                HandleCommand(code);
            }
        }
        else
        {
            Console.WriteLine("Server not available.");
        }
    }
}