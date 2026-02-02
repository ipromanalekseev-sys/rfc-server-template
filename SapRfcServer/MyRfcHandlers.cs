using SAP.Middleware.Connector;

namespace SapRfcServer
{
    public class MyRfcHandlers
    {
        [RfcServerFunction(Name = "ZPY_HELLO_RFC")]
        public static void StfcConnection(RfcServerContext ctx, IRfcFunction function)
        {
            function.SetValue("EV_TEXT", "Hello from .NET RFC Server");
        }
    }
}
