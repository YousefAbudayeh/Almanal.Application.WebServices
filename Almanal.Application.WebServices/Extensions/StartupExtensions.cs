using Almanal.Application.Domain.Services;
using Almanal.Application.Identity;
using Almanal.Application.Infrastructure;
using Almanal.Application.Persistence;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Almanal.Application.WebServices.Extensions;

internal static class StartupExtensions
{
    public static void SetupServices(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        builder.Services.AddControllers()
           .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)))
           .AddDataAnnotationsLocalization(options => { options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)); });

        builder.Services.AddOpenApi();

        services.AddIdentityServices(configuration);
        services.AddPersistenceServices(configuration);
        services.AddInfrastructureServices(configuration);
        services.AddCustomerDomainServices(configuration);
        services.AddHttpClient();
    }
}