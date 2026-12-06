using System;

namespace Canducci.Zip.Exceptions
{
    /// <summary>The exception thrown when address search values are invalid.</summary>
    public sealed class AddressCodeException : Exception
    {
        /// <summary>Initializes a new <see cref="AddressCodeException"/> instance.</summary>
        public AddressCodeException() : base("UF length is 2 letters and City and Address length more than 2 letters") { }
    }
}
