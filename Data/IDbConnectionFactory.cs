using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Finalboss_Tahidul.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
