using Canducci.Zip.Models;

namespace Canducci.Zip.Results
{
   /// <summary>Contains the result of an address search.</summary>
   public sealed class AddressCodeResult
   {
      /// <summary>Gets a value indicating whether ZIP codes were found.</summary>
      public bool IsValid { get; }
      /// <summary>Gets the ZIP codes returned by the search.</summary>
      public AddressCodeItem Value { get; }
      
      internal AddressCodeResult(AddressCodeItem value)
      {
         Value = value;
         IsValid = value?.Count > 0;
      }

      /// <summary>Converts the result to its validity value.</summary>
      /// <param name="v">The result to convert.</param>
      public static implicit operator bool(AddressCodeResult v) => v.IsValid;
   }
}
