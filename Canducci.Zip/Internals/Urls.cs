using System;

namespace Canducci.Zip.Internals
{
    internal static class Urls
    {
        internal const string AddressCodeUrl = "http://viacep.com.br/ws/{0}/{1}/{2}/json/";

        internal static Uri CreateUrl(AddressCode value)
        {
            return new Uri(string.Format(AddressCodeUrl, value.Uf.ToString(), value.City, value.Address));
        }
    }
}
