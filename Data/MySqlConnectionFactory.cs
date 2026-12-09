using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Text;
using MySqlConnector;

namespace HotelManagementD.Data
{
    public class MySqlConnectionFactory : IDbConnectionFactory
    {

        private readonly string _connectionString;
        public MySqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;

        }


        public IDbConnection CreateConnection()
        {
            IDbConnection connction = new MySqlConnection(_connectionString);
            return new MySqlConnection(_connectionString);
        }
    }

}
