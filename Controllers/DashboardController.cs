using DashboardsDK.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    [Authorize]
    public class DashboardController : BaseController
    {
        public ActionResult Index()
        {
            DashboardModel model = new DashboardModel();
            model.Secoes = new List<SelectListItem>() 
            {
                new SelectListItem(){ Text = "Fundição", Value = "10" },
                new SelectListItem(){ Text = "Usinagem", Value = "20" },
                new SelectListItem(){ Text = "Dobra", Value = "30" },
                new SelectListItem(){ Text = "Polimento", Value = "40" },
                new SelectListItem(){ Text = "Galvânica", Value = "50" },
                new SelectListItem(){ Text = "High Coat", Value = "90" },
                new SelectListItem(){ Text = "Montagem", Value = "60" },

            };
            model.OrdensAberto = 124;
            return View(model);
        }

        public ActionResult Graficos() 
        {
            return View();
        }

    }
}