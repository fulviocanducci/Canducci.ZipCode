using System;
using System.Collections;
using System.Collections.Generic;

namespace Canducci.Zip.Extensions
{
    /// <summary>Provides helper operations for Brazilian state values.</summary>
    public static class ZipCodeUfExtension
    {
        internal static readonly IDictionary<string, string> DicUfs = new Dictionary<string, string>();

        /// <summary>Returns all supported state abbreviations.</summary>
        /// <returns>A dictionary containing supported state abbreviations.</returns>
        public static IDictionary<string, string> ToList()
        {
            return DicUfs;
        }

        static ZipCodeUfExtension()
        {
            Array items = Enum.GetValues(typeof(ZipCodeUf));
            IEnumerator list = items.GetEnumerator();
            while (list.MoveNext())
            {
                string item = list.Current.ToString();
                DicUfs.Add(item, item);
            }
        }
    }
}
