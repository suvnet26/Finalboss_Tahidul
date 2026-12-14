using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySqlConnector;

namespace Finalboss_Tahidul.Data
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
