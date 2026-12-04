namespace RemoteCore;

public class FileEnvironment
{
    public static void InitializeEnvironment()
    {
        string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string directory = Path.Combine(localAppDataPath, "RemoteControl");

        Directory.CreateDirectory(directory);

        string clientConfigPath = Path.Combine(directory, "client_config.json");
        string serverConfigPath = Path.Combine(directory, "server_config.json");
        string adminConfigPath = Path.Combine(directory, "admin_config.json");
        string serverClientData = Path.Combine(directory, "server_client_data.json");

        if (!File.Exists(clientConfigPath))
        {
            File.WriteAllText(clientConfigPath, "{\"Address\":\"\",\"Port\":0,\"Username\":\"\"}");
        }
        
        if (!File.Exists(serverConfigPath))
        {
            File.WriteAllText(serverConfigPath, "{\"AdminPassword\":\"\",\"Port\":0}");
        }

        if (!File.Exists(adminConfigPath))
        {
            File.WriteAllText(adminConfigPath, "{\"AdminPassword\":\"\",\"Port\":0,\"Address\":\"\"}");
        }

        if (!File.Exists(serverClientData))
        {
            File.WriteAllText(serverClientData, "{\"clients\":[]}");
        }
    }
}