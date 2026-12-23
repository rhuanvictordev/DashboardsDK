using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Models.ViewModels
{
    public class HomeModel
    {
        public HomeModel()
        {
            Header = new HomeModelHeader();
            Body = new HomeModelBody();
        }

        public HomeModelHeader Header { get; set; }
        public HomeModelBody Body { get; set; }
    }

    public class HomeModelHeader
    {
        public List<SelectListItem> Secoes { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem { Text = "Todos", Value = "00" },
            new SelectListItem { Text = "Serra", Value = "71" },
            new SelectListItem { Text = "Usinagem", Value = "72" },
            new SelectListItem { Text = "Dobra", Value = "73" },
            new SelectListItem { Text = "Solda", Value = "76" },
            new SelectListItem { Text = "Polimento", Value = "77" },
            new SelectListItem { Text = "Galvânica", Value = "75" },
            new SelectListItem { Text = "High Coat", Value = "79" }
        };
        public string Secao { get; set; }
        public string DtInicio { get; set; }
        public string DtFim { get; set; }
    }

    public class HomeModelBody
    {
        public List<OrdemProducao> Ordens { get; set; }
    }
}