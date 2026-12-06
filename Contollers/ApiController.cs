using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DarkTalesWebServer.DataAccess;

namespace DarkTalesWebServer.Controllers
{
    public class ApiController
    {
        private readonly CardDao _cardDao;

        public ApiController()
        {
            _cardDao = new CardDao();
        }

        public async Task Search(HttpListenerContext context)
        {
            try
            {
                string query = context.Request.QueryString["q"] ?? "";
                var cards = _cardDao.SearchCards(query);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string json = JsonSerializer.Serialize(cards, options);

                byte[] buffer = Encoding.UTF8.GetBytes(json);
                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.ContentLength64 = buffer.Length;
                await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                Console.WriteLine("Ошибка API: " + ex.Message);
            }
            finally
            {
                context.Response.Close();
            }
        }
    }
}
