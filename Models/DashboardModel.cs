using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Models
{
    public class DashboardModel
    {
        public List<SelectListItem> ListaSelect = new List<SelectListItem>();
        public string SetorNome { get; set; }
        public int OpsAbertas { get; set; }
        public int QtdRefugo { get; set; }
        public double OEE { get; set; }
        public string Obs { get; set; }
        public DateTime DtInicio { get; set; }
        public DateTime DtFim { get; set; }

    }
}