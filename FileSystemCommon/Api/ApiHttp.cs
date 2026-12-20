using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FileSystemCommon.Api;

/// <summary>Gemeinsame HTTP-Logik aller Sub-APIs.</summary>
internal sealed class ApiHttp(HttpClient client, bool disposeClient) : IDisposable
{
    private static readonly JsonSerializerOptions readOptions = new JsonSerializerOptions()
    {
        PropertyNameCaseInsensitive = true,
    };

    public HttpClient Client { get; } = client;

    public static bool IsSuccess(HttpStatusCode status)
    {
        return (int)status >= 200 && (int)status <= 299;
    }

    public static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    public static string Id(Guid uuid) => uuid.ToString("D");

    public static StringContent Json<T>(T body)
    {
        return new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
    }

    /// <summary>Baut eine relative URL. Paare mit Wert null werden weggelassen.</summary>
    public static string Url(string path, params string?[] keyValues)
    {
        if (keyValues.Length % 2 != 0) throw new ArgumentException("Key without value.", nameof(keyValues));

        StringBuilder builder = new StringBuilder(path);
        bool first = true;

        for (int i = 0; i < keyValues.Length; i += 2)
        {
            string? key = keyValues[i];
            string? value = keyValues[i + 1];
            if (key == null || value == null) continue;

            builder.Append(first ? '?' : '&');
            builder.Append(Uri.EscapeDataString(key));
            builder.Append('=');
            builder.Append(Uri.EscapeDataString(value));
            first = false;
        }

        return builder.ToString();
    }

    public async Task SendAsync(HttpMethod method, string url, CancellationToken ct, HttpContent? content = null)
    {
        using HttpRequestMessage request = new HttpRequestMessage(method, url);
        request.Content = content;
        using HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false);
        await EnsureSuccessAsync(response).ConfigureAwait(false);
    }

    public async Task<T> SendJsonAsync<T>(HttpMethod method, string url, CancellationToken ct,
        HttpContent? content = null)
    {
        string text;

        using (HttpRequestMessage request = new HttpRequestMessage(method, url))
        {
            request.Content = content;
            using (HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false))
            {
                await EnsureSuccessAsync(response).ConfigureAwait(false);

                string? mediaType = response.Content.Headers.ContentType?.MediaType;
                if (mediaType != "application/json")
                {
                    throw new ApiException(response.StatusCode, "No json response.");
                }

                text = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            }
        }

        T? result = JsonSerializer.Deserialize<T>(text, readOptions);
        return result ?? throw new ApiException(HttpStatusCode.OK, "Empty json response.", text);
    }

    public async Task<string> SendStringAsync(HttpMethod method, string url, CancellationToken ct,
        HttpContent? content = null)
    {
        using HttpRequestMessage request = new HttpRequestMessage(method, url);
        request.Content = content;
        using HttpResponseMessage response = await Client.SendAsync(request, ct).ConfigureAwait(false);
        await EnsureSuccessAsync(response).ConfigureAwait(false);
        return await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
    }

    public async Task DownloadAsync(string url, IStreamTarget target, IProgress<long>? progress,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(target);

        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);
        using HttpResponseMessage response = await Client
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        await EnsureSuccessAsync(response).ConfigureAwait(false);

        // Das Ziel wird erst geöffnet, wenn der Server erfolgreich geantwortet hat.
        await using Stream source = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        await using Stream destination = await target.OpenWriteAsync(ct).ConfigureAwait(false);
        byte[] buffer = new byte[81920];
        long total = 0;

        while (true)
        {
            int read = await source.ReadAsync(buffer, ct).ConfigureAwait(false);
            if (read == 0) break;

            await destination.WriteAsync(buffer, 0, read, ct).ConfigureAwait(false);
            total += read;
            progress?.Report(total);
        }

        await destination.FlushAsync(ct).ConfigureAwait(false);
    }

    public async Task UploadMultipartAsync(HttpMethod method, string url, string fieldName, string fileName,
        Stream stream, IProgress<long>? progress, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Stream content = progress == null ? stream : new ProgressReadStream(stream, progress);

        // Das Dispose der Form disposed den StreamContent und damit den Stream.
        using MultipartFormDataContent form = new MultipartFormDataContent();
        form.Add(new StreamContent(content), fieldName, fileName);
        await SendAsync(method, url, ct, form).ConfigureAwait(false);
    }

    /// <summary>
    /// Liest die vom Server aneinandergehängten JSON-Objekte (ohne Trennzeichen) und ruft den Callback
    /// für jedes Objekt auf, sobald es komplett angekommen ist.
    /// </summary>
    public async Task SendManyAsync<TItem>(HttpMethod method, string url, HttpContent content,
        Func<TItem, Task> onItemFunc, CancellationToken ct)
    {
        if (onItemFunc == null) throw new ArgumentNullException(nameof(onItemFunc));

        using HttpRequestMessage request = new HttpRequestMessage(method, url);
        request.Content = content;
        using HttpResponseMessage response = await Client
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        await EnsureSuccessAsync(response).ConfigureAwait(false);

        await using Stream stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        await ReadJsonObjectsAsync(stream, onItemFunc, ct).ConfigureAwait(false);
    }

    // Zählt Klammern auf Byte-Ebene (Strings und Escapes beachtet). Das ist UTF-8-sicher, weil die
    // Zeichen { } " \ nie als Teil eines Multibyte-Zeichens vorkommen. Dekodiert wird erst pro
    // vollständigem Objekt, nie mitten in einem Zeichen.
    private static async Task ReadJsonObjectsAsync<TItem>(Stream stream, Func<TItem, Task> onItemFunc,
        CancellationToken ct)
    {
        byte[] buffer = new byte[8192];
        MemoryStream current = new MemoryStream();
        int depth = 0;
        bool inString = false;
        bool escaped = false;

        while (true)
        {
            int read = await stream.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false);
            if (read == 0) break;

            for (int i = 0; i < read; i++)
            {
                byte b = buffer[i];

                if (depth == 0)
                {
                    if (b != (byte)'{') continue;

                    depth = 1;
                    inString = false;
                    escaped = false;
                    current.SetLength(0);
                    current.WriteByte(b);
                    continue;
                }

                current.WriteByte(b);

                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (b == (byte)'\\') escaped = true;
                    else if (b == (byte)'"') inString = false;
                }
                else if (b == (byte)'"') inString = true;
                else if (b == (byte)'{') depth++;
                else if (b == (byte)'}')
                {
                    depth--;
                    if (depth > 0) continue;

                    string json = Encoding.UTF8.GetString(current.GetBuffer(), 0, (int)current.Length);
                    TItem? item = JsonSerializer.Deserialize<TItem>(json, readOptions);
                    if (item != null) await onItemFunc(item).ConfigureAwait(false);
                }
            }
        }

        if (depth != 0) throw new InvalidDataException("Response ended inside of a json object.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        string? body = null;
        try
        {
            body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch
        {
            // Der Body ist nur ein Zusatz für die Exception.
        }

        throw new ApiException(response.StatusCode,
            $"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}", body);
    }

    public void Dispose()
    {
        if (disposeClient) Client.Dispose();
    }
}