using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Models
{
    public class DashboardModel
    {
        public string Secao { get; set; }
        public DateTime DataInicial { get; set; }
        public DateTime DataFinal { get; set; }
        
        public int OrdensAberto { get; set; }
        public int OrdensConcluidas { get; set; }
        public int QtdRefugo { get; set; }
    }
}