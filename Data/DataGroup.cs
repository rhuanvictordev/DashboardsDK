using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataGroup
    {
        private short groupId;
        public short GroupId
        {
            get { return this.groupId; }
            set { this.groupId = value; }
        }

        private List<DataField> fields;
        public List<DataField> Fields
        {
            get { return this.fields; }
        }

        public DataGroup()
        {
            this.fields = new List<DataField>();
        }

        public DataGroup(short groupId)
        {
            this.groupId = groupId;
            this.fields = new List<DataField>();
        }
    }
}
