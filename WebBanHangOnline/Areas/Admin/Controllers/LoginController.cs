using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebBanHangOnline.Models;

namespace WebBanHangOnline.Areas.Admin.Controllers
{
    public class LoginController : Controller
    {
        // GET: Admin/Login
        public ActionResult Index()
        {
            return View();
        }

        //POST: /account/login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(AccountLoginModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("index", viewModel);
                }
                string encryptedPwd = viewModel.Password;
                var userPassword = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["Password"]);
                var userName = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["UserName"]);
                if (encryptedPwd.Equals(userPassword) && viewModel.UserName.Equals(userName))
                {
                    var roles = new string[] { "SuperAdmin", "Admin" };
                    var jwtSecurityToken = Authentication.GenerateJwtToken(userName, roles.ToList());
                    Session["LoginedIn"] = userName;
                    var validUserName = Authentication.ValidateToken(jwtSecurityToken);
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Invalid username or password");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Invalid username or password");
            }

            return View("Index", viewModel);
        }
    }
}