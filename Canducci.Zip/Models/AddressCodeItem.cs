using Canducci.Zip.Results;
using System.Collections.Generic;

namespace Canducci.Zip.Models
{    
    public class AddressCodeItem : List<ZipCodeItem>
    {
        public static implicit operator AddressCodeItem(AddressCodeResult v) => v.Value;        
    }
}
