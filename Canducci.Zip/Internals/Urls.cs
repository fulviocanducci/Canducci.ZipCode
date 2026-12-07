using Canducci.Zip.Models;
using System;

namespace Canducci.Zip.Internals
{
    /// <summary>Registers the ZIP code lookup service.</summary>
    public static class Urls
    {
        /// <summary>BaseUrl</summary>
        public static Uri BaseUrl = new Uri("http://viacep.com.br");
        internal const string ZipCodeUrl = "/ws/{0}/json/";
        internal const string AddressCodeUrl = "/ws/{0}/{1}/{2}/json/";

        internal static string Create(AddressCode value)
        {
            return string.Format(AddressCodeUrl, value.Uf.ToString(), value.City, value.Address);
        }

        internal static string Create(ZipCode zipCode)
        {
            return string.Format(ZipCodeUrl, zipCode.Value);
        }
    }
}
