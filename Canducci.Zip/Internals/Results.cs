using System.Threading.Tasks;

namespace Canducci.Zip.Internals
{
    internal static class Results
    {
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
