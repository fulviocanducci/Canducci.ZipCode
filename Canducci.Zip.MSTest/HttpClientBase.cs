using Canducci.Zip.Internals;
using System.Net.Http;

namespace Canducci.Zip.MSTest
{
    internal static class HttpClientBase
    {
        internal static HttpClient Create()
        {
            return new HttpClient()
            {
                BaseAddress = Urls.BaseUrl
            };
        }
    }
}
