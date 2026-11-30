using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public abstract class DataFilter
    {
        private short groupId;
        public short GroupId
        {
            get { return this.groupId; }
            set { this.groupId = value; }
        }

        public virtual object[] GetValues()
        {
            return null;
        }

        public virtual string GetSQL()
        {
            return null;
        }
    }
}
