using System.Reflection.Metadata;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.Exporter;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using ResumeFunctions.Service;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

//if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
//{
    //builder.Services.AddOpenTelemetry()
    //    .UseFunctionsWorkerDefaults()
    //    .UseAzureMonitorExporter();

    builder.Services.AddSingleton(_ => new CosmosClient(
            builder.Configuration["Cosmos:Endpoint"]!,
            new AzureCliCredential(),
            new CosmosClientOptions
            {
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                }
            }));

  builder.Services.AddSingleton(_ => new SearchIndexClient(new Uri(builder.Configuration["Search:Endpoint"]!), new AzureCliCredential()));

builder.Services.AddSingleton(_ => new SearchClient(new Uri(builder.Configuration["Search:Endpoint"]!),builder.Configuration["Search:IndexName"] ?? "resumes-index",
    new AzureCliCredential()));

builder.Services.AddSingleton<ResumeSearchService>();
builder.Build().Run();
