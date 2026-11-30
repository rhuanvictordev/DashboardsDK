using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterContains: DataFilter
    {
        private string sql;
        public string Sql
        {
            get { return this.sql; }
            set { this.sql = value; }
        }
        public DataFilterContains()
        {
        }

        public DataFilterContains(string sql)
        {
            this.sql = sql;
        }

        public override string GetSQL()
        {
            return  string.Format(" IN ({0})", this.sql);
        }

        public override object[] GetValues()
        {
            return null;
        }
    }
}
