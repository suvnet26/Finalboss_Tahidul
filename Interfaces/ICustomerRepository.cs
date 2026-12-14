using Finalboss_Tahidul.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finalboss_Tahidul.Interfaces
{
    public interface ICustomerRepository
    {
        int Add(Customer customer);
        Customer? GetByEmail(string email);
    }
}
