using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public class DataAccessTable: IDataAccess, IDataExchange
    {
        public object[] ExchangeValues
        {
            get
            {
                return null;
            }
            set
            {
                
            }
        }

        public void Save(Database database)
        {
            database.Save(null, this);
        }

        public bool Load(Database database, object[] keyValues)
        {
            return true;
        }
    }
}
