using Canducci.Zip.Extensions;
using Canducci.Zip.Interfaces;
using Canducci.Zip.Models;
using Canducci.Zip.Mvc;
using Canducci.Zip.Results;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAppTest.Models;

namespace WebAppTest.Controllers
{
    public class TestController : Controller
    {
        public IZipCodeLoad ZipCodeLoad { get; }
        public IAddressCodeLoad AddressCodeLoad { get; }

        public TestController(IZipCodeLoad zipCodeLoad, IAddressCodeLoad addressCodeLoad)
        {
            ZipCodeLoad = zipCodeLoad;
            AddressCodeLoad = addressCodeLoad;
        }

        public IActionResult Index()
        {
            ViewBag.Ufs = ZipCodeUfExtension.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index([FromBody] ZipCodeData data)
        {
            if (ModelState.IsValid)
            {
                if (ZipCode.TryParse(data.Value, out ZipCode zipCode))
                {
                    ZipCodeResult zipCodeResult = await ZipCodeLoad.FindAsync(zipCode);
                    return Json(zipCodeResult);
                }
            }
            return Json(new { IsValid = false });
        }

        [HttpPost]
        public async Task<IActionResult> Address([FromBody] AddressCodeData data)
        {
            try
            {
                if (AddressCode.TryParse(data.Uf, data.City, data.Address, out AddressCode addressCode))
                {
                    AddressCodeResult addressCodeResult = await AddressCodeLoad.FindAsync(addressCode);
                    return Json(addressCodeResult);
                }
                return Json(new { IsValid = false });
            }
            catch (System.Exception ex)
            {
                return Json(new { IsValid = false });
            }
        }

    }
}