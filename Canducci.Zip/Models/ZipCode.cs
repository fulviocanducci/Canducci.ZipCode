using Canducci.Zip.Exceptions;
using Canducci.Zip.Internals;

namespace Canducci.Zip.Models
{
    public sealed class ZipCode
    {
        public string Value { get; private set; }

        internal ZipCode(string value)
        {
            Value = value;
        }

        public static ZipCode Parse(string value)
        {
            if (Utils.IsZipValid(ref value))
            {
                return new ZipCode(value);
            }
            throw new ZipCodeException();
        }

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

        public static implicit operator string(ZipCode zipCode) => zipCode.Value;
        public static implicit operator ZipCode(string value) => Parse(value);
    }
}
