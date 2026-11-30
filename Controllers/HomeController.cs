using DashboardsDK.Models;
using DashboardsDK.Service;
using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    public class HomeController : BaseController
    {
        private OrdemProducaoService _service;

        public HomeController()
        {
            _service = new OrdemProducaoService();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Graficos()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            DashboardModel model = new DashboardModel();
            var lista = _service.Listar();
            foreach (var item in lista)
            {
                SelectListItem i = new SelectListItem() { Text = item.Produto, Value = "sim" };
                model.ListaSelect.Add(i);
            }

            model.SetorNome = "Teste";
            return View(model);
        }
    }
}