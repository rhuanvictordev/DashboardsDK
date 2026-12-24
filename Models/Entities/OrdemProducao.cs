using Roca.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DashboardsDK.Models
{
    public class OrdemProducao : DataAccess, IDataExchange
    {
        private const int FIELD_NR_ORDEM = 0;
        private const int FIELD_LN_PROD = 1;
        private const int FIELD_PRODUTO = 2;
        private const int FIELD_DATA_CRIACAO = 3;
        private const int FIELD_USUARIO = 4;
        private const int FIELD_INICIO_PLANEJADO = 5;
        private const int FIELD_FIM_PLANEJADO = 6;
        private const int FIELD_INICIO_REALIZADO = 7;
        private const int FIELD_FIM_REALIZADO = 8;
        private const int FIELD_QUANTIDADE = 9;
        private const int FIELD_LIBERADA = 10;
        private const int FIELD_BLOQUEADA = 11;
        private const int FIELD_QTD_PRODUZIDA = 12;
        private const int FIELD_QTD_DEFEITO = 13;
        private const int FIELD_VERSAO = 14;
        private const int FIELD_SEQUENCIA_SETUP = 15;
        private const int FIELD_BANCA = 16;
        private const int FIELD_DATA_LIBERACAO = 17;
        private const int FIELD_QTD_CANCELADA = 18;
        private const int FIELD_NR_ABASTECIMENTO = 19;
        private const int FIELD_LISTA_TECNICA = 20;
        private const int FIELD_CENTRO = 21;
        private const int FIELD_MANUAL = 22;
        private const int FIELD_DEPOSITO = 23;
        private const int FIELD_BANCA_PESSOA = 24;
        private const int FIELD_USUARIO_LIBERACAO = 25;
        private const int FIELD_COUNT = 26;

        private string nrOrdem;
        public string NrOrdem
        {
            get { return nrOrdem; }
            set { nrOrdem = value; }
        }

        private string lnProd;
        public string LnProd
        {
            get { return lnProd; }
            set { lnProd = value; }
        }

        private string produto;
        public string Produto
        {
            get { return produto; }
            set { produto = value; }
        }

        private DateTime dataCriacao;
        public DateTime DataCriacao
        {
            get { return dataCriacao; }
            set { dataCriacao = value; }
        }

        private string usuario;
        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; }
        }

        private DateTime inicioPlanejado;
        public DateTime InicioPlanejado
        {
            get { return inicioPlanejado; }
            set { inicioPlanejado = value; }
        }

        private DateTime fimPlanejado;
        public DateTime FimPlanejado
        {
            get { return fimPlanejado; }
            set { fimPlanejado = value; }
        }

        private DateTime inicioRealizado;
        public DateTime InicioRealizado
        {
            get { return inicioRealizado; }
            set { inicioRealizado = value; }
        }

        private DateTime fimRealizado;
        public DateTime FimRealizado
        {
            get { return fimRealizado; }
            set { fimRealizado = value; }
        }

        private int quantidade;
        public int Quantidade
        {
            get { return quantidade; }
            set { quantidade = value; }
        }

        private string liberada;
        public string Liberada
        {
            get { return liberada; }
            set { liberada = value; }
        }

        private string bloqueada;
        public string Bloqueada
        {
            get { return bloqueada; }
            set { bloqueada = value; }
        }

        private int qtdProduzida;
        public int QtdProduzida
        {
            get { return qtdProduzida; }
            set { qtdProduzida = value; }
        }

        private int qtdDefeito;
        public int QtdDefeito
        {
            get { return qtdDefeito; }
            set { qtdDefeito = value; }
        }

        private string versao;
        public string Versao
        {
            get { return versao; }
            set { versao = value; }
        }

        private string sequenciaSetup;
        public string SequenciaSetup
        {
            get { return sequenciaSetup; }
            set { sequenciaSetup = value; }
        }

        private string banca;
        public string Banca
        {
            get { return banca; }
            set { banca = value; }
        }

        private DateTime dataLiberacao;
        public DateTime DataLiberacao
        {
            get { return dataLiberacao; }
            set { dataLiberacao = value; }
        }

        private int qtdCancelada;
        public int QtdCancelada
        {
            get { return qtdCancelada; }
            set { qtdCancelada = value; }
        }

        private string nrAbastecimento;
        public string NrAbastecimento
        {
            get { return nrAbastecimento; }
            set { nrAbastecimento = value; }
        }

        private string listaTecnica;
        public string ListaTecnica
        {
            get { return listaTecnica; }
            set { listaTecnica = value; }
        }

        private string centro;
        public string Centro
        {
            get { return centro; }
            set { centro = value; }
        }

        private string manual;
        public string Manual
        {
            get { return manual; }
            set { manual = value; }
        }

        private string deposito;
        public string Deposito
        {
            get { return deposito; }
            set { deposito = value; }
        }

        private string bancaPessoa;
        public string BancaPessoa
        {
            get { return bancaPessoa; }
            set { bancaPessoa = value; }
        }

        private string usuarioLiberacao;
        public string UsuarioLiberacao
        {
            get { return usuarioLiberacao; }
            set { usuarioLiberacao = value; }
        }

        public object[] ExchangeValues 
        {
            get
            {
                object[] values = new object[FIELD_COUNT];
                values[FIELD_NR_ORDEM] = this.nrOrdem;
                values[FIELD_LN_PROD] = this.lnProd;
                values[FIELD_PRODUTO] = this.produto;
                values[FIELD_DATA_CRIACAO] = this.dataCriacao;
                values[FIELD_USUARIO] = this.usuario;
                values[FIELD_INICIO_PLANEJADO] = this.inicioPlanejado;
                values[FIELD_FIM_PLANEJADO] = this.fimPlanejado;
                values[FIELD_INICIO_REALIZADO] = this.inicioRealizado;
                values[FIELD_FIM_REALIZADO] = this.fimRealizado;
                values[FIELD_QUANTIDADE] = this.quantidade;
                values[FIELD_LIBERADA] = this.liberada;
                values[FIELD_BLOQUEADA] = this.bloqueada;
                values[FIELD_QTD_PRODUZIDA] = this.qtdProduzida;
                values[FIELD_QTD_DEFEITO] = this.qtdDefeito;
                values[FIELD_VERSAO] = this.versao;
                values[FIELD_SEQUENCIA_SETUP] = this.sequenciaSetup;
                values[FIELD_BANCA] = this.banca;
                values[FIELD_DATA_LIBERACAO] = this.dataLiberacao;
                values[FIELD_QTD_CANCELADA] = this.qtdCancelada;
                values[FIELD_NR_ABASTECIMENTO] = this.nrAbastecimento;
                values[FIELD_LISTA_TECNICA] = this.listaTecnica;
                values[FIELD_CENTRO] = this.centro;
                values[FIELD_MANUAL] = this.manual;
                values[FIELD_DEPOSITO] = this.deposito;
                values[FIELD_BANCA_PESSOA] = this.bancaPessoa;
                values[FIELD_USUARIO_LIBERACAO] = this.usuarioLiberacao;
                return values;
            }
            set
            {
                object[] values = value;
                this.nrOrdem = values[FIELD_NR_ORDEM]?.ToString();
                this.lnProd = values[FIELD_LN_PROD]?.ToString();
                this.produto = values[FIELD_PRODUTO]?.ToString();
                this.dataCriacao = values[FIELD_DATA_CRIACAO] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(values[FIELD_DATA_CRIACAO]); 
                this.usuario = values[FIELD_USUARIO]?.ToString();
                this.inicioPlanejado = values[FIELD_INICIO_PLANEJADO] == DBNull.Value? DateTime.MinValue: Convert.ToDateTime(values[FIELD_INICIO_PLANEJADO]);
                this.fimPlanejado = values[FIELD_FIM_PLANEJADO] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(values[FIELD_FIM_PLANEJADO]);
                this.inicioRealizado = values[FIELD_INICIO_REALIZADO] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(values[FIELD_INICIO_REALIZADO]);
                this.fimRealizado = values[FIELD_FIM_REALIZADO] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(values[FIELD_FIM_REALIZADO]);
                this.quantidade = Convert.ToInt32(values[FIELD_QUANTIDADE]);
                this.liberada = values[FIELD_LIBERADA]?.ToString();
                this.bloqueada = values[FIELD_LIBERADA]?.ToString();
                this.qtdProduzida = Convert.ToInt32(values[FIELD_QTD_PRODUZIDA]);
                this.qtdDefeito = Convert.ToInt32(values[FIELD_QTD_DEFEITO]);
                this.versao = values[FIELD_VERSAO]?.ToString();
                this.sequenciaSetup = values[FIELD_VERSAO]?.ToString();
                this.banca = values[FIELD_BANCA]?.ToString();
                this.dataLiberacao = values[FIELD_DATA_LIBERACAO] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(values[FIELD_DATA_LIBERACAO]);
                this.qtdCancelada = Convert.ToInt32(values[FIELD_QTD_CANCELADA]);
                this.nrAbastecimento = values[FIELD_NR_ABASTECIMENTO]?.ToString();
                this.listaTecnica = values[FIELD_LISTA_TECNICA]?.ToString();
                this.centro = values[FIELD_CENTRO]?.ToString();
                this.manual = values[FIELD_MANUAL]?.ToString();
                this.deposito = values[FIELD_DEPOSITO]?.ToString();
                this.bancaPessoa = values[FIELD_BANCA_PESSOA]?.ToString();
                this.usuarioLiberacao = values[FIELD_USUARIO_LIBERACAO]?.ToString();
            }
        }

        public static DataRecord CreateDataRecord() 
        {
            return new DataRecord("PRD_ORDEM_PRODUCAO", new DataField[]
            {
                new DataField(FIELD_NR_ORDEM, true, "NR_ORDEM"),
                new DataField(FIELD_LN_PROD, false, "LN_PROD"),
                new DataField(FIELD_PRODUTO, false, "PRODUTO"),
                new DataField(FIELD_DATA_CRIACAO, false, "DATA_CRIACAO"),
                new DataField(FIELD_USUARIO, false, "USUARIO"),
                new DataField(FIELD_INICIO_PLANEJADO, false, "INICIO_PLANEJADO"),
                new DataField(FIELD_FIM_PLANEJADO, false, "FIM_PLANEJADO"),
                new DataField(FIELD_INICIO_REALIZADO, false, "INICIO_REALIZADO"),
                new DataField(FIELD_FIM_REALIZADO, false, "FIM_REALIZADO"),
                new DataField(FIELD_QUANTIDADE, false, "QUANTIDADE"),
                new DataField(FIELD_LIBERADA, false, "LIBERADA"),
                new DataField(FIELD_BLOQUEADA, false, "BLOQUEADA"),
                new DataField(FIELD_QTD_PRODUZIDA, false, "QTD_PRODUZIDA"),
                new DataField(FIELD_QTD_DEFEITO, false, "QTD_DEFEITO"),
                new DataField(FIELD_VERSAO, false, "VERSAO"),
                new DataField(FIELD_SEQUENCIA_SETUP, false, "SEQUENCIA_SETUP"),
                new DataField(FIELD_BANCA, false, "BANCA"),
                new DataField(FIELD_DATA_LIBERACAO, false, "DATA_LIBERACAO"),
                new DataField(FIELD_QTD_CANCELADA, false, "QTD_CANCELADA"),
                new DataField(FIELD_NR_ABASTECIMENTO, false, "NR_ABASTECIMENTO"),
                new DataField(FIELD_LISTA_TECNICA, false, "LISTA_TECNICA"),
                new DataField(FIELD_CENTRO, false, "CENTRO"),
                new DataField(FIELD_MANUAL, false, "MANUAL"),
                new DataField(FIELD_DEPOSITO, false, "DEPOSITO"),
                new DataField(FIELD_BANCA_PESSOA, false, "BANCA_PESSOA"),
                new DataField(FIELD_USUARIO_LIBERACAO, false, "USUARIO_LIBERACAO"),
            });
        }

        public bool Load(Database db, string nrOrdem)
        {
            DataRecord record = CreateDataRecord();
            record.Fields[FIELD_NR_ORDEM].Filter = new DataFilterEqual(NrOrdem);
            object[] values = db.Load(record);
            if (values != null)
                this.ExchangeValues = values;
            return values != null;
        }

        public static List<OrdemProducao> QueryAll(Database db, DateTime dtInicio, DateTime dtFim)
        {
            DataRecord record = CreateDataRecord();
            record.Fields[FIELD_DATA_CRIACAO].Filter = new DataFilterBetween(dtInicio, dtFim);
            return db.Query<OrdemProducao>(record);
        }

        public static List<OrdemProducao> QueryBySection(Database db, DateTime dtInicio, DateTime dtFim, string sectionPrefix)
        {
            DataRecord record = CreateDataRecord();
            record.Fields[FIELD_DATA_CRIACAO].Filter = new DataFilterBetween(dtInicio, dtFim);
            var result = db.Query<OrdemProducao>(record);
            
            if (!sectionPrefix.Equals("00"))
                result = result.Where(x => x.produto.Substring(0, 2).Equals(sectionPrefix)).ToList();

            return result;
        }
    }
}