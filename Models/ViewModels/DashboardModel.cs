using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Models
{
    public class DashboardModel
    {
        public List<SelectListItem> Secoes { get; set; }
        public int OrdensAberto { get; set; }
        public int OrdensConcluidas { get; set; }
        public int QtdRefugo { get; set; }

        public int Anterior_SemiBoas { get; set; }
        public int Anterior_Refugo { get; set; }
    }
}