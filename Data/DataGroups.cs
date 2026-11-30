using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataGroups
    {
        private List<DataGroup> groups;

        public DataGroup this[short index]
        {
            get
            {
                if (index >= this.groups.Count - 1)
                {
                    for (int i = this.groups.Count - 1; i < index; i++)
                        this.groups.Add(new DataGroup((short)(i+1)));
                }
                return this.groups[index];
            }
        }

        public int Count
        {
            get { return this.groups.Count; }
        }

        public DataGroups()
        {
            this.groups = new List<DataGroup>();
        }
    }
}
