using System.Resources;
using System.Text;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Processing.Commands;

public class UrlCommand : ICommand
{
    private readonly HttpClient _client = new();
    public string Name => "url";

    public void Execute(TextProcessor.Engine engine)
    {
        var url = engine.Pop();
        try
        {
            var uri = new Uri(url);

            if (uri.IsFile)
                engine.Push(File.ReadAllText(uri.AbsolutePath));
            else if (uri.Scheme == "pack") {
                using var stream = ResourceHelper.LoadResourceFromUri(uri);
                stream.Position = 0;
                using var reader = new StreamReader(stream, Encoding.UTF8);
                engine.Push(reader.ReadToEnd());
            } else {
                var task = ReadUrlAsync(uri);
                task.Wait();
                if (!task.IsCompletedSuccessfully)
                    throw task.Exception ?? new Exception("Failed to get data from url");
                engine.Push(task.Result);
            }
        }
        catch
        {
            engine.Push(File.ReadAllText(url));
        }
    }

    private async Task<string> ReadUrlAsync(Uri uri)
    {
        var response = await _client.GetAsync(uri);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadAsStringAsync()
            : throw new HttpRequestException($"Unable to load style sheet:\n{response}");
    }

   
}