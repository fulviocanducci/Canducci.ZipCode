using Canducci.Zip.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Canducci.Zip.Extensions
{
    public static class CanducciZipExtensions
    {
        private static readonly IDictionary<string, string> dic = new Dictionary<string, string>();

        static CanducciZipExtensions()
        {
            Array items = Enum.GetValues(typeof(ZipCodeUf));
            IEnumerator list = items.GetEnumerator();
            while (list.MoveNext())
            {
                string item = list.Current.ToString();
                dic.Add(item, item);
            }
        }

        public static IDictionary<string, string> UFToList(this IAddressCodeLoad load)
        {
            if (load is null)
            {
                throw new ArgumentNullException(nameof(load));
            }

            return dic;
        }

        public static IDictionary<string, string> UFToList(this IZipCodeLoad load)
        {
            if (load is null)
            {
                throw new ArgumentNullException(nameof(load));
            }

            return dic;
        }
    }
}
