using Canducci.Zip.Interfaces;
using System;
using System.Collections.Generic;

namespace Canducci.Zip.Extensions
{
    /// <summary>Provides extension helpers for ZIP code loaders.</summary>
    public static class ZipExtension
    {
        /// <summary>Returns all supported state abbreviations for an address loader.</summary>
        /// <param name="load">The address loader.</param>
        /// <returns>A dictionary containing supported state abbreviations.</returns>
        public static IDictionary<string, string> UFToList(this IAddressCodeLoad load)
        {
            if (load is null)
            {
                throw new ArgumentNullException(nameof(load));
            }
            return ZipCodeUfExtension.DicUfs;
        }

        /// <summary>Returns all supported state abbreviations for a ZIP code loader.</summary>
        /// <param name="load">The ZIP code loader.</param>
        /// <returns>A dictionary containing supported state abbreviations.</returns>
        public static IDictionary<string, string> UFToList(this IZipCodeLoad load)
        {
            if (load is null)
            {
                throw new ArgumentNullException(nameof(load));
            }
            return ZipCodeUfExtension.DicUfs;
        }
    }
}
