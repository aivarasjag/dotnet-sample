using System.Text.Json.Serialization;
using MinimalSample.Api;
using MinimalSample.Application.Abstractions;
using MinimalSample.Application.Games;
using MinimalSample.Application.Orders;
using MinimalSample.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IGameCatalog, InMemoryGameCatalog>();
builder.Services.AddSingleton<GameSearchService>();
builder.Services.AddSingleton<OrderQuoteService>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapRootEndpoint();
app.MapGameEndpoints();
app.MapOrderEndpoints();

app.Run();
