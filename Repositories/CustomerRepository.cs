using Dapper;
using Finalboss_Tahidul.Data;
using Finalboss_Tahidul.Interfaces;
using Finalboss_Tahidul.Models;

namespace Finalboss_Tahidul.Repositories;

public class CustomerRepository(IDbConnectionFactory factory) : ICustomerRepository
{
    public int Add(Customer customer)
    {
        using var db = factory.CreateConnection();
        return db.QuerySingle<int>(SqlQueries.AddCustomer, customer);
    }

    public Customer? GetByEmail(string email)
    {
        using var db = factory.CreateConnection();
        return db.QuerySingleOrDefault<Customer>(SqlQueries.FindCustomerByEmail, new { Email = email });
    }
}
