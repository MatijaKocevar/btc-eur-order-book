using BsgOrderBook.Web.Exchange;

using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<BitstampOptions>(
    builder.Configuration.GetSection(BitstampOptions.SectionName));

builder.Services.AddHttpClient<IBitstampClient, BitstampClient>((serviceProvider, httpClient) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<BitstampOptions>>().Value;
    httpClient.BaseAddress = new Uri($"{options.BaseUrl.TrimEnd('/')}/");
    httpClient.Timeout = TimeSpan.FromSeconds(10);
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BsgOrderBook/1.0");
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
