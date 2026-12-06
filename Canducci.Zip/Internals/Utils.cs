using System.Text.RegularExpressions;

namespace Canducci.Zip.Internals
{
    internal static class Utils
    {
        internal static Regex RegexZip = new Regex(@"^\d{8}$");
        internal static string OnlyNumber(string value)
        {
            return Regex.Replace(value, @"\D", "");
        }

        internal static bool IsZipMatch(string value)
        {
            return RegexZip.IsMatch(value);
        }

        internal static bool IsZipValid(ref string value)
        {
            if (value.Length == 8 || value.Length == 9 || value.Length == 10)
            {
                value = OnlyNumber(value);
                return IsZipMatch(value);
            }
            return false;
        }
    }
}
