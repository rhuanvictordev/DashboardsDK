using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterLowerThan : DataFilter
    {
        private object equalValue;
        public object EqualValue
        {
            get { return this.equalValue; }
            set { this.equalValue = value; }
        }

        public DataFilterLowerThan()
        {
        }

        public DataFilterLowerThan(object equalValue)
        {
            this.equalValue = equalValue;
        }

        public override object[] GetValues()
        {
            return new object[] { this.equalValue };
        }

        public override string GetSQL()
        {
            return "<?";
        }

    }
}
