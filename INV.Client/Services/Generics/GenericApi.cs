using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace INV.Client.Services.Generics;

public class GenericApi(HttpClient httpClient) : IGenericApi
{
    private readonly HttpClient _httpClient = httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Task<T?> GetAsync<T>(string uri, CancellationToken ct = default)
        => SendAsync<T>(HttpMethod.Get, uri, null, ct);

    public Task<T?> PostAsync<T>(string uri, object data, CancellationToken ct = default)
        => SendAsync<T>(HttpMethod.Post, uri, data, ct);

    public Task<TResult?> PostAsync<T, TResult>(string uri, T data, CancellationToken ct = default)
        => SendAsync<TResult>(HttpMethod.Post, uri, data, ct);

    public Task<T?> PutAsync<T>(string uri, object data, CancellationToken ct = default)
        => SendAsync<T>(HttpMethod.Put, uri, data, ct);

    public async Task DeleteAsync(string uri, CancellationToken ct = default)
    {
        var response = await _httpClient.DeleteAsync(uri, ct);
        response.EnsureSuccessStatusCode();
    }

    private async Task<T?> SendAsync<T>(
        HttpMethod method,
        string uri,
        object? data,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, uri);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        if (data != null)
            request.Content = JsonContent.Create(data);

        var response = await _httpClient.SendAsync(request, ct);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(error);
        }

        if (response.Content == null)
            return default;

        await using var stream = await response.Content.ReadAsStreamAsync(ct);

        return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, ct);
    }
}