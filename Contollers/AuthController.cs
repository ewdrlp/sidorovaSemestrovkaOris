using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DarkTalesWebServer.DataAccess;

namespace DarkTalesWebServer.Controllers
{
    public class AuthController
    {
        private readonly UserDao _userDao = new UserDao();

        public async Task Login(HttpListenerContext context)
        {
            try
            {
                if (context.Request.HttpMethod != "POST") return;

                string body;
                using (var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
                {
                    body = await reader.ReadToEndAsync();
                }

                Console.WriteLine($"Пришло от формы: {body}");

                string email = "";
                string password = "";

                foreach (var pair in body.Split('&'))
                {
                    var parts = pair.Split('=');
                    if (parts.Length == 2)
                    {
                        string key = WebUtility.UrlDecode(parts[0]);
                        string value = WebUtility.UrlDecode(parts[1]);

                        if (key == "email") email = value;
                        if (key == "password") password = value;
                    }
                }

                Console.WriteLine($"Пытаюсь войти: Email='{email}', Пароль='{password}'");

                var user = _userDao.Authenticate(email, password);

                if (user != null)
                {
                    var cookie = new Cookie("auth_user", user.Username);
                    cookie.Path = "/";
                    context.Response.SetCookie(cookie);

                    Console.WriteLine($"Успешный вход: {user.Username}, Роль: {user.Role}");

                    if (user.Role == "Admin")
                    {
                        context.Response.Redirect("/admin");
                    }
                    else
                    {
                        context.Response.Redirect("/");
                    }
                }
                else
                {
                    Console.WriteLine("Провал: неверный логин/пароль.");
                    byte[] buffer = Encoding.UTF8.GetBytes("<h1 style='color:red'>Ошибка: Неверный Email или пароль!</h1><a href='/auth.html'>Назад</a>");
                    context.Response.ContentType = "text/html; charset=utf-8";
                    context.Response.ContentLength64 = buffer.Length;
                    await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"КРИТИЧЕСКАЯ ОШИБКА ВХОДА: {ex.Message}");
                byte[] buffer = Encoding.UTF8.GetBytes("<h1 style='color:red'>Ошибка сервера при входе</h1><a href='/auth.html'>Назад</a>");
                context.Response.ContentType = "text/html; charset=utf-8";
                context.Response.ContentLength64 = buffer.Length;
                await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            }
            finally
            {
                context.Response.Close(); 
            }
        }
        public async Task Register(HttpListenerContext context)
        {
            try
            {
                if (context.Request.HttpMethod != "POST") return;

                string body;
                using (var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
                {
                    body = await reader.ReadToEndAsync();
                }

                string username = "";
                string email = "";
                string password = "";

                foreach (var pair in body.Split('&'))
                {
                    var parts = pair.Split('=');
                    if (parts.Length == 2)
                    {
                        string key = WebUtility.UrlDecode(parts[0]);
                        string value = WebUtility.UrlDecode(parts[1]);

                        if (key == "username") username = value;
                        if (key == "email") email = value;
                        if (key == "password") password = value;
                    }
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                {
                    await SendError(context, "Некорректный email!");
                    return;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9а-яА-Я]{3,15}$"))
                {
                    await SendError(context, "Имя должно быть от 3 до 15 символов (только буквы и цифры)!");
                    return;
                }
                if (password.Length < 6)
                {
                    await SendError(context, "Пароль должен быть не менее 6 символов!");
                    return;
                }

                bool success = _userDao.RegisterUser(username, email, password);

                if (success)
                {
                    Console.WriteLine($"Успешная регистрация: {email}");
                    context.Response.Redirect("/auth.html");
                }
                else
                {
                    await SendError(context, "Этот Email уже зарегистрирован!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка регистрации: {ex.Message}");
                await SendError(context, "Ошибка сервера при регистрации.");
            }
            finally
            {
                context.Response.Close();
            }
        }

        private async Task SendError(HttpListenerContext context, string message)
        {
            byte[] buffer = Encoding.UTF8.GetBytes($"<h1 style='color:red'>{message}</h1><a href='/auth.html' style='color:white'>Назад</a>");
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
        }
    }
}
