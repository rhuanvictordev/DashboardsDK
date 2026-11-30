using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Roca.Data
{
    public interface IDataExchange
    {
        object[] ExchangeValues { get; set; }
    }
}
