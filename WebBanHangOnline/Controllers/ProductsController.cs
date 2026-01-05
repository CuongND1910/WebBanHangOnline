using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHangOnline.Models;

namespace WebBanHangOnline.Controllers
{
    public class ProductsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Products
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Partial_ProductByCate()
        {
            var items = db.Products.Where(x => x.IsHome && x.IsActive).ToList();
            return PartialView("Partial_ProductByCate", items);
        }

        public ActionResult Partial_ProductSales()
        {
            var items = db.Products.Where(x => x.IsSale && x.IsActive).ToList();
            return PartialView("Partial_ProductSales", items);
        }
    }
}