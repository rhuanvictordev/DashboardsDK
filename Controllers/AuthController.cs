

using DashboardsDK.DTOs;
using DashboardsDK.Models;
using DashboardsDK.Models.Auth;
using DashboardsDK.Models.Entities;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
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
        public JsonResult Login(LoginModel model)
        {
            try
            {
                Usuario user = UserManager.Login(Database, model.Username, model.Password);

                if (user == null)
                {
                    return Json(new ApiResponse()
                    {
                        Success = false, ErrorMessage = "Usuário e/ou senha inválidos.", Result = null
                    });
                }

                List<Claim> claims = new List<Claim>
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

                return Json(new ApiResponse()
                {
                    Success = true, ErrorMessage = null, Result = Url.Action("Index", "Home")
                });
            }
            catch (Exception ex)
            {
                return Json(new ApiResponse()
                {
                    Success = false, ErrorMessage = ex.Message
                });
            }
        }


        [HttpPost]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut("ApplicationCookie");
            return RedirectToAction("Login");
        }

    }
}