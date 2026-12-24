using DashboardsDK.DTOs;
using DashboardsDK.Models;
using DashboardsDK.Models.ViewModels;
using DashboardsDK.Service;
using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            HomeModel model = new HomeModel();
            model.Header.DtInicio = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-01");
            model.Header.DtFim = DateTime.Now.ToString("yyyy-MM-dd");
            return View(model);
        }


        [HttpPost]
        public JsonResult RefreshData(HomeModel model)
        {
            try
            {
                DateTime dtInicio = DateTime.Parse(model.Header.DtInicio);
                DateTime dtFim = DateTime.Parse(model.Header.DtFim);
                var lista = OrdemProducao.QueryBySection(Database, dtInicio, dtFim, model.Header.Secao);

                model.Body = new HomeModelBody() { Ordens = lista };
                return Json(new ApiResponse { Success = true, Result = model });
            }
            catch (Exception ex)
            {
                // Registrar ex no log.
                return Json(new ApiResponse { Success = false, ErrorMessage = "Erro ao consultar os dados." });
            }
        }

    }
}