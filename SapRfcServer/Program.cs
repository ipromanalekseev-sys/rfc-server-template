using System;
using SAP.Middleware.Connector;
using System.Configuration;

namespace SapRfcServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Регистрируем конфигурации NCo
            IDestinationConfiguration destCfg = new MyDestinationConfig();
            IServerConfiguration srvCfg = new MyServerConfig();

            RfcDestinationManager.RegisterDestinationConfiguration(destCfg);
            RfcServerManager.RegisterServerConfiguration(srvCfg);

            // 2) Обработчики RFC
            Type[] handlers = new Type[] { typeof(MyRfcHandlers) };

            // 3) Получаем сервер по имени (оно задано в MyServerConfig как Name)
            RfcServer server = RfcServerManager.GetServer("ZDOTNET_RFC_SERVER", handlers);

            Console.WriteLine("Starting RFC server ZDOTNET_RFC_SERVER...");

            Console.WriteLine("gw.host from config = " + ConfigurationManager.AppSettings["gw.host"]);

            try
            {
                var d = RfcDestinationManager.GetDestination("REPO");
                d.Ping();
                Console.WriteLine("REPO destination ping OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine("REPO destination ping FAILED:");
                Console.WriteLine(ex.ToString());
                throw;
            }
            server.Start();

            Console.WriteLine("Started. Press ENTER to stop.");
            Console.ReadLine();

            server.Shutdown(true);
            Console.WriteLine("Stopped.");
        }
    }
}
