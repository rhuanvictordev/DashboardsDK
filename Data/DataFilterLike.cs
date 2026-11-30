using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataFilterLike: DataFilter
    {
        private string likeValue;
        public string LikeValue
        {
            get { return this.likeValue; }
            set { this.likeValue = value; }
        }

        public DataFilterLike(string likeValue)
        {
            this.likeValue = likeValue;
        }

        public override object[] GetValues()
        {
            return new object[] { "%" + this.likeValue + "%" };
        }

        public override string  GetSQL()
        {
            return " LIKE ?";
        }
    }

    public class DataFilterLikeLeft : DataFilter
    {
        private string likeValue;
        public string LikeValue
        {
            get { return this.likeValue; }
            set { this.likeValue = value; }
        }

        public DataFilterLikeLeft(string likeValue)
        {
            this.likeValue = likeValue;
        }

        public override object[] GetValues()
        {
            return new object[] {  this.likeValue + "%" };
        }

        public override string GetSQL()
        {
            return " LIKE ?";
        }
    }
}
