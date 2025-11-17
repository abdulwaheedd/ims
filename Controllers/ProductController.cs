using ExcelDataReader;
using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace IMS.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment environment;
        private readonly IProduct _Repo;

        public ProductController(IProduct repo, ApplicationDbContext context, IHostingEnvironment environment)
        {
            _context = context;
            _Repo = repo;
            this.environment = environment;
        }

        //GET: Product
        public IActionResult Index()
        {
            List<Product> items = _context.Products.ToList();
            return View(items);
        }

        public IActionResult Create()
        {
            Product item = new Product();
            //ViewBag.Currencies = GetCurrencyList();
            return View(item);
        }

        [HttpPost]
        public IActionResult Create(Product item)
        {
            //return Content(item);
            bool bolret = false;
            string errMessage = "";
            try
            {
                bolret = _Repo.Create(item);
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }
            if (bolret == false)
            {
                errMessage = errMessage + " " + _Repo.getErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                //ViewBag.Currencies = GetCurrencyList();
                return View(item);
            }
            else
            {
                TempData["SuccessMessage"] = "" + item.VoucherNo + " Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Details(int id) //Read
        {
            Product item = _Repo.GetItem(id);
            //ViewBag.Currencies = GetCurrencyList();
            return View(item);
        }


        public IActionResult Edit(int id)
        {
            Product item = _Repo.GetItem(id);
            //ViewBag.Currencies = GetCurrencyList();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Product item)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                bolret = _Repo.Edit(item);
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }




            if (bolret == false)
            {
                errMessage = errMessage + " " + _Repo.getErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                //ViewBag.Currencies = GetCurrencyList();
                return View(item);
            }
            else
                return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            Product item = _Repo.GetItem(id);
            return View(item);
        }


        [HttpPost]
        public IActionResult Delete(Product item)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                bolret = _Repo.Delete(item);
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }
            if (bolret == false)
            {
                errMessage = errMessage + " " + _Repo.getErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                //ViewBag.Currencies = GetCurrencyList();
                return View(item);
            }
            else
            {
                TempData["SuccessMessage"] = "" + item.VoucherNo + " Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }


        }
        private List<SelectListItem> GetCurrencyList()
        {
            var lstItems = new List<SelectListItem>();

            List<Currency> items = _context.Currencies.ToList();
            lstItems = items.Select(ut => new SelectListItem()
            {
                Value = ut.Name,
                Text = ut.Name
            }).ToList();

            var defItem = new SelectListItem()
            {
                Value = "",
                Text = "----Select any Currency----"
            };

            lstItems.Insert(0, defItem);

            return lstItems;
        }

    }
}
