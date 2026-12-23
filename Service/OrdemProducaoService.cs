using DashboardsDK.Models;
using Roca.Data;
using System;
using System.Collections.Generic;
using System.Configuration;


namespace DashboardsDK.Service
{
    public class OrdemProducaoService
    {
        private Database _database;
        
        public OrdemProducaoService()
        {
            this._database = new Database();
        }

        public List<OrdemProducao> Listar()
        {
            DataRecord record = OrdemProducao.CreateDataRecord();
            var lista = _database.Query<OrdemProducao>(record);
            return lista;
        }
    }
}