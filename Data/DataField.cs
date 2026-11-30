using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataField
    {
        private int index;
        public int Index
        {
            get { return this.index; }
            set { this.index = value; }
        }

        private bool key;
        public bool Key
        {
            get { return this.key; }
            set { this.key = value; }
        }

        private string name;
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        private DataFilter filter;
        public DataFilter Filter
        {
            get { return this.filter; }
            set { this.filter = value; }
        }

        public bool ToUpper { get;  set; }

        public DataField()
        {
        }

        public DataField(int index, bool key, string name)
        {
            this.index = index;
            this.key = key;
            this.name = name;
        }

        public DataField(bool key, string name)
        {
            this.key = key;
            this.name = name;
        }

        public DataField(string name)
        {
            this.name = name;
        }
    }
}
