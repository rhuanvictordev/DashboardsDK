using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;

namespace Roca.Data
{
    public class Database
    {
        public Database()
        {
            ConnectionEngine = ConfigurationManager.AppSettings["ConnectionEngine"];
            ConnectionPath = ConfigurationManager.AppSettings["ConnectionPath"];
            ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
            Open();
        }

        private IDbConnection connection;
        public IDbConnection Connection
        {
            get { return this.connection; }
            set { this.connection = value; }
        }

        private string connectionEngine;
        public string ConnectionEngine
        {
            get { return this.connectionEngine; }
            set { this.connectionEngine = value; }
        }

        private string connectionString;
        public string ConnectionString
        {
            get { return this.connectionString; }
            set { this.connectionString = value; }
        }

        private string connectionPath;
        public string ConnectionPath
        {
            get { return this.connectionPath; }
            set { this.connectionPath = value; }
        }

        private string empresaPrefixo;
        public string EmpresaPrefixo
        {
            get { return this.empresaPrefixo; }
            set { this.empresaPrefixo = value; }
        }

        private string usuarioId;
        public string UsuarioId
        {
            get { return this.usuarioId; }
            set { this.usuarioId = value; }
        }

        private string grupoUsuarioId;
        public string GrupoUsuarioId
        {
            get { return this.grupoUsuarioId; }
            set { this.grupoUsuarioId = value; }
        }

        public void Open()
        {
            switch (this.connectionEngine)
            {
                case "OLEDB":
                    this.connection = new System.Data.OleDb.OleDbConnection(); // usa o driver do Oracle Client instalado na maquina
                    break;

                case "ODBC":
                    this.connection = new System.Data.Odbc.OdbcConnection(); // usa o driver padrão do windows
                    break;
            }

            this.connection.ConnectionString = this.connectionString;
            this.connection.Open();
        }

        public void Close()
        {
            this.connection.Close();
        }

        public void Dispose()
        {
            this.connection.Dispose();
            this.connection = null;
        }

        public object[] Load(DataRecord r)
        {
            IDbCommand command = null;
            IDataReader reader = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlLoad(r);
                int index = 0;
                foreach (DataField f in r.Fields)
                {
                    if (!f.Key) continue;
                    foreach (object v in f.Filter.GetValues())
                    {
                        IDbDataParameter parameter = command.CreateParameter();
                        parameter.ParameterName = "@P" + index.ToString();
                        parameter.Value = v;
                        command.Parameters.Add(parameter);
                        ++index;
                    }
                }

                reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                object[] values = new object[reader.FieldCount];
                reader.GetValues(values);
                return values;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (reader != null) reader.Dispose();
            }
        }

        public bool Save(DataRecord r, object[] values)
        {
            if (this.Exists(r, values))
                return this.Update(r, values);
            else
                return this.Insert(r, values);
        }

        public bool Save(DataRecord r, IDataExchange dataExchange)
        {
            return this.Save(r, dataExchange.ExchangeValues);
        }

        public bool Insert(DataRecord r, IDataExchange dataExchange)
        {
            return this.Insert(r, dataExchange.ExchangeValues);
        }

