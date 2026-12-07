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
    /// <summary>Provides synchronous and asynchronous address searches.</summary>
    public sealed class AddressCodeLoad : IAddressCodeLoad
    {
        private readonly HttpClient httpClient;

        /// <summary>Initializes a new <see cref="AddressCodeLoad"/> instance.</summary>
        public AddressCodeLoad(HttpClient client)
        {
            httpClient = client;
        }

        /// <inheritdoc />
        public async Task<AddressCodeResult> FindAsync(AddressCode value)
        {
            using (HttpResponseMessage message = await httpClient.GetAsync(Urls.Create(value)))
            {
                message.EnsureSuccessStatusCode();
                return await message.ToAddressCodeAsync();
            }
        }

        /// <inheritdoc />
        public async Task<AddressCodeResult> FindAsync(ZipCodeUf uf, string city, string address)
        {
            if (AddressCode.TryParse(uf, city, address, out AddressCode addressCode))
            {
                return await FindAsync(addressCode);
            }
            throw new AddressCodeException();
        }

        /// <inheritdoc />
        public void Dispose()
        {
            httpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
