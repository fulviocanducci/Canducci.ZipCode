using Canducci.Zip.Exceptions;
using Canducci.Zip.Internals;

namespace Canducci.Zip.Models
{
    public sealed class AddressCode
    {
        public ZipCodeUf Uf { get; private set; }
        public string City { get; private set; }
        public string Address { get; private set; }

        internal AddressCode(ZipCodeUf uf, string city, string address)
        {
            Uf = uf;
            City = city;
            Address = address;
        }

        public static AddressCode Parse(string uf, string city, string address)
        {
            return Parse(Utils.ParseZipCodeUf(uf), city, address);
        }

        public static AddressCode Parse(ZipCodeUf uf, string city, string address)
        {
            if (Utils.IsAddressValid(uf.ToString(), city, address))
            {
                return new AddressCode(uf, city, address);
            }
            throw new AddressCodeException();
        }

        public static bool TryParse(string uf, string city, string address, out AddressCode addressCode)
        {
            return TryParse(Utils.ParseZipCodeUf(uf), city, address, out addressCode);
        }

        public static bool TryParse(ZipCodeUf uf, string city, string address, out AddressCode addressCode)
        {
            if (Utils.IsAddressValid(uf.ToString(), city, address))
            {
                addressCode = new AddressCode(uf, city, address);
                return true;
            }
            addressCode = null;
            return false;
        }
    }
}
