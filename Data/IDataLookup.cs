using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public interface IDataLookup: IDataAccess
    {
        string LookupValue { get; set; }
        string LookupDescription { get; set; }
    }
}
