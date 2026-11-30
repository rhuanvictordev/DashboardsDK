using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataRecord
    {
        private string name;
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        private List<DataField> fields;
        public List<DataField> Fields
        {
            get { return this.fields; }
        }

        public DataRecord()
        {
            this.fields = new List<DataField>();
        }

        public DataRecord(string name)
        {
            this.fields = new List<DataField>();
            this.name = name;
        }

        public DataRecord(string name, params DataField[] fields)
        {
            this.fields = new List<DataField>(fields.Length);
            DataField[] newFields = new DataField[fields.Length];
            for (int i = 0; i < fields.Length; i++)
                newFields[fields[i].Index] = fields[i];

            this.fields.AddRange(newFields);
            this.name = name;
        }
    }
}
