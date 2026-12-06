using Canducci.Zip.Exceptions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;

namespace Canducci.Zip
{
    public class ZipCodeLoad : IZipCodeLoad
    {
        public ZipCodeLoad() { }

        public ZipCodeResult Find(ZipCode value)
        {
            return Internals.Results.ToZipCode(value);
        }

        public ZipCodeResult Find(string value)
        {
            if (ZipCode.TryParse(value, out ZipCode zipCode))
            {
                return Find(zipCode);
            }
            throw new ZipCodeException();
        }

        public async Task<ZipCodeResult> FindAsync(ZipCode value)
        {
            return await Internals.Results.ToZipCodeAsync(value);
        }

        public async Task<ZipCodeResult> FindAsync(string value)
        {
            if (ZipCode.TryParse(value, out ZipCode zipCode))
            {
                return await FindAsync(zipCode);
            }
            throw new ZipCodeException();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
