using System;
using System.Text.Json;

namespace RemoteCore;

public sealed class ClientData
{
    public required string Id { get; init; }
    public required string Username { get; init; }
}

public class ClientStore
{
    private static readonly List<ClientData> clients = LoadClientData();

    public static List<ClientData> LoadClientData()
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string clientsPath = Path.Combine(localAppDataPath, "RemoteControl", "server_client_data.json");

        string clientsJsonString = File.ReadAllText(clientsPath);

        List<ClientData> initClientData = JsonSerializer.Deserialize<List<ClientData>>(clientsJsonString)
            ?? throw new InvalidDataException("Server client data JSON was not set up properly.");

        return initClientData;
    }

    public static string GenerateId()
    {
        string id;

        do
        {
            id = Guid.NewGuid().ToString();
        }
        while (clients.Any(client => client.Id == id));

        return id;
    }

    public static string AddClient(string username)
    {
        string id = GenerateId();

        ClientData client = new()
        {
            Id = id,
            Username = username
        };

        clients.Add(client);

        return id;
    }

    public static bool ClientExists(string id)
    {
        return clients.Any(client => client.Id == id);
    }
}