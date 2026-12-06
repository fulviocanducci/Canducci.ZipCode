using Canducci.Zip.Models;

namespace Canducci.Zip.Results
{
    /// <summary>Contains the result of a ZIP code search.</summary>
    public sealed class ZipCodeResult
    {
        /// <summary>Gets a value indicating whether a valid address was found.</summary>
        public bool IsValid { get; }
        /// <summary>Gets the address returned by the search.</summary>
        public ZipCodeItem Value { get; }
        internal ZipCodeResult(ZipCodeItem value)
        {
            IsValid = !string.IsNullOrEmpty(value.Zip);
            Value = value;
        }

        /// <summary>Converts the result to its validity value.</summary>
        /// <param name="v">The result to convert.</param>
        public static implicit operator bool(ZipCodeResult v) => v.IsValid;
    }
}
