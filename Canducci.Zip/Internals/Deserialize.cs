using System.Text.Json;

namespace Canducci.Zip.Internals
{
    internal static class Deserialize
    {
        internal static T ConvertTo<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
