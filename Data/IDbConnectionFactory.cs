using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HotelManagementD.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
