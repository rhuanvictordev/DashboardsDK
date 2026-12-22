using DashboardsDK.Models.Entities;
using Microsoft.Ajax.Utilities;
using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Http.Results;

namespace DashboardsDK.Models
{
    public static class UserManager
    {
        public static Usuario Login(Database db, string username, string password)
        {
            List<Usuario> usuarios = db.Query<Usuario>(Usuario.CreateDataRecord());
            var user = usuarios.FirstOrDefault( x => x.UsuarioId == username && x.Senha == password);
            return user;
        }
    }
}