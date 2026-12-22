using DashboardsDK.Models;
using DashboardsDK.Models.Auth;
using DashboardsDK.Models.Entities;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    public class AuthController : BaseController
    {
        public ActionResult Login()
        { 
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginModel model) 
        {
            Usuario user = UserManager.Login(Database, model.Username, model.Password);

            if (user == null)
                return View(nameof(Login));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nome.Split(' ')[0] + " " + user.Nome.Split(' ')[1]),
                new Claim("GrupoID", user.GrupoId)
            };

            var identity = new ClaimsIdentity(claims, "ApplicationCookie");

            HttpContext.GetOwinContext().Authentication.SignIn(
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                },
                identity
            );

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut("ApplicationCookie");
            return RedirectToAction("Login");
        }

    }
}