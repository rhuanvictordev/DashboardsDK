using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        public ActionResult Login()
        { 
            return View();
        }

        /*[HttpPost]
        //[AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public ActionResult Login(string usuario, string senha)
        {
            // Usuário fictício para testar a autenticação
            if (usuario != "admin" || senha != "123456")
            {
                ViewBag.Erro = "Usuário ou senha inválidos.";
                return View();
            }

            var identidade = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, usuario) }, "ApplicationCookie" );
            HttpContext.GetOwinContext().Authentication.SignIn(identidade);
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext()
                .Authentication
                .SignOut("ApplicationCookie");

            return RedirectToAction("Login");
        }*/
    }
}