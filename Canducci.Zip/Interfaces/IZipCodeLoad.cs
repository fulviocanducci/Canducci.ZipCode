using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System;
using System.Threading.Tasks;
namespace Canducci.Zip.Interfaces
{
    /// <summary>Defines operations for searching addresses by ZIP code.</summary>
    public interface IZipCodeLoad : IDisposable
    {
        /// <summary>Asynchronously searches for an address using a parsed ZIP code.</summary>
        /// <param name="value">The parsed ZIP code.</param>
        /// <returns>A task that represents the asynchronous search.</returns>
        Task<ZipCodeResult> FindAsync(ZipCode value);
        /// <summary>Asynchronously searches for an address using a ZIP code string.</summary>
        /// <param name="value">The ZIP code in a supported format.</param>
        /// <returns>A task that represents the asynchronous search.</returns>
        /// <exception cref="Exceptions.ZipCodeException">Thrown when <paramref name="value"/> is invalid.</exception>
        Task<ZipCodeResult> FindAsync(string value);
    }
}