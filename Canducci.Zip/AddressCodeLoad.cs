using Canducci.Zip.Exceptions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;
namespace Canducci.Zip
{
    /// <summary>Provides synchronous and asynchronous address searches.</summary>
    public sealed class AddressCodeLoad : IAddressCodeLoad
    {
        /// <summary>Initializes a new <see cref="AddressCodeLoad"/> instance.</summary>
        public AddressCodeLoad() { }

        /// <inheritdoc />
        public AddressCodeResult Find(AddressCode value)
        {
            return Internals.Results.ToAddressCode(value);
        }

        /// <inheritdoc />
        public AddressCodeResult Find(ZipCodeUf uf, string city, string address)
        {
            if (AddressCode.TryParse(uf, city, address, out AddressCode addressCode))
            {
                return Find(addressCode);
            }
            throw new AddressCodeException();
        }

        /// <inheritdoc />
        public async Task<AddressCodeResult> FindAsync(AddressCode value)
        {
            return await Internals.Results.ToAddressCodeAsync(value);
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
            GC.SuppressFinalize(this);
        }
    }
}
