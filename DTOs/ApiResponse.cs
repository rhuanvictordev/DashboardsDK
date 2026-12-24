using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DashboardsDK.DTOs
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public object Result { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}