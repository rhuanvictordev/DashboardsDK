using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataAccess
    {
        public virtual void Save(Database database)
        {

        }

        public virtual bool FromString(string s, short lineNumber)
        {
            return false;
        }

        public virtual bool FromString(Database database, string s, short lineNumber)
        {
            return false;
        }


        public virtual IEnumerator GetRecords(Database database)
        {
            return null;
        }

        public virtual bool Validate(Database database, List<DataAccess> datas)
        {
            return true;
        }
    }
}
