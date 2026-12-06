using Canducci.Zip.Interfaces;
using System;
using System.Collections.Generic;

namespace Canducci.Zip.Extensions
{
    public static class ZipExtension
    {
        public static IDictionary<string, string> UFToList(this IAddressCodeLoad load)
        {
            if (load is null)
            {
                throw new ArgumentNullException(nameof(load));
            }
            return ZipCodeUfExtension.DicUfs;
        }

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
