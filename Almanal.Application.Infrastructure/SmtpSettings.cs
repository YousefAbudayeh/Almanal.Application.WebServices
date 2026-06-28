namespace Almanal.Application.Infrastructure;

internal class SmtpSettings
{
    public string Server { get; set; }

    public int Port { get; set; } = 587;

    public string From { get; set; }

    public string Password { get; set; }
}