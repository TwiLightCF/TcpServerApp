using TouchSocket.Core;
using TouchSocket.Sockets;

namespace TcpServerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
        MyClass MyClass { get; set; }
    }

    class MyTcpPlubgin : PluginBase, ITcpReceivedPlugin
    {
        public async Task OnTcpReceived(ITcpSession client, ReceivedDataEventArgs e)
        {
            if (client is TcpSessionClient  sessionClient)
            {
                var se= sessionClient.Id;
                if (se != null) { }
                List<List<string>> strings = new List<List<string>>();
                strings.Clear();
                se = "ETs";
            }
            await e.InvokeNext();
        }
    }
    class MyClass
    {
        private void SR()
        {
            Console.WriteLine("Hello");
        }
    }
}
