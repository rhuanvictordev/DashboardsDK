using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterIn: DataFilter
    {
        private object[] filterValues;
        public object[] FilterValues
        {
            get { return this.filterValues; }
            set { this.filterValues = value; }
        }

        public override string GetSQL()
        {
            StringBuilder sql = new StringBuilder();
            foreach (object o in this.filterValues)
                sql.Append("?,");
            return string.Format(" IN ({0})", sql.ToString(0, sql.Length - 1));
        }

        public override object[] GetValues()
        {
            return this.filterValues;
        }

        public DataFilterIn()
        {
        }

        public DataFilterIn(object[] filterValues)
        {
            this.filterValues = filterValues;
        }

        public DataFilterIn(string[] filterValues)
        {
            this.filterValues = new object[filterValues.Length];
            for (int i = 0; i < filterValues.Length; i++)
                this.filterValues[i] = filterValues[i];
        }
    }
}
