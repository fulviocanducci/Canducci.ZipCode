using Canducci.Zip.Exceptions;
using Canducci.Zip.Models;
using Canducci.Zip.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Canducci.Zip.MSTest
{
    [TestClass]
    public class UnitTestAddressCodeLoad
    {
        public AddressCodeLoad AddressCodeLoad { get; set; }

        [TestInitialize]
        public void Initial()
        {
            AddressCodeLoad = new AddressCodeLoad();
        }

        [TestMethod]
        public void TestAddressCodeLoadFind()
        {
            AddressCodeResult addressCodeResult = AddressCodeLoad.Find(new AddressCode(ZipCodeUf.SP, "SÃO PAULO", "AVENIDA"));
            AddressCodeItem value = addressCodeResult.Value;
            Assert.IsTrue(addressCodeResult.IsValid);
            Assert.IsNotNull(value);
            Assert.IsInstanceOfType(value.GetType(), typeof(AddressCodeItem).GetType());
            Assert.IsInstanceOfType(value.GetType(), typeof(List<ZipCodeItem>).GetType());
        }

        [TestMethod]
        public async Task TestAddressCodeLoadFindAsync()
        {
            AddressCodeResult addressCodeResult = await AddressCodeLoad.FindAsync(new AddressCode(ZipCodeUf.SP, "SÃO PAULO", "AVENIDA"));
            AddressCodeItem value = addressCodeResult.Value;
            Assert.IsTrue(addressCodeResult.IsValid);
            Assert.IsNotNull(value);
            Assert.IsInstanceOfType(value.GetType(), typeof(AddressCodeItem).GetType());
            Assert.IsInstanceOfType(value.GetType(), typeof(List<ZipCodeItem>).GetType());
        }


        [TestMethod]
        public void TestAddressCodeLoadFindException()
        {
            Assert.ThrowsExactly<AddressCodeException>(
                () => AddressCodeLoad.Find(AddressCode.Parse(ZipCodeUf.SP, "", "")));
        }

        [TestMethod]
        public async Task TestAddressCodeLoadFindAsyncException()
        {
            await Assert.ThrowsExactlyAsync<AddressCodeException>(
                async () => await AddressCodeLoad.FindAsync(AddressCode.Parse(ZipCodeUf.SP, "", "")));
        }

        [TestMethod]
        public void TestAddressCodeLoadFindArgument()
        {
            AddressCodeResult addressCodeResult = AddressCodeLoad.Find(ZipCodeUf.SP, "SÃO PAULO", "AVENIDA");
            AddressCodeItem value = addressCodeResult.Value;
            Assert.IsTrue(addressCodeResult.IsValid);
            Assert.IsNotNull(value);
            Assert.IsInstanceOfType(value.GetType(), typeof(AddressCodeItem).GetType());
            Assert.IsInstanceOfType(value.GetType(), typeof(List<ZipCodeItem>).GetType());
        }

        [TestMethod]
        public async Task TestAddressCodeLoadFindAsyncArgument()
        {
            AddressCodeResult addressCodeResult = await AddressCodeLoad.FindAsync(ZipCodeUf.SP, "SÃO PAULO", "AVENIDA");
            AddressCodeItem value = addressCodeResult.Value;
            Assert.IsTrue(addressCodeResult.IsValid);
            Assert.IsNotNull(value);
            Assert.IsInstanceOfType(value.GetType(), typeof(AddressCodeItem).GetType());
            Assert.IsInstanceOfType(value.GetType(), typeof(List<ZipCodeItem>).GetType());
        }

        [TestMethod]
        public void TestAddressCodeLoadFindArgumentException()
        {
            Assert.ThrowsExactly<AddressCodeException>(() => AddressCodeLoad.Find(ZipCodeUf.SP, "", ""));
        }

        [TestMethod]
        public async Task TestAddressCodeLoadFindAsyncArgumentException()
        {
            await Assert.ThrowsExactlyAsync<AddressCodeException>(
                async () => await AddressCodeLoad.FindAsync(ZipCodeUf.SP, "", ""));
        }
    }
}
