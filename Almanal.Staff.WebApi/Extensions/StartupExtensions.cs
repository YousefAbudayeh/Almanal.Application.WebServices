using Microsoft.OpenApi;
using Almanal.Staff.Domain;
using Almanal.Application.Domain;
using Almanal.Application.Identity;
using Almanal.Application.Infrastructure;
using Almanal.Application.Persistence;
using System.Text.Json;
using System.Text.Json.Serialization;
using Almanal.Staff.WebApi;
using Almanal.Application.Domain.Services;
using Almanal.Staff.Domain.Services;

namespace Almanal.Staff.WebApi.Extensions;

internal static class StartupExtensions
{
    public static void ConfigureServices(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services.AddControllers()
         .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)))
         .AddDataAnnotationsLocalization(options => { options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)); });

        ConfigureOpenApi(services);
        services.AddHttpClient();
        services.AddAdminPersistenceServices(configuration);
        services.AddAdminIdentityServices(configuration);
        services.AddInfrastructureServices(configuration);
        services.AddAppDomainServices(configuration);
    }

    private static void ConfigureOpenApi(IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new();

                document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
                {
                    ["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "Enter: Bearer {your JWT token}"
                    }
                };

                document.Security =
                [
                    new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("Bearer", document),
                        new List<string>()                                  
                    }
                }
                ];

                return Task.CompletedTask;
            });
        });
    }
}