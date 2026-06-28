namespace Almanal.Application.Persistence.Extensions;

internal static class PostgresExtensions
{
    public static string ToSearchQuery(this string text)
    {
        var searchQuery = text.Trim();

        if (searchQuery.IndexOf(" ") != -1)
        {
            searchQuery = searchQuery.Replace(" ", ":*<->");
        }

        return $"{searchQuery}:*";
    }
}
