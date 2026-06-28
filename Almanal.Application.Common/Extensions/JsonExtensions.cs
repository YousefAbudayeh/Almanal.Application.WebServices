namespace Almanal.Application.Common.Extensions;

using System.Text.Json;

public static class JsonExtensions
{
    private static readonly JsonSerializerOptions DefaultOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static string Serialise(this object data)
    {
        return JsonSerializer.Serialize(data, DefaultOptions);
    }

    public static T Deserialise<T>(this string json)
    {
        return JsonSerializer.Deserialize<T>(json, DefaultOptions);
    }

    public static JsonDocument JsonDocumentFromObject<TValue>(TValue value, JsonSerializerOptions options = default)
        => JsonDocumentFromObject(value, typeof(TValue), options ?? DefaultOptions);

    public static JsonDocument JsonDocumentFromObject(object value, Type type, JsonSerializerOptions options = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, options ?? DefaultOptions);
        return JsonDocument.Parse(bytes);
    }

    public static JsonElement JsonElementFromObject<TValue>(TValue value, JsonSerializerOptions options = default)
        => JsonElementFromObject(value, typeof(TValue), options ?? DefaultOptions);

    public static JsonElement JsonElementFromObject(object value, Type type, JsonSerializerOptions options = default)
    {
        using var doc = JsonDocumentFromObject(value, type, options ?? DefaultOptions);
        return doc.RootElement.Clone();
    }
}