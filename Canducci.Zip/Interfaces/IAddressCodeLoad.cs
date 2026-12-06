using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;

namespace Canducci.Zip.Interfaces
{
    /// <summary>Defines operations for searching ZIP codes by address.</summary>
    public interface IAddressCodeLoad: IDisposable
    {
        /// <summary>Searches for ZIP codes using a parsed address.</summary>
        /// <param name="value">The parsed address.</param>
        /// <returns>The address search result.</returns>
        AddressCodeResult Find(AddressCode value);
        /// <summary>Searches for ZIP codes using a state, city, and address.</summary>
        /// <param name="uf">The Brazilian state abbreviation.</param>
        /// <param name="city">The city name.</param>
        /// <param name="address">The street or address text.</param>
        /// <returns>The address search result.</returns>
        AddressCodeResult Find(ZipCodeUf uf, string city, string address);
        /// <summary>Asynchronously searches for ZIP codes using a parsed address.</summary>
        /// <param name="value">The parsed address.</param>
        /// <returns>A task that represents the asynchronous search.</returns>
        Task<AddressCodeResult> FindAsync(AddressCode value);
        /// <summary>Asynchronously searches for ZIP codes using a state, city, and address.</summary>
        /// <param name="uf">The Brazilian state abbreviation.</param>
        /// <param name="city">The city name.</param>
        /// <param name="address">The street or address text.</param>
        /// <returns>A task that represents the asynchronous search.</returns>
        Task<AddressCodeResult> FindAsync(ZipCodeUf uf, string city, string address);
    }
}