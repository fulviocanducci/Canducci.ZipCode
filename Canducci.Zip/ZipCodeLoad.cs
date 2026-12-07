using Canducci.Zip.Exceptions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Internals;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Canducci.Zip
{
    /// <summary>Provides synchronous and asynchronous ZIP code searches.</summary>
    public class ZipCodeLoad : IZipCodeLoad
    {
        private readonly HttpClient httpClient;

        /// <summary>Initializes a new <see cref="ZipCodeLoad"/> instance.</summary>
        public ZipCodeLoad(HttpClient client)
        {
            httpClient = client;
        }

        /// <inheritdoc />
        public async Task<ZipCodeResult> FindAsync(ZipCode value)
        {
            using (HttpResponseMessage message = await httpClient.GetAsync(Urls.Create(value)))
            {
                message.EnsureSuccessStatusCode();
                return await message.ToZipCodeAsync();
            }
        }

        /// <inheritdoc />
        public async Task<ZipCodeResult> FindAsync(string value)
        {
            if (ZipCode.TryParse(value, out ZipCode zipCode))
            {
                return await FindAsync(zipCode);
            }
            throw new ZipCodeException();
        }

        /// <inheritdoc />
        public void Dispose()
        {
            httpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
