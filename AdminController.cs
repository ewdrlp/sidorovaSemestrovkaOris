using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DarkTalesWebServer.DataAccess;
using DarkTalesWebServer.Models;
using DarkTalesWebServer.Services;

namespace DarkTalesWebServer.Controllers
{
    public class AdminController
    {
        private readonly CardDao _cardDao = new CardDao();
        private readonly TemplateEngine _templateEngine = new TemplateEngine();

        public async Task Index(HttpListenerContext context)
        {
            var authCookie = context.Request.Cookies["auth_user"];
            if (authCookie == null)
            {
                context.Response.Redirect("/auth.html");
                context.Response.Close();
                return;
            }
            var cards = _cardDao.GetAllCards();
            var cardDictionaries = new List<Dictionary<string, string>>();

            foreach (var card in cards)
            {
                cardDictionaries.Add(new Dictionary<string, string>
                {
                    { "Id", card.Id.ToString() },
                    { "Name", card.Name },
                    { "CardType", card.CardType },
                    { "ImageUrl", card.ImageUrl }
                });
            }

            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Views", "admin.html");
            var commonData = new Dictionary<string, string> { { "PageTitle", "Админ-панель" } };

            string html = _templateEngine.RenderList(templatePath, commonData, cardDictionaries, "cards");
            await SendHtml(context, html);
        }

        public async Task Add(HttpListenerContext context)
        {
            if (context.Request.HttpMethod != "POST") return;

            using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
            string body = await reader.ReadToEndAsync();
            var formData = ParseFormData(body);

            string name = formData.ContainsKey("name") ? formData["name"] : "";
            string pointsStr = formData.ContainsKey("points") ? formData["points"] : "0";

            if (!Regex.IsMatch(name, @"^[а-яА-Яa-zA-Z\s]+$") || name.Length < 2)
            {
                await SendHtml(context, "<h1 style='color:red'>Ошибка: Название должно содержать только буквы!</h1><a href='/admin' style='color:white'>Назад</a>");
                return;
            }

            if (!int.TryParse(pointsStr, out int points))
            {
                await SendHtml(context, "<h1 style='color:red'>Ошибка: Очки должны быть числом!</h1><a href='/admin' style='color:white'>Назад</a>");
                return;
            }

            var newCard = new Card
            {
                Name = name,
                CardType = formData.ContainsKey("type") ? formData["type"] : "Игровая",
                Description = formData.ContainsKey("description") ? formData["description"] : "",
                ImageUrl = formData.ContainsKey("img") ? formData["img"] : "",
                Points = points
            };

            _cardDao.AddCard(newCard);

            context.Response.Redirect("/admin");
            context.Response.Close();
        }

        public async Task Delete(HttpListenerContext context)
        {
            string idStr = context.Request.QueryString["id"];
            if (int.TryParse(idStr, out int id))
            {
                _cardDao.DeleteCard(id);
            }
            context.Response.Redirect("/admin");
            context.Response.Close();
        }

        private async Task SendHtml(HttpListenerContext context, string html)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(html);
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }

        private Dictionary<string, string> ParseFormData(string body)
        {
            var dict = new Dictionary<string, string>();
            foreach (var pair in body.Split('&'))
            {
                var parts = pair.Split('=');
                if (parts.Length == 2)
                {
                    dict[Uri.UnescapeDataString(parts[0])] = Uri.UnescapeDataString(parts[1].Replace("+", " "));
                }
            }
            return dict;
        }
    }
}
