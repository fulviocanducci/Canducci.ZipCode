using Canducci.Zip.Results;
using System.Collections.Generic;

namespace Canducci.Zip.Models
{    
    /// <summary>Contains the list of ZIP codes returned by an address search.</summary>
    public class AddressCodeItem : List<ZipCodeItem>
    {
        /// <summary>Converts an address result to its address item collection.</summary>
        /// <param name="v">The address result to convert.</param>
        public static implicit operator AddressCodeItem(AddressCodeResult v) => v.Value;
    }
}
