using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace DashboardsDK.Models.Entities
{
    public class Usuario : DataAccess, IDataExchange
    {
        private const int FIELD_USUARIO_ID = 0;
        private const int FIELD_NOME = 1;
        private const int FIELD_GRUPO_ID = 2;
        private const int FIELD_SENHA = 3;
        private const int FIELD_TRABALHO = 4;
        private const int FIELD_TURNO = 5;
        private const int FIELD_COUNT = 6;

        public string UsuarioId { get; set; }
        public string Nome { get; set; }
        public string GrupoId { get; set; }
        public string Senha { get; set; }
        public string Trabalho { get; set; }
        public string Turno { get; set; }
        public List<Claim> Claims { get; set; }


        public object[] ExchangeValues
        {
            get 
            {
                object[] values = new object[FIELD_COUNT];
                values[FIELD_USUARIO_ID] = UsuarioId;
                values[FIELD_GRUPO_ID]= GrupoId;
                values[FIELD_NOME] = Nome;
                values[FIELD_SENHA] = Senha;
                values[FIELD_TRABALHO] = Trabalho;
                values[FIELD_TURNO] = Turno;
                return values;
            }
            set 
            {
                object[] values = value;
                this.UsuarioId = values[FIELD_USUARIO_ID] != null ? values[FIELD_USUARIO_ID].ToString() : "";
                this.GrupoId = values[FIELD_GRUPO_ID] != null ? values[FIELD_GRUPO_ID].ToString() : "";
                this.Nome = values[FIELD_NOME] != null ? values[FIELD_NOME].ToString() : "";
                this.Senha = values[FIELD_SENHA] != null ? values[FIELD_SENHA].ToString() : "";
                this.Trabalho = values[FIELD_TRABALHO] != null ? values[FIELD_TRABALHO].ToString() : "";
                this.Turno = values[FIELD_TURNO] != null ? values[FIELD_TURNO].ToString() : "";
            }
        }

        public static DataRecord CreateDataRecord() 
        {
            return new DataRecord("SYS_USUARIO", new DataField[]
            {
                new DataField(FIELD_USUARIO_ID, true, "USUARIO_ID"),
                new DataField(FIELD_NOME, true, "NOME"),
                new DataField(FIELD_GRUPO_ID, true, "GRUPO_ID"),
                new DataField(FIELD_SENHA, true, "SENHA"),
                new DataField(FIELD_TRABALHO, true, "TRABALHO"),
                new DataField(FIELD_TURNO, true, "TURNO")
            });
        }
    }
}