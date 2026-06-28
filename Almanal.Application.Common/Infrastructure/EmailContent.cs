namespace Almanal.Application.Common.Infrastructure;

public class EmailContent
{
    public string To { get; set; }

    public string Body { get; set; }

    public string Subject { get; set; }

    public ICollection<KeyValuePair<string, byte[]>>? Attachments { get; set; }
}