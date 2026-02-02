using System.Collections.Generic;
using SAP.Middleware.Connector;
using System.Configuration;

namespace SapRfcServer
{
    // RFC destination для чтения метаданных (RepositoryDestination)
    public class MyDestinationConfig : IDestinationConfiguration
    {
        private readonly Dictionary<string, RfcConfigParameters> _destinations =
            new Dictionary<string, RfcConfigParameters>();

        public MyDestinationConfig()
        {
            var repo = new RfcConfigParameters();
            repo.Add(RfcConfigParameters.Name, "REPO");

            // TODO: позже заменим на реальные параметры SAP
            //repo.Add(RfcConfigParameters.AppServerHost, "sapusd.s4h.uzauto.uz");
            //repo.Add(RfcConfigParameters.SystemNumber, "00");
            //repo.Add(RfcConfigParameters.Client, "001");
            //repo.Add(RfcConfigParameters.User, "ralekseev");
            //repo.Add(RfcConfigParameters.Password, "");
            //repo.Add(RfcConfigParameters.Language, "EN");

             repo.Add(RfcConfigParameters.AppServerHost, ConfigurationManager.AppSettings["repo.ashost"]);
             repo.Add(RfcConfigParameters.SystemNumber, ConfigurationManager.AppSettings["repo.sysnr"]);
             repo.Add(RfcConfigParameters.Client, ConfigurationManager.AppSettings["repo.client"]);
             repo.Add(RfcConfigParameters.User, ConfigurationManager.AppSettings["repo.user"]);
             repo.Add(RfcConfigParameters.Password, ConfigurationManager.AppSettings["repo.password"]);
             repo.Add(RfcConfigParameters.Language,  ConfigurationManager.AppSettings["repo.lang"]);

            _destinations["REPO"] = repo;
        }

        public event RfcDestinationManager.ConfigurationChangeHandler ConfigurationChanged;

        public bool ChangeEventsSupported()
        {
            return false;
        }

        public RfcConfigParameters GetParameters(string destinationName)
        {
            RfcConfigParameters p;
            if (_destinations.TryGetValue(destinationName, out p))
                return p;

            return null;
        }
    }

    // RFC Server registration (Program ID = имя сервера)
    public class MyServerConfig : IServerConfiguration
    {
        private readonly Dictionary<string, RfcConfigParameters> _servers =
            new Dictionary<string, RfcConfigParameters>();

        public MyServerConfig()
        {
            var server = new RfcConfigParameters();

            // ВАЖНО: имя сервера = ZDOTNET_RFC_SERVER
            server.Add(RfcConfigParameters.Name, "ZDOTNET_RFC_SERVER");

            // TODO: позже заменим на реальные параметры GW
            //server.Add(RfcConfigParameters.GatewayHost, "sapusd.s4h.uzauto.uz");
            server.Add(RfcConfigParameters.GatewayHost,ConfigurationManager.AppSettings["gw.host"]);

            //server.Add(RfcConfigParameters.GatewayService, "sapgw00");
            server.Add(RfcConfigParameters.GatewayService, ConfigurationManager.AppSettings["gw.service"]);

            // Program ID тоже = ZDOTNET_RFC_SERVER
            //server.Add(RfcConfigParameters.ProgramID, "ZDOTNET_RFC_SERVER");
            server.Add(RfcConfigParameters.ProgramID, ConfigurationManager.AppSettings["program.id"]);

            // где брать метаданные
            server.Add(RfcConfigParameters.RepositoryDestination, "REPO");

            //server.Add(RfcConfigParameters.ConnectionCount, "2");
            server.Add(RfcConfigParameters.ConnectionCount, ConfigurationManager.AppSettings["server.connections"]);

            _servers["ZDOTNET_RFC_SERVER"] = server;
        }

        public event RfcServerManager.ConfigurationChangeHandler ConfigurationChanged;

        public bool ChangeEventsSupported()
        {
            return false;
        }

        public RfcConfigParameters GetParameters(string serverName)
        {
            RfcConfigParameters p;
            if (_servers.TryGetValue(serverName, out p))
                return p;

            return null;
        }
    }
}