        private bool Update(DataRecord r, object[] values)
        {
            IDbCommand command = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlUpdate(r);
                foreach (DataField f in r.Fields)
                {
                    if (f.Key) continue;
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + f.Name;
                    parameter.Value = values[f.Index];
                    command.Parameters.Add(parameter);
                }

                foreach (DataField f in r.Fields)
                {
                    if (!f.Key) continue;
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + f.Name;
                    parameter.Value = values[f.Index];
                    command.Parameters.Add(parameter);
                }

                return command.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (command != null) command.Dispose();
            }
        }

        public void Delete(DataRecord r, object[] values)
        {
            IDbCommand command = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlDelete(r);
                foreach (DataField f in r.Fields)
                {
                    if (!f.Key) continue;
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + f.Name;
                    parameter.Value = values[f.Index];
                    command.Parameters.Add(parameter);
                }

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null) command.Dispose();
            }
        }

        public bool Insert(DataRecord r, object[] values)
        {
            IDbCommand command = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlInsert(r);
                foreach (DataField f in r.Fields)
                {
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + f.Name;
                    parameter.Value = values[f.Index];
                    command.Parameters.Add(parameter);
                }

                return command.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (command != null)
                    command.Dispose();
            }
        }
        public IDataReader ExecuteReader(string query)
        {
            IDbCommand command = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = query;
                return command.ExecuteReader();
            }
            finally
            {
                if (command != null) command.Dispose();
            }
        }

        private bool Exists(DataRecord r, object[] values)
        {
            IDbCommand command = null;
            IDataReader reader = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlExists(r);
                foreach (DataField f in r.Fields)
                {
                    if (!f.Key) continue;
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + f.Name;
                    parameter.Value = values[f.Index];
                    command.Parameters.Add(parameter);
                }

                reader = command.ExecuteReader();
                if (!reader.Read()) return false;
                return true;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (reader != null) reader.Dispose();
            }
        }

        public List<T> QuerySelectCustom<T>(string select, string tablePrefix, DataRecord r, params object[] paramValues) where T : IDataExchange, new()
        {
            IDbCommand command = null;
            IDataReader reader = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlQuery(r, tablePrefix, select);

                if (paramValues != null)
                    foreach (var p in paramValues)
                    {
                        IDbDataParameter parameter = command.CreateParameter();
                        parameter.ParameterName = "@P" + (command.Parameters.Count + 1).ToString();
                        parameter.Value = p;
                        command.Parameters.Add(parameter);
                    }

                DataGroups groups = new DataGroups();
                foreach (DataField f in r.Fields)
                {
                    if (f.Filter == null) continue;
                    groups[f.Filter.GroupId].Fields.Add(f);
                }

                for (short i = 0; i < groups.Count; i++)
                {
                    foreach (DataField f in groups[i].Fields)
                    {
                        object[] values = f.Filter.GetValues();
                        if (values == null) continue;
                        for (int j = 0; j < values.Length; j++)
                        {
                            IDbDataParameter parameter = command.CreateParameter();
                            parameter.ParameterName = "@P" + j.ToString();
                            parameter.Value = values[j];
                            command.Parameters.Add(parameter);
                        }
                    }
                }

                List<T> list = new List<T>();
                reader = command.ExecuteReader();
                while (reader.Read())
                {
                    T item = new T();
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item.ExchangeValues = values;
                    list.Add(item);
                }

                return list;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (reader != null) reader.Dispose();
            }
        }

        public List<T> Query<T>(DataRecord r) where T : IDataExchange, new()
        {
            IDbCommand command = null;
            IDataReader reader = null;

            try
            {
                command = connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = this.BuildSqlQuery(r);

                DataGroups groups = new DataGroups();
                foreach (DataField f in r.Fields)
                {
                    if (f.Filter == null) continue;
                    groups[f.Filter.GroupId].Fields.Add(f);
                }

                for (short i = 0; i < groups.Count; i++)
                {
                    foreach (DataField f in groups[i].Fields)
                    {
                        object[] values = f.Filter.GetValues();
                        if (values == null) continue;
                        for (int j = 0; j < values.Length; j++)
                        {
                            IDbDataParameter parameter = command.CreateParameter();
                            parameter.ParameterName = "@P" + j.ToString();
                            parameter.Value = values[j];
                            command.Parameters.Add(parameter);
                        }
                    }
                }

                List<T> list = new List<T>();
                reader = command.ExecuteReader();
                while (reader.Read())
                {
                    T item = new T();
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item.ExchangeValues = values;
                    list.Add(item);
                }

                return list;
            }
            finally
            {
                if (command != null) command.Dispose();
                if (reader != null) reader.Dispose();
            }
        }

        private string BuildSqlInsert(DataRecord r)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder fieldsClause = new StringBuilder();
            StringBuilder valuesClause = new StringBuilder();

            foreach (DataField f in r.Fields)
            {
                if (f != r.Fields[0])
                {
                    fieldsClause.Append(",");
                    valuesClause.Append(",");
                }
                fieldsClause.Append(f.Name);
                valuesClause.Append("?");
            }

            sql.Append(string.Format("INSERT INTO {0}({1}) VALUES({2})", r.Name, fieldsClause.ToString(), valuesClause.ToString()));
            return sql.ToString();
        }

        private string BuildSqlUpdate(DataRecord r)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder setClause = new StringBuilder();
            StringBuilder whereClause = new StringBuilder();

            List<DataField> fields = r.Fields.FindAll(delegate (DataField match) { return !match.Key; });
            foreach (DataField f in fields)
            {
                if (f != fields[0]) setClause.Append(",");
                setClause.Append(string.Format("{0}=?", f.Name));
            }

            fields = r.Fields.FindAll(delegate (DataField match) { return match.Key; });
            foreach (DataField f in fields)
            {
                if (f != fields[0]) whereClause.Append(" AND ");
                whereClause.Append(string.Format("{0}=?", f.Name));
            }

            sql.Append(string.Format("UPDATE {0} SET {1} WHERE {2}", r.Name, setClause.ToString(), whereClause.ToString()));
            return sql.ToString();
        }

        private string BuildSqlDelete(DataRecord r)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder whereClause = new StringBuilder();

            List<DataField> fields = r.Fields.FindAll(delegate (DataField match) { return match.Key; });
            foreach (DataField f in fields)
            {
                whereClause.Append(" AND ");
                whereClause.Append(string.Format("{0}=?", f.Name));
            }

            sql.Append(string.Format("DELETE FROM {0} WHERE {1}", r.Name, whereClause.ToString().Substring(5)));
            return sql.ToString();
        }


        private string BuildSqlExists(DataRecord r)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder fieldsClause = new StringBuilder();
            StringBuilder whereClause = new StringBuilder();
            StringBuilder orderbyClause = new StringBuilder();

            //SELECT
            List<DataField> fields = r.Fields;
            foreach (DataField f in fields)
            {
                if (f != fields[0]) fieldsClause.Append(",");
                fieldsClause.Append(f.Name);
            }

            //WHERE
            fields = r.Fields.FindAll(delegate (DataField match) { return match.Key; });
            foreach (DataField f in fields)
            {
                if (f != fields[0]) whereClause.Append(" AND ");
                whereClause.Append(string.Format("{0}=?", f.Name));
            }

            sql.Append(string.Format("SELECT {0} FROM {1}", fieldsClause.ToString(), r.Name));
            if (whereClause.Length > 0) sql.Append(string.Format(" WHERE {0}", whereClause.ToString()));
            return sql.ToString();
        }

        private string BuildSqlLoad(DataRecord r)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder fieldsClause = new StringBuilder();
            StringBuilder whereClause = new StringBuilder();
            StringBuilder orderbyClause = new StringBuilder();

            //SELECT
            List<DataField> fields = r.Fields;
            foreach (DataField f in fields)
            {
                if (f != fields[0]) fieldsClause.Append(",");
                fieldsClause.Append(f.Name);
            }

            //WHERE
            fields = r.Fields.FindAll(delegate (DataField match) { return match.Filter != null; });
            foreach (DataField f in fields)
            {
                if (f != fields[0])
                    whereClause.Append(" AND ");

                if (f.Filter is DataFilterTextHarcoded)
                    whereClause.Append(string.Format("{0}", f.Filter.GetSQL()));
                else
                    whereClause.Append(string.Format("{0}{1}", f.Name, f.Filter.GetSQL()));
            }

            sql.Append(string.Format("SELECT {0} FROM {1}", fieldsClause.ToString(), r.Name));
            if (whereClause.Length > 0) sql.Append(string.Format(" WHERE {0}", whereClause.ToString()));
            return sql.ToString();
        }


        public string BuildSqlQuery(DataRecord r, string tablePrefix = null, string selectCustom = null)
        {
            StringBuilder sql = new StringBuilder();
            StringBuilder fieldsClause = new StringBuilder();
            StringBuilder whereClause = new StringBuilder();
            StringBuilder orderbyClause = new StringBuilder();

            //SELECT
            List<DataField> fields = r.Fields;
            foreach (DataField f in fields)
            {
                if (f != fields[0]) fieldsClause.Append(",");
                fieldsClause.Append(f.Name);
            }

            //WHERE
            DataGroups groups = new DataGroups();
            foreach (DataField f in r.Fields)
            {
                if (f.Filter == null) continue;
                groups[f.Filter.GroupId].Fields.Add(f);
            }

            if (groups.Count != 0)
            {
                for (short i = 0; i < groups.Count; i++)
                {
                    if (i != 0) whereClause.Append(" OR ");
                    whereClause.Append("(");
                    foreach (DataField f in groups[i].Fields)
                    {
                        if (f != groups[i].Fields[0])
                            whereClause.Append(" AND ");

                        if (f.Filter is DataFilterTextHarcoded)
                            whereClause.Append(string.Format("{0}", f.Filter.GetSQL()));
                        else if (f.ToUpper)
                            whereClause.Append(string.Format("upper({0}){1}", TablePrefix(tablePrefix, f.Name), f.Filter.GetSQL()));
                        else
                            whereClause.Append(string.Format("{0}{1}", TablePrefix(tablePrefix, f.Name), f.Filter.GetSQL()));
                    }
                    whereClause.Append(")");
                }

            }

            if (!string.IsNullOrEmpty(selectCustom))
            {
                if (whereClause.Length > 0)
                    selectCustom = string.Format(selectCustom, " AND " + whereClause.ToString());
                else
                    selectCustom = string.Format(selectCustom, "");
                sql.AppendLine(selectCustom);
            }
            else
            {
                sql.AppendLine(string.Format("SELECT {0} FROM {1}", fieldsClause.ToString(), r.Name));
                if (whereClause.Length > 0)
                    sql.AppendLine(string.Format(" WHERE {0}", whereClause.ToString()));
            }

            return sql.ToString();
        }

        private string TablePrefix(string tablePrefix, string name)
        {
            if (!string.IsNullOrEmpty(tablePrefix))
                return tablePrefix + "." + name;
            return name;
        }

        public int NextVal(string sequenceName)
        {
            IDbCommand command = null;

            try
            {
                command = this.connection.CreateCommand();
                command.Connection = this.connection;
                command.CommandText = string.Format("SELECT {0}.NEXTVAL FROM DUAL", sequenceName);
                object value = command.ExecuteScalar();
                return Convert.ToInt32(value);
            }
            finally
            {
                if (command != null) command.Dispose();
            }
        }
    }
}
