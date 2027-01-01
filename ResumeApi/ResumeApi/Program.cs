using Azure.AI.OpenAI;
using Azure.Identity;
using Azure.Search.Documents;
using Azure.Storage.Blobs;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Options;
using ResumeApi.Models;
using ResumeApi.Options;
using ResumeApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.SectionName));
builder.Services.Configure<CosmosOptions>(builder.Configuration.GetSection(CosmosOptions.SectionName));
builder.Services.Configure<AzureOpenAIOptions>(builder.Configuration.GetSection(AzureOpenAIOptions.SectionName));

builder.Services.AddSingleton(_ => new SearchClient(
    new Uri(builder.Configuration["AzureSearch:Endpoint"]!),
    builder.Configuration["AzureSearch:IndexName"] ?? "resumes-index",
    new AzureCliCredential()));

builder.Services.AddAzureClients(clients =>
{
    clients.AddBlobServiceClient(new Uri(builder.Configuration["Storage:AccountUrl"]!))
           .WithCredential(new AzureCliCredential());
});


builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<AzureOpenAIOptions>>().Value;
    return new AzureOpenAIClient(new Uri(options.Endpoint), new AzureCliCredential())
        .GetChatClient(options.DeploymentName);
});

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<BlobServiceClient>()
      .GetBlobContainerClient(sp.GetRequiredService<IOptions<StorageOptions>>().Value.ContainerName));

// cosmos db

builder.Services.AddSingleton<CosmosClient>(sp =>
{
    var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
    return new CosmosClient(options.Endpoint, new AzureCliCredential() , new CosmosClientOptions
    {
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    });
});

builder.Services.AddSingleton<Container>(sp =>
{
    var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
    return sp.GetRequiredService<CosmosClient>().GetContainer(options.DatabaseName, options.ContainerName);
});


builder.Services.AddScoped<IResumeStorage, BlobResumeStorage>();
builder.Services.AddScoped<ICandidateRepository, CosmosCandidateRepository>();
builder.Services.AddScoped<IResumeIndexSearch, AzureResumeIndexSearch>();
builder.Services.AddScoped<ICandidateSearchService, CandidateSearchService>();
builder.Services.AddScoped<IAnswerGenerator, AzureOpenAIAnswerGenerator>();
builder.Services.AddScoped<IQueryExpander, AzureOpenAIQueryExpander>();
builder.Services.AddScoped<IResumeAnswerService, ResumeAnswerService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder.Build();

//app.UseSwagger();
//app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();