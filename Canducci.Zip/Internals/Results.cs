using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System.Threading.Tasks;

namespace Canducci.Zip.Internals
{
    internal static class Results
    {
        internal static ZipCodeResult ToZipCode(string json)
        {
            ZipCodeItem value = Deserialize.ConvertTo<ZipCodeItem>(json);
            return new ZipCodeResult(value);
        }

        internal static ZipCodeResult ToZipCode(ZipCode value)
        {
            string json = Request.GetString(Urls.CreateUrl(value));
            return ToZipCode(json);
        }

        internal static async Task<ZipCodeResult> ToZipCodeAsync(ZipCode value)
        {
            string json = await Request.GetStringAsync(Urls.CreateUrl(value));
            return ToZipCode(json);
        }

        internal static AddressCodeResult ToAddressCode(string json)
        {
            AddressCodeItem values = Deserialize.ConvertTo<AddressCodeItem>(json);
            return new AddressCodeResult(values);
        }

        internal static AddressCodeResult ToAddressCode(AddressCode value)
        {
            string json = Request.GetString(Urls.CreateUrl(value));
            return ToAddressCode(json);
        }

        internal static async Task<AddressCodeResult> ToAddressCodeAsync(AddressCode value)
        {
            string json = await Request.GetStringAsync(Urls.CreateUrl(value));
            return ToAddressCode(json);
        }
    }
}
