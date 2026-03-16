namespace INV.Client.Services.Generics;

public interface IGenericApi
{
    Task<T?> GetAsync<T>(string uri, CancellationToken ct = default);

    Task<T?> PostAsync<T>(string uri, object data, CancellationToken ct = default);

    Task<TResult?> PostAsync<T, TResult>(string uri, T data, CancellationToken ct = default);

    Task<T?> PutAsync<T>(string uri, object data, CancellationToken ct = default);

    Task DeleteAsync(string uri, CancellationToken ct = default);
}