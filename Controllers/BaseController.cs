using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardsDK.Controllers
{
    public class BaseController : Controller
    {
        public static Database Database = new Database();
    }
}