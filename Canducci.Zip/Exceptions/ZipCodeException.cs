using System;

namespace Canducci.Zip.Exceptions
{
    /// <summary>The exception thrown when a ZIP code has an invalid format.</summary>
    public class ZipCodeException : Exception
    {
        /// <summary>Initializes a new <see cref="ZipCodeException"/> instance.</summary>
        public ZipCodeException() : base("Zip Code Format Invalid", new FormatException()) { }
    }
}
