using Microsoft.Extensions.Options;

namespace BsgOrderBook.Web.Exchange;

public sealed class BitstampClient : IBitstampClient
{
    private readonly HttpClient _httpClient;
    private readonly BitstampOptions _options;

    public BitstampClient(HttpClient httpClient, IOptions<BitstampOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GetRawOrderBookAsync(CancellationToken cancellationToken)
    {
        string pair = _options.Pair.ToLowerInvariant();
        using HttpResponseMessage response = await _httpClient.GetAsync(
            $"api/v2/order_book/{pair}/",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
