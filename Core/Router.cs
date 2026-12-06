using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DarkTalesWebServer.Controllers;

namespace DarkTalesWebServer.Core
{
    public class Router
    {
        private readonly string _rootPath;

        public Router(string rootPath)
        {
            _rootPath = rootPath;
        }

        public async Task RouteRequest(HttpListenerContext context)
        {
            string path = Uri.UnescapeDataString(context.Request.Url.AbsolutePath);
            if (path == "/") path = "/index.html";

            if (path == "/api/search")
            {
                var apiController = new ApiController();
                await apiController.Search(context);
                return;
            }
            if (path == "/admin")
            {
                var adminCtrl = new AdminController();
                await adminCtrl.Index(context);
                return;
            }
            if (path == "/admin/add")
            {
                var adminCtrl = new AdminController();
                await adminCtrl.Add(context);
                return;
            }
            if (path == "/admin/delete")
            {
                var adminCtrl = new AdminController();
                await adminCtrl.Delete(context);
                return;
            }
            if (path == "/api/login")
            {
                var authCtrl = new AuthController();
                await authCtrl.Login(context);
                return;
            }
            if (path == "/api/register")
            {
                var authCtrl = new AuthController();
                await authCtrl.Register(context);
                return;
            }

            if (path == "/cards")
            {
                var controller = new CardController();
                await controller.List(context);
                return;
            }

            await ServeStaticFile(context, path);
        }

        private async Task ServeStaticFile(HttpListenerContext context, string path)
        {
            var response = context.Response;
            try
            {
                string cleanPath = path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string filePath = Path.Combine(_rootPath, cleanPath);

                if (File.Exists(filePath))
                {
                    byte[] buffer = File.ReadAllBytes(filePath);
                    string ext = Path.GetExtension(filePath).ToLower();

                    response.ContentType = ext switch
                    {
                        ".html" => "text/html; charset=utf-8",
                        ".css" => "text/css; charset=utf-8",
                        ".js" => "application/javascript; charset=utf-8",
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".png" => "image/png",
                        _ => "application/octet-stream"
                    };

                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                }
                else
                {
                    response.StatusCode = 404;
                    response.ContentType = "text/html; charset=utf-8";
                    byte[] buffer = Encoding.UTF8.GetBytes("<h1>404 - Страница или файл не найдены</h1>");
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                }
            }
            catch
            {
                response.StatusCode = 500;
            }
            finally
            {
                response.Close();
            }
        }
    }
}
