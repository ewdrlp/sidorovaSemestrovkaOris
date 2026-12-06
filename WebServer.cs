using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace DarkTalesWebServer.Core
{
    public class WebServer
    {
        private readonly HttpListener _listener = new HttpListener();
        private readonly Router _router;
        private readonly string _rootPath;

        public WebServer(string url, string rootPath)
        {
            _listener.Prefixes.Add(url);
            _rootPath = Path.Combine(Directory.GetCurrentDirectory(), rootPath);
            _router = new Router(_rootPath); 
        }

        public async Task StartAsync()
        {
            _listener.Start();
            Console.WriteLine($"Сервер запущен! Откройте в браузере: http://localhost:8080/");

            while (true)
            {
                var context = await _listener.GetContextAsync();
                _ = Task.Run(async () => await _router.RouteRequest(context)); 
            }
        }
    }
}