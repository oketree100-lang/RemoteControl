using System.Reflection;
using System.Text.Json;

namespace RemoteCore;

public sealed class ServerConfig
{
    public int Port { get; set; }
    public required string AdminPassword { get; init; }
}

public sealed class ClientConfig
{
    public required string Address { get; init; }
    public string Username { get; set; } = "Guest";
    public int Port { get; set; }
}

public sealed class AdminConfig
{
    public required string Address { get; init; }
    public required string AdminPassword { get; init; }
    public int Port { get; set; }
}

public class ConfigStore
{
    public static ServerConfig GetServerConfig()
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string serverConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "server_config.json");

        string jsonString = File.ReadAllText(serverConfigPath);
        var config = JsonSerializer.Deserialize<ServerConfig>(jsonString)
            ?? throw new InvalidDataException("Server config JSON was not set properly.");
        
        return config;
    }

    public static ClientConfig GetClientConfig()
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string clientConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "client_config.json");

        string jsonString = File.ReadAllText(clientConfigPath);
        var config = JsonSerializer.Deserialize<ClientConfig>(jsonString)
            ?? throw new InvalidDataException("Client config JSON was not set properly.");
        
        return config;
    }

    public static AdminConfig GetAdminConfig()
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string clientConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "admin_config.json");

        string jsonString = File.ReadAllText(clientConfigPath);
        var config = JsonSerializer.Deserialize<AdminConfig>(jsonString)
            ?? throw new InvalidDataException("Client config JSON was not set properly.");
        
        return config;
    }

    public static void SetServerAttribute<T>(string attribute, T value)
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string serverConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "server_config.json");

        string jsonString = File.ReadAllText(serverConfigPath);
        var config = JsonSerializer.Deserialize<ServerConfig>(jsonString)
            ?? throw new InvalidDataException("Server config JSON was not set properly.");
        
        PropertyInfo? property = typeof(ServerConfig).GetProperty(
            attribute,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
        ) ?? throw new InvalidDataException("Invalid property.");

        property.SetValue(config, value);

        jsonString = JsonSerializer.Serialize(config);

        File.WriteAllText(serverConfigPath, jsonString);
    }

    public static void SetClientAttribute<T>(string attribute, T value)
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string clientConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "client_config.json");

        string jsonString = File.ReadAllText(clientConfigPath);
        var config = JsonSerializer.Deserialize<ClientConfig>(jsonString)
            ?? throw new InvalidDataException("Server config JSON was not set properly.");
        
        PropertyInfo? property = typeof(ClientConfig).GetProperty(
            attribute,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
        ) ?? throw new InvalidDataException("Invalid property.");

        property.SetValue(config, value);

        jsonString = JsonSerializer.Serialize(config);

        File.WriteAllText(clientConfigPath, jsonString);
    }

    public static void SetAdminAttribute<T>(string attribute, T value)
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string adminConfigPath = Path.Combine(localAppDataPath, "RemoteControl", "admin_config.json");

        string jsonString = File.ReadAllText(adminConfigPath);
        var config = JsonSerializer.Deserialize<AdminConfig>(jsonString)
            ?? throw new InvalidDataException("Server config JSON was not set properly.");
        
        PropertyInfo? property = typeof(AdminConfig).GetProperty(
            attribute,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
        ) ?? throw new InvalidDataException("Invalid property.");

        property.SetValue(config, value);

        jsonString = JsonSerializer.Serialize(config);

        File.WriteAllText(adminConfigPath, jsonString);
    }
}
