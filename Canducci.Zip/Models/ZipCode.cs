using Canducci.Zip.Exceptions;
using Canducci.Zip.Internals;

namespace Canducci.Zip.Models
{
    /// <summary>Represents a validated Brazilian ZIP code.</summary>
    public sealed class ZipCode
    {
        /// <summary>Gets the normalized ZIP code value.</summary>
        public string Value { get; private set; }

        internal ZipCode(string value)
        {
            Value = value;
        }

        /// <summary>Parses and validates a ZIP code string.</summary>
        /// <param name="value">The ZIP code to parse.</param>
        /// <returns>The parsed ZIP code.</returns>
        /// <exception cref="ZipCodeException">Thrown when <paramref name="value"/> is invalid.</exception>
        public static ZipCode Parse(string value)
        {
            if (Utils.IsZipValid(ref value))
            {
                return new ZipCode(value);
            }
            throw new ZipCodeException();
        }

        /// <summary>Attempts to parse a ZIP code string.</summary>
        /// <param name="value">The ZIP code to parse.</param>
        /// <param name="zipCode">When successful, the parsed ZIP code; otherwise, <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when the value is valid; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string value, out ZipCode zipCode)
        {
            if (Utils.IsZipValid(ref value))
            {
                zipCode = new ZipCode(value);
                return true;
            }
            zipCode = null;
            return false;
        }

        /// <summary>Converts a ZIP code to its string value.</summary>
        /// <param name="zipCode">The ZIP code to convert.</param>
        public static implicit operator string(ZipCode zipCode) => zipCode.Value;
        /// <summary>Parses a string and converts it to a ZIP code.</summary>
        /// <param name="value">The ZIP code to convert.</param>
        public static implicit operator ZipCode(string value) => Parse(value);
    }
}
