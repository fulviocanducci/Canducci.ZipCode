using Canducci.Zip.Exceptions;
using Canducci.Zip.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Canducci.Zip.MSTest
{
    [TestClass]
    public class UnitTestZipCode
    {
        [TestMethod]
        public void TestZipCodeParse()
        {
            ZipCode zipCode = ZipCode.Parse("19206082");
            Assert.IsInstanceOfType(zipCode.GetType(), typeof(ZipCode).GetType());
            Assert.AreEqual("19206082", zipCode.Value);
        }

        [TestMethod]
        public void TestZipCodeTryParse()
        {
            if (ZipCode.TryParse("19206082", out ZipCode zipCode))
            {
                Assert.IsInstanceOfType(zipCode.GetType(), typeof(ZipCode).GetType());
                Assert.AreEqual("19206082", zipCode.Value);
            }
        }

        [TestMethod]
        public void TestZipCodeParseException()
        {
            Assert.ThrowsExactly<ZipCodeException>(() => ZipCode.Parse(""));
        }

        [TestMethod]
        public void TestZipCodeTryParseNoParse()
        {
            bool result = ZipCode.TryParse("", out ZipCode zipCode);
            Assert.IsNull(zipCode);
            Assert.IsFalse(result);
        }
    }
}
