using Canducci.Zip.Exceptions;
using Canducci.Zip.Internals;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Canducci.Zip.MSTest")]
namespace Canducci.Zip.Models
{
    /// <summary>Represents a validated Brazilian address used for ZIP code searches.</summary>
    public sealed class AddressCode
    {
        /// <summary>Gets the state abbreviation.</summary>
        public ZipCodeUf Uf { get; private set; }
        /// <summary>Gets the city name.</summary>
        public string City { get; private set; }
        /// <summary>Gets the address text.</summary>
        public string Address { get; private set; }

        internal AddressCode(ZipCodeUf uf, string city, string address)
        {
            Uf = uf;
            City = city;
            Address = address;
        }

        /// <summary>Parses an address using a state abbreviation string.</summary>
        /// <param name="uf">The state abbreviation.</param>
        /// <param name="city">The city name.</param>
        /// <param name="address">The street or address text.</param>
        /// <returns>The parsed address.</returns>
        public static AddressCode Parse(string uf, string city, string address)
        {
            return Parse(Utils.ParseZipCodeUf(uf), city, address);
        }

        /// <summary>Parses and validates an address.</summary>
        /// <param name="uf">The Brazilian state.</param>
        /// <param name="city">The city name.</param>
        /// <param name="address">The street or address text.</param>
        /// <returns>The parsed address.</returns>
        /// <exception cref="AddressCodeException">Thrown when the address values are invalid.</exception>
        public static AddressCode Parse(ZipCodeUf uf, string city, string address)
        {
            if (Utils.IsAddressValid(uf.ToString(), city, address))
            {
                return new AddressCode(uf, city, address);
            }
            throw new AddressCodeException();
        }

        /// <summary>Attempts to parse an address using a state abbreviation string.</summary>
        public static bool TryParse(string uf, string city, string address, out AddressCode addressCode)
        {
            return TryParse(Utils.ParseZipCodeUf(uf), city, address, out addressCode);
        }

        /// <summary>Attempts to parse and validate an address.</summary>
        /// <param name="uf">The Brazilian state.</param>
        /// <param name="city">The city name.</param>
        /// <param name="address">The street or address text.</param>
        /// <param name="addressCode">When successful, the parsed address; otherwise, <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when the address is valid; otherwise, <see langword="false"/>.</returns>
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
