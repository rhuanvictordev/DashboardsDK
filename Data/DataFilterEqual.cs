using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterIsNull : DataFilter
    {
        public override string GetSQL()
        {
            return " is null ";
        }
    }
    public class DataFilterIsNotNull : DataFilter
    {
        public override string GetSQL()
        {
            return " is not null ";
        }
    }

    public class DataFilterTextHarcoded : DataFilter
    {
        private string sqlWhere;

        public DataFilterTextHarcoded(string sqlWhere)
        {
            this.sqlWhere = sqlWhere;
        }

        public override string GetSQL()
        {
            return sqlWhere;
        }
    }

    public class DataFilterEqual : DataFilter
    {
        private object equalValue;
        public object EqualValue
        {
            get { return this.equalValue; }
            set { this.equalValue = value; }
        }

        public DataFilterEqual()
        {
        }

        public DataFilterEqual(object equalValue)
        {
            this.equalValue = equalValue;
        }

        public override object[] GetValues()
        {
            return new object[] { this.equalValue };
        }

        public override string GetSQL()
        {
            return "=?";
        }
    }

    public class DataFilterNotEqual : DataFilter
    {
        private object equalValue;
        public object EqualValue
        {
            get { return this.equalValue; }
            set { this.equalValue = value; }
        }

        public DataFilterNotEqual()
        {
        }

        public DataFilterNotEqual(object equalValue)
        {
            this.equalValue = equalValue;
        }

        public override object[] GetValues()
        {
            return new object[] { this.equalValue };
        }

        public override string GetSQL()
        {
            return "!=?";
        }
    }
}
