using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterBetween : DataFilter
    {
        private object startValue;
        public object StartValue
        {
            get { return this.startValue; }
            set { this.startValue = value; }
        }

        private object endValue;
        public object EndValue
        {
            get { return this.endValue; }
            set { this.endValue = value; }
        }

        public override object[] GetValues()
        {
            if ((this.startValue != null) && (this.endValue != null))
                return new object[] { this.startValue, this.endValue };

            if ((this.startValue != null) && (this.endValue == null))
                return new object[] { this.startValue };

            if ((this.startValue == null) && (this.endValue != null))
                return new object[] { this.endValue };

            return null;
        }

        public DataFilterBetween()
        {
        }

        public DataFilterBetween(object startValue, object endValue)
        {
            this.startValue = startValue;
            this.endValue = endValue;
        }

        public override string GetSQL()
        {
            if ((this.startValue != null) && (this.endValue != null))
                return " BETWEEN ? AND ?";

            if ((this.startValue != null) && (this.endValue == null))
                return " >= ?";

            if ((this.startValue == null) && (this.endValue != null))
                return " <= ?";

            return null;
        }
    }
}
