using Azure.Identity;
using Azure.Storage.Blobs;
using Mas.Api.Core.Implementation;
using Mas.Api.Core.Interface;
using Mas.Api.WebApi.Config;
using Mas.Api.WebApi.Middleware;
using Mas.Api.WebApi.Swagger; // added for swagger op filter
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Caching;
using Mas.Common.Core.Extensions;
using Mas.Common.Core.Interface;
using Mas.Common.Core.VaultManager;
using Mas.Common.Database.Factory;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Repository;
using Mas.Common.Logging.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace Mas.Api.WebApi
{
    [ExcludeFromCodeCoverage]
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            IApiConfiguration apiConfiguration = new ApiConfiguration();
            builder.Configuration.Bind(apiConfiguration);


            var masKeyVaultUrl = Environment.GetEnvironmentVariable("MAS-KV-URL");
            if (!string.IsNullOrEmpty(masKeyVaultUrl))
            {
                apiConfiguration.KeyVaultSettings.VaultAddress = masKeyVaultUrl;
            }

            var masKeyVaultClientId = Environment.GetEnvironmentVariable("AZURE_CLIENT_ID");
            if (!string.IsNullOrEmpty(masKeyVaultClientId))
            {
                apiConfiguration.KeyVaultSettings.ClientId = masKeyVaultClientId;
            }

            //Add Key Vault
            builder.Services.AddSingleton<IVaultSettings>(apiConfiguration.KeyVaultSettings);
            builder.Services.AddSingleton<ISecretClientFactory, SecretClientFactory>();
            builder.Services.AddSingleton<IKeyVaultSecrets, AzureKeyVaultSecrets>();

            // Add Memoenry Cache
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<ICache, InMemoryCache>();

            var serviceProvider = builder.Services.BuildServiceProvider();
            var keyVault = serviceProvider.GetRequiredService<IKeyVaultSecrets>();
            apiConfiguration.TransformConfiguration(keyVault, new[] { "akv" });

            serviceProvider.Dispose();

            // add appinsights
            builder.Configuration["ApplicationInsights:ConnectionString"] = apiConfiguration.ApplicationInsights.ConnectionString;
            builder.Services.AddApplicationInsightsTelemetry();
            builder.Services.UseLogger(builder.Configuration);

            // Add services to the container.
            builder.Services.AddControllers();

            // swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.OperationFilter<MachineCredentialHeadersOperationFilter>();
            });
            // Register SecretClient and your service
            builder.Services.AddSingleton<IDbConfiguration>(apiConfiguration.MongoDbConfiguration);

            builder.Services.AddSingleton<IDbClientFactory, MongoDbClientFactory>();
            builder.Services.AddSingleton(typeof(IMongoDbRepository<>), typeof(MongoDbRepository<>) );
            builder.Services.AddScoped<IWorkstationService, WorkstationService>();


            //Register BlobServiceClient with managed identity
            builder.Services.AddSingleton(_ =>
                new BlobServiceClient(new Uri(apiConfiguration.BlobStorageConfig.BlobStorageAddress), new DefaultAzureCredential()));
            builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();

            //Disable Automatic Model State Validation
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseRouting();

            // Apply machine credential validation only for endpoints decorated with [MachineCredential]
            app.UseMiddleware<MachineCredentialMiddleware>();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
