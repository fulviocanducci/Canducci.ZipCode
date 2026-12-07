using Canducci.Zip.Models;
using Canducci.Zip.Results;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Canducci.Zip.Internals
{
    internal static class Deserialize
    {
        internal static T ConvertTo<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json);
        }

        internal static ZipCodeResult ToZipCodeResult(string json)
        {
            ZipCodeItem value = ConvertTo<ZipCodeItem>(json);
            return new ZipCodeResult(value);
        }

        internal static AddressCodeResult ToAddressCodeResult(string json)
        {
            AddressCodeItem values = ConvertTo<AddressCodeItem>(json);
            return new AddressCodeResult(values);
        }

        internal static async Task<ZipCodeResult> ToZipCodeAsync(this HttpResponseMessage message)
        {
            return ToZipCodeResult(await message.Content.ReadAsStringAsync());
        }

        internal static async Task<AddressCodeResult> ToAddressCodeAsync(this HttpResponseMessage message)
        {
            return ToAddressCodeResult(await message.Content.ReadAsStringAsync());
        }
    }
}
