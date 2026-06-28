namespace Almanal.Application.Infrastructure;

using Almanal.Application.Common.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class Registration
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var smtpSettings = configuration.GetSection("Infrastructure:Smtp").Get<SmtpSettings>();

        services.AddSingleton(smtpSettings);

        services.AddScoped<IEmailService, EmailService>();
    }
}