using Canducci.Zip.Exceptions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;
namespace Canducci.Zip
{
    public sealed class AddressCodeLoad : IAddressCodeLoad
    {
        public AddressCodeLoad() { }

        public AddressCodeResult Find(AddressCode value)
        {
            return Internals.Results.ToAddressCode(value);
        }

        public AddressCodeResult Find(ZipCodeUf uf, string city, string address)
        {
            if (AddressCode.TryParse(uf, city, address, out AddressCode addressCode))
            {
                return Find(addressCode);
            }
            throw new AddressCodeException();
        }

        public async Task<AddressCodeResult> FindAsync(AddressCode value)
        {
            return await Internals.Results.ToAddressCodeAsync(value);
        }

        public async Task<AddressCodeResult> FindAsync(ZipCodeUf uf, string city, string address)
        {
            if (AddressCode.TryParse(uf, city, address, out AddressCode addressCode))
            {
                return await FindAsync(addressCode);
            }
            throw new AddressCodeException();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
