using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public interface IDataAccess
    {
        void Save(Database database);
        bool Load(Database database, object[] keyValues);
    }
}
