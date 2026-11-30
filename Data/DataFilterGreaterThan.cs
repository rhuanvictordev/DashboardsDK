using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterGreaterThan: DataFilter
    {
        private object equalValue;
        public object EqualValue
        {
            get { return this.equalValue; }
            set { this.equalValue = value; }
        }

        public DataFilterGreaterThan()
        {
        }

        public DataFilterGreaterThan(object equalValue)
        {
            this.equalValue = equalValue;
        }

        public override object[] GetValues()
        {
            return new object[] { this.equalValue };
        }

        public override string GetSQL()
        {
            return ">?";
        }

    }
}
