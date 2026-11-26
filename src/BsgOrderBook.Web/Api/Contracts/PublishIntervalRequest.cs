namespace BsgOrderBook.Web.Api.Contracts;

public sealed record PublishIntervalRequest(int PublishIntervalSeconds);

public sealed record PublishIntervalResponse(int PublishIntervalSeconds);
