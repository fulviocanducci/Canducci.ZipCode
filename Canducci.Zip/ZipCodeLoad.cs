using Canducci.Zip.Exceptions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;

namespace Canducci.Zip
{
    /// <summary>Provides synchronous and asynchronous ZIP code searches.</summary>
    public class ZipCodeLoad : IZipCodeLoad
    {
        /// <summary>Initializes a new <see cref="ZipCodeLoad"/> instance.</summary>
        public ZipCodeLoad() { }

        /// <inheritdoc />
        public ZipCodeResult Find(ZipCode value)
        {
            return Internals.Results.ToZipCode(value);
        }

        /// <inheritdoc />
        public ZipCodeResult Find(string value)
        {
            if (ZipCode.TryParse(value, out ZipCode zipCode))
            {
                return Find(zipCode);
            }
            throw new ZipCodeException();
        }

        /// <inheritdoc />
        public async Task<ZipCodeResult> FindAsync(ZipCode value)
        {
            return await Internals.Results.ToZipCodeAsync(value);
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
            GC.SuppressFinalize(this);
        }
    }
}
