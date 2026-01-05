using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHangOnline.Models;
using WebBanHangOnline.Models.EF;

namespace WebBanHangOnline.Areas.Admin.Controllers
{
    public class ProductImageController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        // GET: Admin/ProductImage
        public ActionResult Index(int id)
        {
            ViewBag.productId = id;
            var items = db.ProductImages.Where(x => x.ProductId == id).ToList();
            return View(items);
        }


        [HttpPost]
        public ActionResult AddImage(int productid, string url)
        {
            db.ProductImages.Add(new ProductImage()
            {
                ProductId = productid,
                Image = url,
                IsDefault = false
            });
            db.SaveChanges();
            return Json(new { Success = true });
        }


        [HttpPost]                
        public ActionResult Delete(int id)
        {
            var model = db.ProductImages.Find(id);
            db.ProductImages.Remove(model);
            db.SaveChanges();
            return Json(new { success = true });
        }
    }
}