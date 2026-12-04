using RemoteCore;

if (args.Length == 0)
{
    Console.WriteLine("Usage: remotecli <entrance> <command>");
    return 0;
}

FileEnvironment.InitializeEnvironment();

switch (args[0])
{
    case "server":
        ServerConfig serverConfig = ConfigStore.GetServerConfig();

        switch (args[1])
        {
            case "set-port":
                if (!int.TryParse(args[2], out int port))
                {
                    throw new ArgumentException("Invalid port number was given.");
                }
                ConfigStore.SetServerAttribute<int>("Port", port);
                return 0;
            case "set-password":
                ConfigStore.SetServerAttribute<string>("AdminPassword", args[2]);
                return 0;
            case "start":
                ServerConfig config = ConfigStore.GetServerConfig();

                Server.Start(config.Port, config.AdminPassword);
                return 0;
            default:
                Console.WriteLine("Unknown command.");
                return 0;
        }
    case "client":
        ClientConfig clientConfig = ConfigStore.GetClientConfig();

        switch (args[1])
        {
            case "set-port":
                if (!int.TryParse(args[2], out int port))
                {
                    throw new ArgumentException("Invalid port number was given.");
                }
                ConfigStore.SetClientAttribute<int>("Port", port);
                return 0;
            case "set-host":
                ConfigStore.SetClientAttribute<string>("Address", args[2]);
                return 0;
            case "set-name":
                ConfigStore.SetClientAttribute<string>("Username", args[2]);
                return 0;
            case "start":
                Client.Start(clientConfig.Address, clientConfig.Port, clientConfig.Username);
                return 0;
            default:
                Console.WriteLine("Unknown command.");
                return 0;
        }
    case "admin":
        AdminConfig adminConfig = ConfigStore.GetAdminConfig();

        switch (args[1])
        {
            case "set-port":
                if (!int.TryParse(args[2], out int port))
                {
                    throw new ArgumentException("invalid port number was given");
                }
                ConfigStore.SetAdminAttribute<int>("Port", port);
                return 0;
            case "set-host":
                ConfigStore.SetAdminAttribute<string>("Address", args[2]);
                return 0;
            case "set-password":
                ConfigStore.SetAdminAttribute<string>("AdminPassword", args[2]);
                return 0;
            case "send":
                Admin.SendCommand(adminConfig.Address, adminConfig.Port, adminConfig.AdminPassword, args[2], args.Length > 2 ?args[3..] : []);
                return 0;
            default:
                Console.WriteLine("Unkown command.");
                return 0;
        }
    default:
        Console.WriteLine("Unknown entry.");
        return 0;
}