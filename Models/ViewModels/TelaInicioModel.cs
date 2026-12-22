using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DashboardsDK.Models
{
    public class TelaInicioModel
    {
        public string SetorNome { get; set; }
        public double QtdOrdens { get; set; }
        public double QtdOrdensConcluidas { get; set; }
        public double QtdOrdensAberto { get; set; }
        public string Obs { get; set; }
    }
}