namespace Almanal.Application.Common.Persistence;

// https://www.postgresql.org/docs/current/errcodes-appendix.html
// https://www.postgresql.org/docs/14/errcodes-appendix.html
public static class ErrorCodes
{
    public static string DuplicateKey = "23505";

    public static string InvalidForeignKey = "23503";
}