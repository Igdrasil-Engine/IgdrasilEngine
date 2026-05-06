using System.Net;
using System.Text;

namespace GuidingTurtle.Services
{
    /// <summary>
    /// Простой статический HTTP сервер для тестирования документации
    /// </summary>
    public class StaticServer
    {
        /// <summary>
        /// Полный путь к корневой папке, из которой раздаются файлы
        /// </summary>
        private readonly string _documentRoot;

        /// <summary>
        /// Номер порта, на котором слушает сервер
        /// </summary>
        private readonly int _port;
        private readonly string _baseUrl;

        /// <summary>
        /// Экземпляр HttpListener для обработки HTTP запросов
        /// </summary>
        private HttpListener? _listener;

        /// <summary>
        /// Создает простой статический сервер, обслуживающий папку с документацией.
        /// </summary>
        /// <param name="documentRoot">Корневая папка, из которой раздаются файлы.</param>
        /// <param name="port">Порт HTTP-сервера (по умолчанию 8000).</param>
        public StaticServer(string documentRoot, string baseUrl, int port = 8000)
        {
            _documentRoot = Path.GetFullPath(documentRoot);
            _port = port;
            _baseUrl = baseUrl;
        }

        /// <summary>
        /// Запускает сервер и начинает обслуживать HTTP-запросы.
        /// </summary>
        /// <param name="onStarted">Опциональный колбэк с сообщением о старте.</param>
        public async Task StartAsync(Action<string>? onStarted = null)
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://localhost:{_port}{_baseUrl}/");
            _listener.Start();

            var url = $"http://localhost:{_port}{_baseUrl}/";
            onStarted?.Invoke($"Static server started at {url}");

            try
            {
                while (_listener.IsListening)
                {
                    HttpListenerContext context = _listener.GetContext();
                    _ = HandleRequestAsync(context);
                }
            }
            catch (ObjectDisposedException)
            {
                // Сервер был остановлен
            }
            catch (HttpListenerException)
            {
                // Сервер был остановлен
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// Останавливает сервер и освобождает ресурсы.
        /// </summary>
        public void Stop()
        {
            _listener?.Stop();
            _listener?.Close();
        }

        /// <summary>
        /// Асинхронно обрабатывает входящий HTTP-запрос.
        /// </summary>
        private async Task HandleRequestAsync(HttpListenerContext context)
        {
            try
            {
                var request = context.Request;
                var response = context.Response;

                // Убираем query string и параметры
                var path = Uri.UnescapeDataString((request.RawUrl ?? "/").Split('?')[0]);
                path = path[_baseUrl.Length..];
                if (path == "/")
                    path = "/index.html";

                // Безопасность: не даем доступ вне документов
                var fullPath = Path.Combine(_documentRoot, path.TrimStart('/'));
                var normalizedPath = Path.GetFullPath(fullPath);

                if (!normalizedPath.StartsWith(_documentRoot))
                {
                    response.StatusCode = 403;
                    response.Close();
                    return;
                }

                // Если это папка, пытаемся загрузить index.html
                if (Directory.Exists(normalizedPath))
                {
                    normalizedPath = Path.Combine(normalizedPath, "index.html");
                }

                if (File.Exists(normalizedPath))
                {
                    // Определяем MIME тип
                    var contentType = GetMimeType(normalizedPath);
                    response.ContentType = contentType;
                    response.StatusCode = 200;

                    byte[] buffer = await File.ReadAllBytesAsync(normalizedPath);
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                }
                else
                {
                    response.StatusCode = 404;
                    var notFound = Encoding.UTF8.GetBytes("404 - Not Found");
                    response.ContentLength64 = notFound.Length;
                    response.OutputStream.Write(notFound, 0, notFound.Length);
                }

                response.OutputStream.Close();
            }
            catch (Exception ex)
            {
                try
                {
                    context.Response.StatusCode = 500;
                    var error = Encoding.UTF8.GetBytes($"500 - Server Error: {ex.Message}");
                    context.Response.ContentLength64 = error.Length;
                    context.Response.OutputStream.Write(error, 0, error.Length);
                    context.Response.OutputStream.Close();
                }
                catch { }
            }
        }

        /// <summary>
        /// Определяет MIME тип по расширению файла
        /// </summary>
        /// <param name="path">Пать к файлу</param>
        /// <returns>MIME тип энтити</returns>
        private static string GetMimeType(string path)
        {
            var ext = Path.GetExtension(path).ToLower();
            return ext switch
            {
                ".html" => "text/html",
                ".htm" => "text/html",
                ".css" => "text/css",
                ".js" => "application/javascript",
                ".json" => "application/json",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".svg" => "image/svg+xml",
                ".woff" => "font/woff",
                ".woff2" => "font/woff2",
                ".ttf" => "font/ttf",
                ".eot" => "application/vnd.ms-fontobject",
                ".ico" => "image/x-icon",
                ".xml" => "application/xml",
                ".txt" => "text/plain",
                ".md" => "text/markdown",
                _ => "application/octet-stream"
            };
        }
    }
}
