using System;
using System.Collections.Generic;
using System.IO;
using System.Linq; 
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DarkTalesWebServer.DataAccess;
using DarkTalesWebServer.Models;
using DarkTalesWebServer.Services;

namespace DarkTalesWebServer.Controllers
{
    public class CardController
    {
        private readonly CardDao _cardDao;
        private readonly TemplateEngine _templateEngine;

        public CardController()
        {
            _cardDao = new CardDao();
            _templateEngine = new TemplateEngine();
        }

        public async Task List(HttpListenerContext context)
        {
            try
            {
                List<Card> allCards = _cardDao.GetAllCards();

                var games = ConvertToDict(allCards.Where(c => c.CardType == "Игровая").ToList());
                var plots = ConvertToDict(allCards.Where(c => c.CardType == "Сюжетная").ToList());
                var backs = ConvertToDict(allCards.Where(c => c.CardType == "Рубашка").ToList());

                var listsData = new Dictionary<string, List<Dictionary<string, string>>>
                {
                    { "games", games },
                    { "plots", plots },
                    { "backs", backs }
                };

                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Views", "cards.html");
                var commonData = new Dictionary<string, string> { { "PageTitle", "Коллекция карт" } };

                string html = _templateEngine.Render(templatePath, commonData, listsData);

                byte[] buffer = Encoding.UTF8.GetBytes(html);
                context.Response.ContentType = "text/html; charset=utf-8";
                context.Response.ContentLength64 = buffer.Length;
                await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CardController: {ex.Message}");
                byte[] errorBuffer = Encoding.UTF8.GetBytes("<h1>Ошибка сервера при загрузке карт</h1>");
                context.Response.StatusCode = 500;
                await context.Response.OutputStream.WriteAsync(errorBuffer, 0, errorBuffer.Length);
            }
            finally
            {
                context.Response.Close();
            }
        }

        private List<Dictionary<string, string>> ConvertToDict(List<Card> cards)
        {
            var result = new List<Dictionary<string, string>>();
            foreach (var card in cards)
            {
                result.Add(new Dictionary<string, string>
                {
                    { "Id", card.Id.ToString() },
                    { "Name", card.Name },
                    { "ImageUrl", card.ImageUrl },
                    { "CardType", card.CardType },
                    { "Points", card.Points.ToString() },
                    { "Description", card.Description ?? "" }
                });
            }
            return result;
        }
    }
}
