using System.Net.Sockets;

namespace IgdrasilEngine.Engine.Network.KeyProviders;

public class RemoteKeyProvider(string host) : IKeyProvider
{
    private readonly HttpClient _client = new();

    public async Task Start(bool server)
    {
        if (!server) return;
        var request = new HttpRequestMessage(HttpMethod.Post, $"{host}/start");
        await _client.SendAsync(request);
    }

    public async Task<byte[]> GetKey(string address)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{host}/key?address={address}");
        var response = await _client.SendAsync(request);
        return await response.Content.ReadAsByteArrayAsync();
    }

    public async Task<bool> SendKey(string address, byte[] key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{host}/key?address={address}");
        request.Content = new ByteArrayContent(key);
        var response = await _client.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

    public async Task Stop()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{host}/stop");
        await _client.SendAsync(request);
    }
}