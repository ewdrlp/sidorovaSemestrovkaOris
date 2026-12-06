using System;
using System.Threading.Tasks;
using DarkTalesWebServer.Core;

namespace DarkTalesWebServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Создаем наш сервер. 
            // http://localhost:8080/ - адрес. 
            var server = new WebServer("http://localhost:8080/", "wwwroot");

            await server.StartAsync();
        }
    }
}